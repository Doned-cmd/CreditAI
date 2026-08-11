import type {
  Solicitud,
  SolicitudesResponse,
} from "../Types/Solicitud";

const API_URL =
  "http://localhost:5009/api";

export async function obtenerSolicitudes(
  page = 1,
  pageSize = 20,
  search = ""
): Promise<SolicitudesResponse> {
  const params =
    new URLSearchParams({
      page:
        page.toString(),

      pageSize:
        pageSize.toString(),
    });

  if (search.trim()) {
    params.set(
      "search",
      search.trim()
    );
  }

  const response =
    await fetch(
      `${API_URL}/solicitudes?${params.toString()}`
    );

  if (!response.ok) {
    throw new Error(
      `Error obteniendo solicitudes: ${response.status}`
    );
  }

  return response.json();
}

export async function obtenerSolicitud(
  idSolicitud: string
): Promise<Solicitud> {
  const response = await fetch(
    `${API_URL}/solicitudes/${idSolicitud}`
  );

  if (!response.ok) {
    throw new Error(
      `Error al obtener solicitud: ${response.status}`
    );
  }

  return response.json();
}

import type {
  Indicadores,
} from "../Types/indicadores";

export async function obtenerIndicadores(
  idSolicitud: string
): Promise<Indicadores | null> {
  const response =
    await fetch(
      `${API_URL}/solicitudes/${idSolicitud}/indicadores`
    );

  if (response.status === 404) {
    return null;
  }

  if (!response.ok) {
    throw new Error(
      `Error obteniendo indicadores: ${response.status}`
    );
  }

  return response.json();
}