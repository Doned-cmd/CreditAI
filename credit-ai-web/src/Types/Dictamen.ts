export interface PoliticaEvaluada {
  idPolitica: string;
  seccion: string;
  textoLiteral: string;
  resultado: string;
  justificacion: string;
}

export interface MotivoDictamen {
  tipo: string;
  descripcion: string;
  idPolitica?: string | null;
}

export interface Dictamen {
  idDictamen: string;
  decision: string;
  estado: string;
  montoRecomendado: number;
  plazoRecomendadoMeses: number;
  nivelRiesgo: string;
  requiereAutorizacionHumana: boolean;
  confianza: number;

  motivos?: MotivoDictamen[];
  politicas?: PoliticaEvaluada[];
}

export interface GuardrailItem {
  valido?: boolean;
  aplicado?: boolean;
  errores?: string[];
  montoMaximoPermitido?: number;
  requiereAutorizacionHumana?: boolean;
}

export interface Guardrails {
  g1: GuardrailItem;
  g2: GuardrailItem;
  g3: GuardrailItem;
  g4: GuardrailItem;
}