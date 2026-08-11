import {
  useEffect,
  useState,
} from "react";

import {
  Link,
} from "react-router-dom";

import {
  obtenerDictamenes,
} from "../Api/DictamenesApi";

import type {
  DictamenHistorial,
  DictamenesResponse,
} from "../Types/DictamenHistorial";

import "./css/DictamenesPage.css";

export default function DictamenesPage() {
  const [dictamenes, setDictamenes] =
    useState<DictamenHistorial[]>([]);

  const [pagination, setPagination] =
    useState<
      DictamenesResponse["pagination"] |
      null
    >(null);

  const [page, setPage] =
    useState(1);

  const [loading, setLoading] =
    useState(true);

  const [error, setError] =
    useState<string | null>(
      null
    );

  useEffect(() => {
    async function cargar() {
      try {
        setLoading(true);
        setError(null);

        const response =
          await obtenerDictamenes(
            page,
            20
          );

        setDictamenes(
          response.items
        );

        setPagination(
          response.pagination
        );
      }
      catch (error) {
        console.error(error);

        setError(
          "No fue posible cargar el historial de dictámenes."
        );
      }
      finally {
        setLoading(false);
      }
    }

    cargar();
  }, [page]);

  function formatMoney(
    value: number
  ) {
    return new Intl.NumberFormat(
      "es-GT",
      {
        style: "currency",
        currency: "GTQ",
      }
    ).format(value);
  }

  function formatDate(
    value: string
  ) {
    return new Intl.DateTimeFormat(
      "es-GT",
      {
        dateStyle: "medium",
        timeStyle: "short",
      }
    ).format(
      new Date(value)
    );
  }

  function decisionClass(
    decision: string
  ) {
    const value =
      decision.toLowerCase();

    if (
      value.includes(
        "aprobado"
      )
    ) {
      return "decision-approved";
    }

    if (
      value.includes(
        "rechazado"
      )
    ) {
      return "decision-rejected";
    }

    return "decision-escalated";
  }

  if (loading) {
    return (
      <main className="dictamenes-page">
        <div className="dictamenes-state">
          Cargando historial...
        </div>
      </main>
    );
  }

  return (
    <main className="dictamenes-page">

      <div className="dictamenes-container">

        <header className="dictamenes-header">
          <div>
            <h1>
              Historial de dictámenes
            </h1>

            <p>
              Consulta las recomendaciones
              generadas por CreditAI y las
              decisiones pendientes de
              autorización.
            </p>
          </div>

          {pagination && (
            <div className="dictamenes-total">
              {pagination.totalItems}
              {" "}
              dictámenes
            </div>
          )}
        </header>

        {error && (
          <div className="dictamenes-error">
            {error}
          </div>
        )}

        <section className="dictamenes-table-card">

          <div className="dictamenes-table-wrapper">

            <table className="dictamenes-table">

              <thead>
                <tr>
                  <th>
                    Empresa
                  </th>

                  <th>
                    Decisión
                  </th>

                  <th>
                    Riesgo
                  </th>

                  <th>
                    Monto
                  </th>

                  <th>
                    Estado
                  </th>

                  <th>
                    Fecha
                  </th>

                  <th />
                </tr>
              </thead>

              <tbody>

                {dictamenes.map(
                  dictamen => (
                    <tr
                      key={
                        dictamen.idDictamen
                      }
                    >

                      <td>
                        <div className="empresa-cell">
                          <strong>
                            {
                              dictamen.nombreEmpresa
                            }
                          </strong>

                          <span>
                            {
                              dictamen.idSolicitud
                            }
                          </span>
                        </div>
                      </td>

                      <td>
                        <span
                          className={
                            `decision-badge ${
                              decisionClass(
                                dictamen.decision
                              )
                            }`
                          }
                        >
                          {
                            dictamen.decision
                          }
                        </span>
                      </td>

                      <td>
                        {
                          dictamen.nivelRiesgo
                        }
                      </td>

                      <td>
                        {formatMoney(
                          dictamen.montoRecomendado
                        )}
                      </td>

                      <td>
                        <span className="estado-badge">
                          {
                            dictamen.estado
                          }
                        </span>
                      </td>

                      <td>
                        {formatDate(
                          dictamen.creadoEn
                        )}
                      </td>

                      <td>
                        <Link
                          className="detail-button"
                          to={`/dictamenes/${dictamen.idDictamen}`}
                        >
                          Ver detalle
                        </Link>
                      </td>

                    </tr>
                  )
                )}

                {dictamenes.length ===
                  0 && (
                  <tr>
                    <td
                      colSpan={7}
                      className="empty-row"
                    >
                      No existen dictámenes.
                    </td>
                  </tr>
                )}

              </tbody>

            </table>

          </div>

          {pagination &&
            pagination.totalPages > 1 && (

            <div className="dictamenes-pagination">

              <button
                type="button"
                disabled={
                  !pagination
                    .hasPreviousPage
                }
                onClick={() =>
                  setPage(
                    previous =>
                      previous - 1
                  )
                }
              >
                ← Anterior
              </button>

              <span>
                Página
                {" "}
                {pagination.page}
                {" "}
                de
                {" "}
                {
                  pagination.totalPages
                }
              </span>

              <button
                type="button"
                disabled={
                  !pagination
                    .hasNextPage
                }
                onClick={() =>
                  setPage(
                    previous =>
                      previous + 1
                  )
                }
              >
                Siguiente →
              </button>

            </div>
          )}

        </section>

      </div>

    </main>
  );
}