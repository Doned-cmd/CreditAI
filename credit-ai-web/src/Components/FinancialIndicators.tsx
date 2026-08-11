import type {
  Indicadores,
} from "../Types/indicadores";

interface Props {
  indicadores: Indicadores;
}

export default function FinancialIndicators({
  indicadores,
}: Props) {
  const porcentaje = (
    valor: number
  ) =>
    new Intl.NumberFormat(
      "es-GT",
      {
        style: "percent",
        minimumFractionDigits: 2,
        maximumFractionDigits: 2,
      }
    ).format(valor);

  const moneda = (
    valor: number
  ) =>
    new Intl.NumberFormat(
      "es-GT",
      {
        style: "currency",
        currency: "GTQ",
      }
    ).format(valor);

  return (
    <section className="financial-indicators">

      <div className="financial-header">
        <div>
          <h3>
            Indicadores financieros
          </h3>

          <p>
            Calculados de forma determinística por el backend.
          </p>
        </div>

        <span
          className={
            indicadores.datosCompletos
              ? "financial-status financial-status-ok"
              : "financial-status financial-status-warning"
          }
        >
          {indicadores.datosCompletos
            ? "Datos completos"
            : "Datos incompletos"}
        </span>
      </div>

      <div className="financial-grid">

        <div className="financial-item">
          <span>
            Razón de endeudamiento
          </span>

          <strong>
            {porcentaje(
              indicadores.razonEndeudamiento
            )}
          </strong>
        </div>

        <div className="financial-item">
          <span>
            Margen neto
          </span>

          <strong>
            {porcentaje(
              indicadores.margenNeto
            )}
          </strong>
        </div>

        <div className="financial-item">
          <span>
            DSCR
          </span>

          <strong>
            {indicadores
              .coberturaServicioDeuda
              .toFixed(2)}
          </strong>
        </div>

        <div className="financial-item">
          <span>
            Monto / ventas
          </span>

          <strong>
            {porcentaje(
              indicadores.relacionMontoVentas
            )}
          </strong>
        </div>

        <div className="financial-item">
          <span>
            Antigüedad
          </span>

          <strong>
            {
              indicadores
                .antiguedadMeses
            } meses
          </strong>
        </div>

        <div className="financial-item">
          <span>
            Cuota mensual estimada
          </span>

          <strong>
            {moneda(
              indicadores
                .cuotaMensualEstimada
            )}
          </strong>
        </div>

        <div className="financial-item">
          <span>
            Cuota anual estimada
          </span>

          <strong>
            {moneda(
              indicadores
                .cuotaAnualEstimada
            )}
          </strong>
        </div>

      </div>

      {indicadores.inconsistencias?.length >
        0 && (
        <div className="financial-inconsistencies">

          <strong>
            Inconsistencias detectadas
          </strong>

          <ul>
            {indicadores
              .inconsistencias
              .map(
                (
                  inconsistencia,
                  index
                ) => (
                  <li key={index}>
                    {inconsistencia}
                  </li>
                )
              )}
          </ul>

        </div>
      )}

    </section>
  );
}