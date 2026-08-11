import {
  useEffect,
  useRef,
  useState,
} from "react";

import {
  consultarCarteraStream,
  obtenerMetricasCartera,
} from "../Api/CarteraApi";

import type {
  MetricasCartera,
} from "../Types/MetricasCartera";

import "./css/CarteraPage.css";

export default function CarteraPage() {
  const [pregunta, setPregunta] =
    useState("");

  const [respuesta, setRespuesta] =
    useState("");

  const [status, setStatus] =
    useState("");

  const [runId, setRunId] =
    useState<string | null>(
      null
    );

  const [
    consultando,
    setConsultando,
  ] =
    useState(false);

  const [
    metricas,
    setMetricas,
  ] =
    useState<MetricasCartera | null>(
      null
    );

  const [
    loadingMetricas,
    setLoadingMetricas,
  ] =
    useState(true);

  const [
    errorMetricas,
    setErrorMetricas,
  ] =
    useState<string | null>(
      null
    );

  const abortController =
    useRef<AbortController | null>(
      null
    );

  // ============================================
  // CARGA DE MÉTRICAS DETERMINÍSTICAS
  // ============================================

  useEffect(() => {
    async function cargarMetricas() {
      try {
        setLoadingMetricas(
          true
        );

        setErrorMetricas(
          null
        );

        const data =
          await obtenerMetricasCartera();

        setMetricas(
          data
        );
      }
      catch (error) {
        console.error(
          "Error cargando métricas:",
          error
        );

        setErrorMetricas(
          "No fue posible cargar las métricas."
        );
      }
      finally {
        setLoadingMetricas(
          false
        );
      }
    }

    cargarMetricas();
  }, []);

  // ============================================
  // CONSULTA AL AGENTE
  // ============================================

  async function consultar() {
    if (!pregunta.trim()) {
      return;
    }

    abortController.current =
      new AbortController();

    setConsultando(
      true
    );

    setRespuesta("");
    setRunId(null);

    setStatus(
      "Consultando cartera..."
    );

    try {
      await consultarCarteraStream(
        pregunta,
        {
          onStarted(data) {
            setRunId(
              data.idRun
            );

            setStatus(
              "Analizando métricas..."
            );
          },

          onToken(data) {
            setRespuesta(
              previous =>
                previous +
                data.contenido
            );
          },

          onCompleted(data) {
            setRespuesta(
              data.respuesta
            );

            setStatus(
              "Consulta completada"
            );

            setConsultando(
              false
            );
          },

          onError(data) {
            setStatus(
              data.mensaje ??
              "Error consultando cartera."
            );

            setConsultando(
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
          "Consulta cancelada"
        );
      }
      else {
        console.error(
          error
        );

        setStatus(
          "Ocurrió un error."
        );
      }
    }
    finally {
      setConsultando(
        false
      );

      abortController.current =
        null;
    }
  }

  function cancelar() {
    abortController
      .current
      ?.abort();

    setStatus(
      "Cancelando consulta..."
    );
  }

  function formatoMoneda(
    value: number
  ) {
    return new Intl.NumberFormat(
      "es-GT",
      {
        style: "currency",
        currency: "GTQ",
      }
    ).format(
      value
    );
  }

  return (
    <main className="cartera-page">

      <div className="cartera-container">

        <header className="cartera-header">

          <div>

            <h1>
              Análisis de cartera
            </h1>

            <p>
              Métricas agregadas y consultas
              mediante el agente especializado.
            </p>

          </div>

        </header>

        {/* =========================================
            MÉTRICAS
           ========================================= */}

        <section className="metricas-section">

          <div className="metricas-title-row">

            <div>

              <h2>
                Métricas de cartera
              </h2>

              <p>
                Indicadores calculados directamente
                sobre los dictámenes registrados.
              </p>

            </div>

            {metricas && (
              <span className="metricas-total">
                {metricas.totalDictamenes}
                {" "}
                dictámenes procesados
              </span>
            )}

          </div>

          {loadingMetricas && (
            <div className="metricas-loading">
              Cargando métricas...
            </div>
          )}

          {errorMetricas && (
            <div className="metricas-error">
              {errorMetricas}
            </div>
          )}

          {metricas && (
            <div className="metricas-grid">

              {/* ==================================
                  MÉTRICA 1
                  PROCESADOS POR ESTADO
                 ================================== */}

              <article className="metrica-card">

                <div className="metrica-header">

                  <span className="metrica-label">
                    Dictámenes por estado
                  </span>

                </div>

                <div className="decision-list">

                  <div className="decision-row">

                    <span>
                      Aprobados
                    </span>

                    <strong className="decision-approved">
                      {
                        metricas
                          .decisiones
                          .aprobados
                      }
                    </strong>

                  </div>

                  <div className="decision-row">

                    <span>
                      Rechazados
                    </span>

                    <strong className="decision-rejected">
                      {
                        metricas
                          .decisiones
                          .rechazados
                      }
                    </strong>

                  </div>

                  <div className="decision-row">

                    <span>
                      Escalados
                    </span>

                    <strong className="decision-escalated">
                      {
                        metricas
                          .decisiones
                          .escaladosComite
                      }
                    </strong>

                  </div>

                </div>

              </article>

              {/* ==================================
                  MÉTRICA 2
                  MONTO PROMEDIO
                 ================================== */}

              <article className="metrica-card">

                <div className="metrica-header">

                  <span className="metrica-label">
                    Monto promedio recomendado
                  </span>

                </div>

                <div className="metrica-value">
                  {formatoMoneda(
                    metricas
                      .montos
                      .recomendadoPromedio
                  )}
                </div>

                <p className="metrica-description">
                  Promedio de los montos recomendados
                  en los dictámenes generados.
                </p>

              </article>

              {/* ==================================
                  MÉTRICA 3
                  TASA ESCALAMIENTO
                 ================================== */}

              <article className="metrica-card">

                <div className="metrica-header">

                  <span className="metrica-label">
                    Tasa de escalamiento
                  </span>

                </div>

                <div className="metrica-value">

                  {
                    metricas
                      .autorizacionHumana
                      .porcentaje
                      .toFixed(2)
                  }
                  %

                </div>

                <p className="metrica-description">

                  {
                    metricas
                      .autorizacionHumana
                      .total
                  }
                  {" "}
                  de{" "}
                  {
                    metricas
                      .totalDictamenes
                  }
                  {" "}
                  dictámenes requieren
                  autorización humana.

                </p>

              </article>

            </div>
          )}

        </section>

        {/* =========================================
            CONSULTA CON AGENTE
           ========================================= */}

        <section className="cartera-card">

          <label
            className="cartera-label"
            htmlFor="pregunta"
          >
            Pregunta sobre la cartera
          </label>

          <textarea
            id="pregunta"
            className="cartera-textarea"
            value={
              pregunta
            }
            onChange={
              event =>
                setPregunta(
                  event.target.value
                )
            }
            placeholder="Ej. ¿Cuántos dictámenes requieren autorización humana?"
            rows={
              4
            }
            disabled={
              consultando
            }
          />

          <div className="cartera-actions">

            <button
              type="button"
              className="primary-button"
              onClick={
                consultar
              }
              disabled={
                consultando ||
                !pregunta.trim()
              }
            >
              {consultando
                ? "Consultando..."
                : "Consultar con IA"}
            </button>

            {consultando && (
              <button
                type="button"
                className="danger-button"
                onClick={
                  cancelar
                }
              >
                Cancelar
              </button>
            )}

          </div>

          {status && (
            <div className="cartera-status">
              {status}
            </div>
          )}

          {runId && (
            <div className="cartera-run">

              <span>
                Run ID
              </span>

              <code>
                {runId}
              </code>

            </div>
          )}

        </section>

        {/* =========================================
            RESPUESTA DEL AGENTE
           ========================================= */}

        {respuesta && (
          <section className="cartera-card respuesta-card">

            <h2>
              Respuesta
            </h2>

            <div className="respuesta-text">
              {respuesta}
            </div>

          </section>
        )}

      </div>

    </main>
  );
}