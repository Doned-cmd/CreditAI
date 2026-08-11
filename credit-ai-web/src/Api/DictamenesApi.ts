import type {
  Dictamen,
} from "../Types/dictamen";

import type {
  DictamenesResponse,
} from "../Types/DictamenHistorial";

const API_URL =
  "http://localhost:5009/api";

export async function confirmarDictamen(
  idDictamen: string
): Promise<Dictamen> {
  const response =
    await fetch(
      `${API_URL}/dictamenes/${idDictamen}/confirmar`,
      {
        method: "POST",
      }
    );

  if (!response.ok) {
    const text =
      await response.text();

    throw new Error(
      text ||
      "No fue posible confirmar el dictamen."
    );
  }

  return response.json();
}

export async function rechazarDictamen(
  idDictamen: string
): Promise<Dictamen> {
  const response =
    await fetch(
      `${API_URL}/dictamenes/${idDictamen}/rechazar`,
      {
        method: "POST",
      }
    );

  if (!response.ok) {
    const text =
      await response.text();

    throw new Error(
      text ||
      "No fue posible rechazar el dictamen."
    );
  }

  return response.json();
}

export async function obtenerDictamen(
  idDictamen: string
): Promise<Dictamen> {
  const response =
    await fetch(
      `${API_URL}/dictamenes/${idDictamen}`
    );

  if (!response.ok) {
    throw new Error(
      `Error obteniendo dictamen: ${response.status}`
    );
  }

  return response.json();
}

export async function obtenerDictamenes(
  page = 1,
  pageSize = 20
): Promise<DictamenesResponse> {
  const response =
    await fetch(
      `${API_URL}/dictamenes?page=${page}&pageSize=${pageSize}`
    );

  if (!response.ok) {
    throw new Error(
      `Error obteniendo dictámenes: ${response.status}`
    );
  }

  return response.json();
}