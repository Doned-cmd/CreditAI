export interface MetricasCartera {
  exitoso: boolean;

  totalSolicitudes: number;

  totalDictamenes: number;

  decisiones: {
    aprobados: number;
    rechazados: number;
    escaladosComite: number;
  };

  riesgos: {
    bajo: number;
    medio: number;
    alto: number;
  };

  autorizacionHumana: {
    total: number;
    porcentaje: number;
  };

  montos: {
    solicitadoPromedio: number;
    recomendadoPromedio: number;
  };
}