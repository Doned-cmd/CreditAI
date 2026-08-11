export interface Indicadores {
  idSolicitud: string;
  razonEndeudamiento: number;
  margenNeto: number;
  coberturaServicioDeuda: number;
  relacionMontoVentas: number;
  antiguedadMeses: number;
  cuotaMensualEstimada: number;
  cuotaAnualEstimada: number;
  datosCompletos: boolean;
  inconsistencias: string[];
  calculadoEn: string;
}