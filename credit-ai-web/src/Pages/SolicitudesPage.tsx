import {
  useEffect,
  useState,
} from "react";

import {
  Link,
} from "react-router-dom";

import {
  obtenerSolicitudes,
} from "../Api/SolicitudesApi";

import type {
  PaginationInfo,
  Solicitud,
} from "../Types/Solicitud";

import "./css/SolicitudesPage.css";

export default function SolicitudesPage() {
  const [solicitudes, setSolicitudes] =
    useState<Solicitud[]>([]);

  const [loading, setLoading] =
    useState(true);

  const [error, setError] =
    useState<string | null>(
      null
    );

  const [page, setPage] =
    useState(1);

  const [pagination, setPagination] =
    useState<PaginationInfo | null>(
      null
    );

  const [search, setSearch] =
    useState("");

  const [
    searchApplied,
    setSearchApplied,
  ] =
    useState("");

  useEffect(() => {
    async function cargarSolicitudes() {
      try {
        setLoading(true);
        setError(null);

        const data =
          await obtenerSolicitudes(
            page,
            20,
            searchApplied
          );

        setSolicitudes(
          data.items
        );

        setPagination(
          data.pagination
        );
      }
      catch (error) {
        console.error(
          "Error cargando solicitudes:",
          error
        );

        setError(
          "No fue posible cargar las solicitudes."
        );
      }
      finally {
        setLoading(false);
      }
    }

    cargarSolicitudes();
  }, [
    page,
    searchApplied,
  ]);

  function aplicarBusqueda() {
    setPage(1);

    setSearchApplied(
      search.trim()
    );
  }

  function limpiarBusqueda() {
    setSearch("");
    setSearchApplied("");
    setPage(1);
  }

  function handleSearchKeyDown(
    event: React.KeyboardEvent<HTMLInputElement>
  ) {
    if (
      event.key ===
      "Enter"
    ) {
      aplicarBusqueda();
    }
  }

  function getScoreClass(
    score?: number | null
  ) {
    if (score == null) {
      return "";
    }

    if (score >= 80) {
      return "score-high";
    }

    if (score >= 60) {
      return "score-medium";
    }

    return "score-low";
  }

  if (
    loading &&
    solicitudes.length === 0
  ) {
    return (
      <main className="solicitudes-page">

        <div className="loading-state">

          <h2>
            Cargando solicitudes
          </h2>

          <p>
            Consultando la cartera de crédito...
          </p>

        </div>

      </main>
    );
  }

  if (error) {
    return (
      <main className="solicitudes-page">

        <div className="error-state">

          <h2>
            No se pudieron cargar
          </h2>

          <p>
            {error}
          </p>

        </div>

      </main>
    );
  }

  return (
    <main className="solicitudes-page">

      <div className="solicitudes-container">

        <header className="solicitudes-header">

          <div>

            <h1 className="solicitudes-title">
              Solicitudes de crédito
            </h1>

            <p className="solicitudes-subtitle">
              Preanálisis inteligente de solicitudes PyME
            </p>

          </div>

          <div className="solicitudes-count">

            <strong>
              {pagination?.totalItems ??
                solicitudes.length}
            </strong>
            {" "}
            solicitudes

          </div>

        </header>

        {/* ========================================
            BUSCADOR
           ======================================== */}

        <div className="search-container">

          <input
            type="text"
            className="search-input"
            value={search}
            onChange={
              event =>
                setSearch(
                  event.target.value
                )
            }
            onKeyDown={
              handleSearchKeyDown
            }
            placeholder="Buscar empresa..."
          />

          <button
            type="button"
            className="search-button"
            onClick={
              aplicarBusqueda
            }
            disabled={
              loading
            }
          >
            Buscar
          </button>

          {searchApplied && (
            <button
              type="button"
              className="clear-search-button"
              onClick={
                limpiarBusqueda
              }
              disabled={
                loading
              }
            >
              Limpiar
            </button>
          )}

        </div>

        {/* ========================================
            BÚSQUEDA ACTIVA
           ======================================== */}

        {searchApplied && (
          <div className="search-result-info">

            Resultados para:

            <strong>
              {" "}
              "{searchApplied}"
            </strong>

          </div>
        )}

        {/* ========================================
            LOADING DE PAGINACIÓN/BÚSQUEDA
           ======================================== */}

        {loading && (
          <div className="table-loading">
            Actualizando resultados...
          </div>
        )}

        {!loading &&
        solicitudes.length === 0 ? (

          <div className="empty-state">

            {searchApplied
              ? `No se encontraron empresas que coincidan con "${searchApplied}".`
              : "No hay solicitudes disponibles."}

          </div>

        ) : (

          <>
            <section className="table-card">

              <div className="table-wrapper">

                <table className="solicitudes-table">

                  <thead>

                    <tr>

                      <th>
                        Empresa
                      </th>

                      <th>
                        Sector
                      </th>

                      <th>
                        Monto
                      </th>

                      <th>
                        Plazo
                      </th>

                      <th>
                        Score
                      </th>

                      <th>
                        Garantía
                      </th>

                      <th>
                        Acción
                      </th>

                    </tr>

                  </thead>

                  <tbody>

                    {solicitudes.map(
                      solicitud => (

                        <tr
                          key={
                            solicitud.idSolicitud
                          }
                        >

                          <td>

                            <div className="company-cell">

                              <span className="company-name">
                                {
                                  solicitud.nombreEmpresa
                                }
                              </span>

                              <span className="company-id">
                                {
                                  solicitud.idSolicitud.slice(
                                    0,
                                    8
                                  )
                                }
                              </span>

                            </div>

                          </td>

                          <td>

                            <span className="badge badge-sector">
                              {
                                solicitud.sector
                              }
                            </span>

                          </td>

                          <td className="amount-cell">

                            {new Intl.NumberFormat(
                              "es-GT",
                              {
                                style:
                                  "currency",

                                currency:
                                  "GTQ",
                              }
                            ).format(
                              solicitud.montoSolicitado
                            )}

                          </td>

                          <td>
                            {
                              solicitud.plazoMeses
                            }
                            {" "}
                            meses
                          </td>

                          <td>

                            <span
                              className={
                                `score ${
                                  getScoreClass(
                                    solicitud.scoreHistorial
                                  )
                                }`
                              }
                            >
                              {
                                solicitud.scoreHistorial ??
                                "N/D"
                              }
                            </span>

                          </td>

                          <td>

                            <span className="badge badge-guarantee">
                              {
                                solicitud.garantiaOfrecida
                              }
                            </span>

                          </td>

                          <td>

                            <Link
                              className="action-link"
                              to={
                                `/solicitudes/${solicitud.idSolicitud}`
                              }
                            >
                              Analizar
                            </Link>

                          </td>

                        </tr>

                      )
                    )}

                  </tbody>

                </table>

              </div>

            </section>

            {pagination && (
              <div className="pagination">

                <div className="pagination-info">

                  Página{" "}

                  <strong>
                    {
                      pagination.page
                    }
                  </strong>

                  {" "}
                  de{" "}

                  <strong>
                    {
                      pagination.totalPages
                    }
                  </strong>

                </div>

                <div className="pagination-actions">

                  <button
                    type="button"
                    className="pagination-button"
                    onClick={() =>
                      setPage(
                        previous =>
                          previous - 1
                      )
                    }
                    disabled={
                      loading ||
                      !pagination
                        .hasPreviousPage
                    }
                  >
                    ← Anterior
                  </button>

                  <button
                    type="button"
                    className="pagination-button"
                    onClick={() =>
                      setPage(
                        previous =>
                          previous + 1
                      )
                    }
                    disabled={
                      loading ||
                      !pagination
                        .hasNextPage
                    }
                  >
                    Siguiente →
                  </button>

                </div>

              </div>
            )}

          </>

        )}

      </div>

    </main>
  );
}