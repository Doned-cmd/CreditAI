import {
  useEffect,
  useRef,
  useState,
} from "react";

import {
  Link,
  useParams,
} from "react-router-dom";

import {
  analyzeRequestStream,
} from "../Api/AgentApi";

import {
  obtenerIndicadores,
  obtenerSolicitud,
} from "../Api/SolicitudesApi";

import type {
  Solicitud,
} from "../Types/Solicitud";

import type {
  Dictamen,
  Guardrails,
} from "../Types/dictamen";

import type {
  Indicadores,
} from "../Types/indicadores";

import GuardrailsPanel
  from "../Components/GuardrailsPanel";

import DictamenCard
  from "../Components/DictamenCard";

import PolicyList
  from "../Components/PolicyList";

import HumanAuthorization
  from "../Components/HumanAuthorization";

import FinancialIndicators
  from "../Components/FinancialIndicators";

import "./css/SolicitudDetailPage.css";

export default function SolicitudDetailPage() {
  const { idSolicitud } =
    useParams();

  const abortController =
    useRef<AbortController | null>(
      null
    );

  const [solicitud, setSolicitud] =
    useState<Solicitud | null>(
      null
    );

  const [indicadores, setIndicadores] =
    useState<Indicadores | null>(
      null
    );

  const [
    loadingSolicitud,
    setLoadingSolicitud,
  ] =
    useState(true);

  const [
    errorSolicitud,
    setErrorSolicitud,
  ] =
    useState<string | null>(
      null
    );

  const [analyzing, setAnalyzing] =
    useState(false);

  const [status, setStatus] =
    useState("");

  const [rawResponse, setRawResponse] =
    useState("");

  const [dictamen, setDictamen] =
    useState<Dictamen | null>(
      null
    );

  const [guardrails, setGuardrails] =
    useState<Guardrails | null>(
      null
    );

  const [runId, setRunId] =
    useState<string | null>(
      null
    );

  useEffect(() => {
    async function cargarSolicitud() {
      if (!idSolicitud) {
        setLoadingSolicitud(
          false
        );

        return;
      }

      try {
        setLoadingSolicitud(
          true
        );

        setErrorSolicitud(
          null
        );

        /*
         * Cargamos la solicitud.
         */
        const data =
          await obtenerSolicitud(
            idSolicitud
          );

        setSolicitud(
          data
        );

        /*
         * Intentamos cargar indicadores
         * previamente calculados.
         *
         * Si todavía no existen,
         * obtenerIndicadores devuelve null.
         */
        const indicadoresData =
          await obtenerIndicadores(
            idSolicitud
          );

        setIndicadores(
          indicadoresData
        );
      }
      catch (error) {
        console.error(
          "Error cargando solicitud:",
          error
        );

        setErrorSolicitud(
          "No fue posible cargar la solicitud."
        );
      }
      finally {
        setLoadingSolicitud(
          false
        );
      }
    }

    cargarSolicitud();
  }, [idSolicitud]);

  async function handleAnalyze() {
    if (!idSolicitud) {
      return;
    }

    abortController.current =
      new AbortController();

    setAnalyzing(
      true
    );

    setStatus(
      "Iniciando análisis..."
    );

    setRawResponse("");
    setDictamen(null);
    setGuardrails(null);
    setRunId(null);

    try {
      await analyzeRequestStream(
        idSolicitud,
        {
          onStarted(data) {
            setRunId(
              data.idRun
            );

            setStatus(
              "Analizando solicitud..."
            );
          },

          onToken(data) {
            setRawResponse(
              previous =>
                previous +
                data.contenido
            );
          },

          onGuardrails(data) {
            setGuardrails(
              data
            );

            setStatus(
              "Validando resultado..."
            );
          },

          async onCompleted(data) {
            setDictamen(
              data.dictamen
            );

            /*
             * Durante el análisis,
             * calcular_indicadores pudo
             * haber generado o actualizado
             * los indicadores.
             *
             * Los volvemos a consultar
             * al terminar para mostrar
             * los valores más recientes.
             */
            try {
              const indicadoresData =
                await obtenerIndicadores(
                  idSolicitud
                );

              setIndicadores(
                indicadoresData
              );
            }
            catch (error) {
              console.error(
                "Error actualizando indicadores:",
                error
              );
            }

            setStatus(
              "Análisis completado"
            );

            setAnalyzing(
              false
            );
          },

          onError(data) {
            setStatus(
              data.mensaje ??
                "Error durante el análisis."
            );

            setAnalyzing(
              false
            );
          },
        },

        abortController
          .current
          .signal
      );
    }
    catch (error) {
      if (
        error instanceof DOMException &&
        error.name ===
          "AbortError"
      ) {
        setStatus(
          "Análisis cancelado"
        );
      }
      else {
        console.error(
          "Error durante análisis:",
          error
        );

        setStatus(
          "Ocurrió un error durante el análisis."
        );
      }
    }
    finally {
      setAnalyzing(
        false
      );

      abortController.current =
        null;
    }
  }

  function handleCancel() {
    abortController
      .current
      ?.abort();

    setStatus(
      "Cancelando análisis..."
    );
  }

  function statusClass() {
    if (
      status ===
      "Análisis completado"
    ) {
      return (
        "analysis-status " +
        "analysis-status-success"
      );
    }

    if (
      status.includes(
        "Error"
      ) ||
      status.includes(
        "cancelado"
      )
    ) {
      return (
        "analysis-status " +
        "analysis-status-error"
      );
    }

    if (analyzing) {
      return (
        "analysis-status " +
        "analysis-status-active"
      );
    }

    return "analysis-status";
  }

  if (!idSolicitud) {
    return (
      <main className="solicitud-detail-page">
        <div className="error-state">
          Solicitud inválida.
        </div>
      </main>
    );
  }

  if (loadingSolicitud) {
    return (
      <main className="solicitud-detail-page">

        <div className="loading-state">

          <h2>
            Cargando solicitud
          </h2>

          <p>
            Consultando información...
          </p>

        </div>

      </main>
    );
  }

  if (errorSolicitud) {
    return (
      <main className="solicitud-detail-page">

        <div className="error-state">

          <h2>
            No fue posible cargar
          </h2>

          <p>
            {errorSolicitud}
          </p>

        </div>

      </main>
    );
  }

  if (!solicitud) {
    return (
      <main className="solicitud-detail-page">

        <div className="error-state">
          Solicitud no encontrada.
        </div>

      </main>
    );
  }

  return (
    <main className="solicitud-detail-page">

      <div className="solicitud-detail-container">

        <header className="detail-topbar">

          <Link
            className="back-link"
            to="/solicitudes"
          >
            ← Volver a solicitudes
          </Link>

          <h1 className="detail-title">
            Análisis de solicitud
          </h1>

          <p className="detail-subtitle">
            {solicitud.nombreEmpresa}
            {" · "}
            {solicitud.sector}
          </p>

        </header>

        <div className="detail-layout">

          {/* =========================================
              COLUMNA IZQUIERDA
              Datos + indicadores
             ========================================= */}

          <div className="detail-left-column">

            <section className="detail-card">

              <h2 className="detail-card-title">
                Datos de la solicitud
              </h2>

              <div className="info-grid">

                <div className="info-item">

                  <span className="info-label">
                    Empresa
                  </span>

                  <span className="info-value">
                    {
                      solicitud
                        .nombreEmpresa
                    }
                  </span>

                </div>

                <div className="info-item">

                  <span className="info-label">
                    Sector
                  </span>

                  <span className="info-value">
                    {
                      solicitud
                        .sector
                    }
                  </span>

                </div>

                <div className="info-item">

                  <span className="info-label">
                    Monto solicitado
                  </span>

                  <span className="info-value">

                    {new Intl.NumberFormat(
                      "es-GT",
                      {
                        style:
                          "currency",

                        currency:
                          "GTQ",
                      }
                    ).format(
                      solicitud
                        .montoSolicitado
                    )}

                  </span>

                </div>

                <div className="info-item">

                  <span className="info-label">
                    Plazo
                  </span>

                  <span className="info-value">
                    {
                      solicitud
                        .plazoMeses
                    }
                    {" "}
                    meses
                  </span>

                </div>

                <div className="info-item">

                  <span className="info-label">
                    Score
                  </span>

                  <span className="info-value">
                    {
                      solicitud
                        .scoreHistorial ??
                      "N/D"
                    }
                  </span>

                </div>

                <div className="info-item">

                  <span className="info-label">
                    Garantía
                  </span>

                  <span className="info-value">
                    {
                      solicitud
                        .garantiaOfrecida
                    }
                  </span>

                </div>

                <div className="info-item">

                  <span className="info-label">
                    Meses de operación
                  </span>

                  <span className="info-value">
                    {
                      solicitud
                        .mesesOperacion
                    }
                  </span>

                </div>

                <div className="info-item">

                  <span className="info-label">
                    Ventas anuales
                  </span>

                  <span className="info-value">

                    {solicitud
                      .ventasAnuales !=
                    null
                      ? new Intl
                          .NumberFormat(
                            "es-GT",
                            {
                              style:
                                "currency",

                              currency:
                                "GTQ",
                            }
                          )
                          .format(
                            solicitud
                              .ventasAnuales
                          )
                      : "N/D"}

                  </span>

                </div>

                <div className="info-item info-item-full">

                  <span className="info-label">
                    Destino de fondos
                  </span>

                  <span className="info-value">
                    {
                      solicitud
                        .destinoFondos
                    }
                  </span>

                </div>

              </div>

            </section>

            {/* =========================================
                INDICADORES FINANCIEROS
               ========================================= */}

            {indicadores ? (
              <FinancialIndicators
                indicadores={
                  indicadores
                }
              />
            ) : (
              <section className="financial-empty">

                <h3>
                  Indicadores financieros
                </h3>

                <p>
                  Esta solicitud todavía
                  no tiene indicadores
                  calculados.
                </p>

                <p className="financial-empty-hint">
                  Se calcularán
                  automáticamente al
                  ejecutar el análisis
                  con IA.
                </p>

              </section>
            )}

          </div>

          {/* =========================================
              COLUMNA DERECHA
              Análisis IA
             ========================================= */}

          <section className="detail-card">

            <div className="analysis-header">

              <div>

                <h2 className="detail-card-title">
                  Análisis con IA
                </h2>

              </div>

              {status && (
                <span
                  className={
                    statusClass()
                  }
                >
                  {status}
                </span>
              )}

            </div>

            <div className="analysis-actions">

              <button
                type="button"
                className="primary-button"
                onClick={
                  handleAnalyze
                }
                disabled={
                  analyzing
                }
              >
                {analyzing
                  ? "Analizando..."
                  : "Analizar con IA"}
              </button>

              {analyzing && (
                <button
                  type="button"
                  className="danger-button"
                  onClick={
                    handleCancel
                  }
                >
                  Cancelar análisis
                </button>
              )}

            </div>

            {runId && (

              <div className="analysis-meta">

                <div className="analysis-meta-row">

                  <span className="analysis-meta-label">
                    Run ID
                  </span>

                  <Link
                    className="analysis-run-link"
                    to={
                      `/observabilidad/${runId}`
                    }
                  >
                    {runId}
                  </Link>

                </div>

              </div>

            )}

            {analyzing && (

              <div className="analysis-progress">
                El agente está procesando
                la solicitud y validando
                políticas.
              </div>

            )}

            {dictamen && (
              <>

                <DictamenCard
                  dictamen={
                    dictamen
                  }
                />

                <HumanAuthorization
                  dictamen={
                    dictamen
                  }
                  onUpdated={
                    actualizado => {
                      setDictamen(
                        actualizado
                      );
                    }
                  }
                />

                {dictamen
                  .politicas &&
                  dictamen
                    .politicas
                    .length >
                    0 && (

                  <PolicyList
                    politicas={
                      dictamen
                        .politicas
                    }
                  />

                )}

              </>
            )}

            {guardrails && (

              <GuardrailsPanel
                guardrails={
                  guardrails
                }
              />

            )}

            {rawResponse && (

              <details className="raw-details">

                <summary>
                  Respuesta generada
                  por el modelo
                </summary>

                <pre className="result-json">
                  {rawResponse}
                </pre>

              </details>

            )}

          </section>

        </div>

      </div>

    </main>
  );
}