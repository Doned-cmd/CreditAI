export interface DictamenHistorial {
  idDictamen: string;
  idSolicitud: string;
  nombreEmpresa: string;

  decision: string;
  estado: string;
  nivelRiesgo: string;

  montoRecomendado: number;
  plazoRecomendadoMeses: number;

  requiereAutorizacionHumana: boolean;

  confianza: number;

  creadoEn: string;
}

export interface DictamenesResponse {
  items: DictamenHistorial[];

  pagination: {
    page: number;
    pageSize: number;

    totalItems: number;
    totalPages: number;

    hasPreviousPage: boolean;
    hasNextPage: boolean;
  };
}