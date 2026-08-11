import type {
  AgentRun,
} from "../Types/Observabilidad";

const API_URL =
  "http://localhost:5009/api";

export async function obtenerAgentRun(
  idRun: string
): Promise<AgentRun> {
  const response =
    await fetch(
      `${API_URL}/observabilidad/runs/${idRun}`
    );

  if (!response.ok) {
    throw new Error(
      `Error consultando observabilidad: ${response.status}`
    );
  }

  return response.json();
}