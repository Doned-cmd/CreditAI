import {
  useEffect,
  useState,
} from "react";

import {
  Link,
  useParams,
} from "react-router-dom";

import {
  obtenerAgentRun,
} from "../Api/ObservabilidadApi";

import type {
  AgentRun,
} from "../Types/Observabilidad";

import "./css/ObservabilidadPage.css";

export default function ObservabilidadPage() {
  const { idRun } =
    useParams();

  const [run, setRun] =
    useState<AgentRun | null>(
      null
    );

  const [loading, setLoading] =
    useState(true);

  const [error, setError] =
    useState<string | null>(
      null
    );

  useEffect(() => {
    async function cargar() {
      if (!idRun) {
        setLoading(false);
        return;
      }

      try {
        setLoading(true);
        setError(null);

        const data =
          await obtenerAgentRun(
            idRun
          );

        setRun(data);
      }
      catch (error) {
        console.error(error);

        setError(
          "No fue posible cargar la ejecución."
        );
      }
      finally {
        setLoading(false);
      }
    }

    cargar();
  }, [idRun]);

  if (loading) {
    return (
      <main className="observability-page">
        <div className="observability-state">
          Cargando ejecución...
        </div>
      </main>
    );
  }

  if (error || !run) {
    return (
      <main className="observability-page">
        <div className="observability-state observability-error">
          {error ??
            "Ejecución no encontrada."}
        </div>
      </main>
    );
  }

  return (
    <main className="observability-page">

      <div className="observability-container">

        <header className="observability-header">

          {run.idSolicitud && (
            <Link
              to={`/solicitudes/${run.idSolicitud}`}
              className="back-link"
            >
              ← Volver a solicitud
            </Link>
          )}

          <h1>
            Observabilidad
          </h1>

          <p>
            Trazabilidad completa de la ejecución del agente.
          </p>

        </header>

        <section className="run-card">

          <div className="run-header">

            <div>
              <span className="run-label">
                Run ID
              </span>

              <code>
                {run.idRun}
              </code>
            </div>

            <span
              className={`run-status run-status-${run.estado.toLowerCase()}`}
            >
              {run.estado}
            </span>

          </div>

          <div className="run-metrics">

            <div className="run-metric">
              <span>
                Modelo
              </span>

              <strong>
                {run.modelo}
              </strong>
            </div>

            <div className="run-metric">
              <span>
                Prompt
              </span>

              <strong>
                {run.promptVersion}
              </strong>
            </div>

            <div className="run-metric">
              <span>
                Latencia
              </span>

              <strong>
                {run.latenciaMs != null
                  ? `${(
                      run.latenciaMs /
                      1000
                    ).toFixed(2)} s`
                  : "N/D"}
              </strong>
            </div>

            <div className="run-metric">
              <span>
                Tools
              </span>

              <strong>
                {run.tools.length}
              </strong>
            </div>

            <div className="run-metric">
              <span>
                Tokens entrada
              </span>

              <strong>
                {run.tokensEntrada}
              </strong>
            </div>

            <div className="run-metric">
              <span>
                Tokens salida
              </span>

              <strong>
                {run.tokensSalida}
              </strong>
            </div>

          </div>

          <div className="run-session">
            <span>
              Session ID
            </span>

            <code>
              {run.sessionId}
            </code>
          </div>

          {run.error && (
            <div className="run-error">
              {run.error}
            </div>
          )}

        </section>

        <section className="trace-section">

          <div className="trace-title">
            <h2>
              Secuencia de herramientas
            </h2>

            <span>
              {run.tools.length} llamadas
            </span>
          </div>

          <div className="trace-list">

            {run.tools
              .sort(
                (a, b) =>
                  a.secuencia -
                  b.secuencia
              )
              .map(tool => (
                <article
                  className="trace-item"
                  key={`${tool.secuencia}-${tool.nombreTool}`}
                >

                  <div className="trace-index">
                    {
                      tool.secuencia
                    }
                  </div>

                  <div className="trace-content">

                    <div className="trace-header">

                      <strong>
                        {
                          tool.nombreTool
                        }
                      </strong>

                      <div className="trace-meta">

                        {tool.latenciaMs !=
                          null && (
                          <span>
                            {
                              tool.latenciaMs
                            }{" "}
                            ms
                          </span>
                        )}

                        <span
                          className={
                            tool.exitoso
                              ? "trace-success"
                              : "trace-failure"
                          }
                        >
                          {tool.exitoso
                            ? "Exitoso"
                            : "Error"}
                        </span>

                      </div>

                    </div>

                    {tool.error && (
                      <div className="trace-error">
                        {
                          tool.error
                        }
                      </div>
                    )}

                    <details className="trace-details">

                      <summary>
                        Argumentos
                      </summary>

                      <pre>
                        {JSON.stringify(
                          tool.argumentos,
                          null,
                          2
                        )}
                      </pre>

                    </details>

                    <details className="trace-details">

                      <summary>
                        Resultado
                      </summary>

                      <pre>
                        {JSON.stringify(
                          tool.resultado,
                          null,
                          2
                        )}
                      </pre>

                    </details>

                  </div>

                </article>
              ))}

          </div>

        </section>

      </div>

    </main>
  );
}