export interface Solicitud {
  idSolicitud: string;
  nombreEmpresa: string;
  sector: string;
  mesesOperacion: number;
  montoSolicitado: number;
  plazoMeses: number;
  destinoFondos: string;

  ventasAnuales?: number | null;
  utilidadNeta?: number | null;
  activosTotales?: number | null;
  pasivosTotales?: number | null;
  deudaVigenteAnual?: number | null;

  scoreHistorial?: number | null;

  garantiaOfrecida: string;

  fechaSolicitud: string;
}

export interface PaginationInfo {
  page: number;
  pageSize: number;
  totalItems: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface SolicitudesResponse {
  items: Solicitud[];
  pagination: PaginationInfo;
}