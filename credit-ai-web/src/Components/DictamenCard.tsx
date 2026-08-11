import type {
  Dictamen,
} from "../Types/dictamen";

interface Props {
  dictamen: Dictamen;
}

export default function DictamenCard({
  dictamen,
}: Props) {
  function decisionClass() {
    switch (
      dictamen.decision
    ) {
      case "APROBADO":
      case "Aprobado":
        return "decision-approved";

      case "RECHAZADO":
      case "Rechazado":
        return "decision-rejected";

      default:
        return "decision-escalated";
    }
  }

  return (
    <div className="dictamen-card">

      <div className="dictamen-header">
        <div>
          <span className="result-label">
            Decisión recomendada
          </span>

          <div
            className={`decision-badge ${decisionClass()}`}
          >
            {dictamen.decision}
          </div>
        </div>

        <div className="risk-section">
          <span className="result-label">
            Riesgo
          </span>

          <strong>
            {dictamen.nivelRiesgo}
          </strong>
        </div>
      </div>

      <div className="dictamen-metrics">

        <div className="dictamen-metric">
          <span>
            Monto recomendado
          </span>

          <strong>
            {new Intl.NumberFormat(
              "es-GT",
              {
                style: "currency",
                currency: "GTQ",
              }
            ).format(
              dictamen.montoRecomendado
            )}
          </strong>
        </div>

        <div className="dictamen-metric">
          <span>
            Plazo
          </span>

          <strong>
            {
              dictamen
                .plazoRecomendadoMeses
            }{" "}
            meses
          </strong>
        </div>

        <div className="dictamen-metric">
          <span>
            Confianza
          </span>

          <strong>
            {Math.round(
              dictamen.confianza *
                100
            )}
            %
          </strong>
        </div>

        <div className="dictamen-metric">
          <span>
            Estado
          </span>

          <strong>
            {dictamen.estado}
          </strong>
        </div>

      </div>

      {dictamen
        .requiereAutorizacionHumana && (
        <div className="human-required">
          Requiere autorización humana
          antes de quedar en firme.
        </div>
      )}

      {dictamen.motivos &&
        dictamen.motivos.length >
          0 && (
          <div className="motivos-section">
            <h4>
              Motivos
            </h4>

            {dictamen.motivos.map(
              (
                motivo,
                index
              ) => (
                <div
                  className="motivo-item"
                  key={`${motivo.tipo}-${index}`}
                >
                  <strong>
                    {motivo.tipo}
                  </strong>

                  <p>
                    {
                      motivo.descripcion
                    }
                  </p>
                </div>
              )
            )}
          </div>
        )}
    </div>
  );
}