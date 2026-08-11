import type {
  Dictamen,
  Guardrails,
} from "../Types/dictamen";

export type AgentStartedEvent = {
  idRun: string;
  sessionId: string;
  idSolicitud: string;
};

export type AgentTokenEvent = {
  contenido: string;
};

export type AgentCompletedEvent = {
  idRun: string;
  dictamen: Dictamen;
};

export type AgentErrorEvent = {
  codigo?: string;
  mensaje?: string;
};

export type AgentStreamHandlers = {
  onStarted?: (
    data: AgentStartedEvent
  ) => void;

  onToken?: (
    data: AgentTokenEvent
  ) => void;

  onGuardrails?: (
    data: Guardrails
  ) => void;

  onCompleted?: (
    data: AgentCompletedEvent
  ) => void;

  onError?: (
    data: AgentErrorEvent
  ) => void;
};

export async function analyzeRequestStream(
  requestId: string,
  handlers: AgentStreamHandlers,
  signal?: AbortSignal
) {
  const idempotencyKey =
    crypto.randomUUID();

  const response =
    await fetch(
      `http://localhost:5009/api/agent/analizar-stream/${requestId}`,
      {
        method: "POST",

        headers: {
          "Idempotency-Key":
            idempotencyKey,
        },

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
      processSseEvent(
        event,
        handlers
      );
    }
  }

  if (buffer.trim()) {
    processSseEvent(
      buffer,
      handlers
    );
  }
}

function processSseEvent(
  rawEvent: string,
  handlers: AgentStreamHandlers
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

    case "guardrails":
      handlers.onGuardrails?.(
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