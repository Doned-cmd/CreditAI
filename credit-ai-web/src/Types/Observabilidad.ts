export interface ToolCall {
  secuencia: number;
  nombreTool: string;
  argumentos: unknown;
  resultado: unknown;
  exitoso: boolean;
  error?: string | null;
  latenciaMs?: number | null;
  ejecutadoEn: string;
}

export interface AgentRun {
  idRun: string;
  idSolicitud?: string | null;
  sessionId: string;
  promptVersion: string;
  modelo: string;
  estado: string;
  tokensEntrada: number;
  tokensSalida: number;
  costoEstimado?: number | null;
  latenciaMs?: number | null;
  error?: string | null;
  iniciadoEn: string;
  finalizadoEn?: string | null;
  tools: ToolCall[];
}