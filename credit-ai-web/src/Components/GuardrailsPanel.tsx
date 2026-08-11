import type {
  Guardrails,
} from "../Types/dictamen";

interface Props {
  guardrails: Guardrails;
}

export default function GuardrailsPanel({
  guardrails,
}: Props) {
  const items = [
    {
      key: "G1",
      title:
        "Citación de políticas",
      data: guardrails.g1,
    },
    {
      key: "G2",
      title:
        "Indicadores deterministas",
      data: guardrails.g2,
    },
    {
      key: "G3",
      title:
        "Límite de monto",
      data: guardrails.g3,
    },
    {
      key: "G4",
      title:
        "Autorización humana",
      data: guardrails.g4,
    },
  ];

  return (
    <section className="guardrails-section">

      <h3>
        Validaciones de seguridad
      </h3>

      <div className="guardrails-grid">

        {items.map(
          item => {
            const exitoso =
              item.data.valido ??
              item.data.aplicado ??
              false;

            return (
              <div
                className="guardrail-card"
                key={item.key}
              >
                <div className="guardrail-header">
                  <span>
                    {item.key}
                  </span>

                  <strong>
                    {
                      item.title
                    }
                  </strong>
                </div>

                <span
                  className={
                    exitoso
                      ? "guardrail-ok"
                      : "guardrail-warning"
                  }
                >
                  {item.data.valido ===
                  true
                    ? "Válido"
                    : item.data.valido ===
                      false
                    ? "Revisión"
                    : item.data.aplicado
                    ? "Aplicado"
                    : "No aplicado"}
                </span>

                {item.data.errores &&
                  item.data.errores
                    .length > 0 && (
                    <ul>
                      {item.data.errores.map(
                        error => (
                          <li
                            key={
                              error
                            }
                          >
                            {error}
                          </li>
                        )
                      )}
                    </ul>
                  )}
              </div>
            );
          }
        )}

      </div>
    </section>
  );
}