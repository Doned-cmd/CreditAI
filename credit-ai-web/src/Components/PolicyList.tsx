import type {
  PoliticaEvaluada,
} from "../Types/dictamen";

interface Props {
  politicas: PoliticaEvaluada[];
}

export default function PolicyList({
  politicas,
}: Props) {
  if (politicas.length === 0) {
    return null;
  }

  return (
    <section className="policies-section">
      <h3>
        Políticas evaluadas
      </h3>

      <div className="policies-list">
        {politicas.map(
          politica => (
            <article
              className="policy-card"
              key={
                politica.idPolitica
              }
            >
              <div className="policy-header">
                <div>
                  <strong>
                    {
                      politica.idPolitica
                    }
                  </strong>

                  <span>
                    {
                      politica.seccion
                    }
                  </span>
                </div>

                <span className="policy-result">
                  {
                    politica.resultado
                  }
                </span>
              </div>

              <p className="policy-text">
                {
                  politica.textoLiteral
                }
              </p>

              <p className="policy-justification">
                <strong>
                  Evaluación:
                </strong>{" "}
                {
                  politica.justificacion
                }
              </p>
            </article>
          )
        )}
      </div>
    </section>
  );
}