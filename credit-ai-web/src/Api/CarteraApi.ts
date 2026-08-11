import type {
  MetricasCartera,
} from "../Types/MetricasCartera";

export type CarteraStreamHandlers = {
  onStarted?: (data: any) => void;
  onToken?: (data: any) => void;
  onCompleted?: (data: any) => void;
  onError?: (data: any) => void;
};

const API_URL =
  import.meta.env.VITE_API_URL ??
  "http://localhost:5009";

export async function consultarCarteraStream(
  pregunta: string,
  handlers: CarteraStreamHandlers,
  signal?: AbortSignal
) {
  const response = await fetch(
    "http://localhost:5009/api/agent/cartera/consultar-stream",
    {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify({
        pregunta,
      }),
      signal,
    }
  );

  if (!response.ok) {
    throw new Error(
      `Error HTTP ${response.status}`
    );
  }

  if (!response.body) {
    throw new Error(
      "El servidor no devolvió un stream."
    );
  }

  const reader =
    response.body.getReader();

  const decoder =
    new TextDecoder();

  let buffer = "";

  while (true) {
    const { done, value } =
      await reader.read();

    if (done) {
      break;
    }

    buffer += decoder.decode(
      value,
      {
        stream: true,
      }
    );

    const events =
      buffer.split("\n\n");

    buffer =
      events.pop() ?? "";

    for (const event of events) {
      procesarEvento(
        event,
        handlers
      );
    }
  }

  if (buffer.trim()) {
    procesarEvento(
      buffer,
      handlers
    );
  }
}

export async function obtenerMetricasCartera():
  Promise<MetricasCartera> {

  const response =
    await fetch(
      `${API_URL}/api/metricas/cartera`
    );

  if (!response.ok) {
    throw new Error(
      `Error obteniendo métricas de cartera: ${response.status}`
    );
  }

  return response.json();
}

function procesarEvento(
  rawEvent: string,
  handlers: CarteraStreamHandlers
) {
  const lines =
    rawEvent.split("\n");

  let eventName = "";
  let dataText = "";

  for (const line of lines) {
    if (line.startsWith("event:")) {
      eventName =
        line.substring(6).trim();
    }

    if (line.startsWith("data:")) {
      dataText +=
        line.substring(5).trim();
    }
  }

  if (!eventName ||
      !dataText) {
    return;
  }

  const data =
    JSON.parse(dataText);

  switch (eventName) {
    case "iniciado":
      handlers.onStarted?.(
        data
      );
      break;

    case "token":
      handlers.onToken?.(
        data
      );
      break;

    case "completado":
      handlers.onCompleted?.(
        data
      );
      break;

    case "error":
      handlers.onError?.(
        data
      );
      break;
  }
}