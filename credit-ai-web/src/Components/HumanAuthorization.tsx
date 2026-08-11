import {
  useState,
} from "react";

import type {
  Dictamen,
} from "../Types/dictamen";

import {
  confirmarDictamen,
  rechazarDictamen,
} from "../Api/DictamenesApi";

interface Props {
  dictamen: Dictamen;

  onUpdated: (
    dictamen: Dictamen
  ) => void;
}

export default function HumanAuthorization({
  dictamen,
  onUpdated,
}: Props) {
  const [loading, setLoading] =
    useState(false);

  const [error, setError] =
    useState<string | null>(
      null
    );

  const pendiente =
    dictamen.estado ===
      "PENDIENTE_AUTORIZACION" ||
    dictamen.estado ===
      "PendienteAutorizacion";

  if (
    !dictamen.requiereAutorizacionHumana ||
    !pendiente
  ) {
    return null;
  }

  async function confirmar() {
    try {
      setLoading(true);
      setError(null);

      const actualizado =
        await confirmarDictamen(
          dictamen.idDictamen
        );

      onUpdated(actualizado);
    }
    catch (error) {
      console.error(
        "Error confirmando dictamen:",
        error
      );

      setError(
        "No fue posible confirmar el dictamen."
      );
    }
    finally {
      setLoading(false);
    }
  }

  async function rechazar() {
    try {
      setLoading(true);
      setError(null);

      const actualizado =
        await rechazarDictamen(
          dictamen.idDictamen
        );

      onUpdated(actualizado);
    }
    catch (error) {
      console.error(
        "Error rechazando dictamen:",
        error
      );

      setError(
        "No fue posible rechazar el dictamen."
      );
    }
    finally {
      setLoading(false);
    }
  }

  return (
    <section className="human-authorization">

      <div className="human-authorization-header">

        <div>
          <h3>
            Autorización humana requerida
          </h3>

          <p>
            El dictamen requiere la decisión
            final de un analista.
          </p>
        </div>

        <span className="human-badge">
          Pendiente
        </span>

      </div>

      <div className="human-actions">

        <button
          type="button"
          className="confirm-button"
          onClick={confirmar}
          disabled={loading}
        >
          {loading
            ? "Procesando..."
            : "Autorizar"}
        </button>

        <button
          type="button"
          className="reject-button"
          onClick={rechazar}
          disabled={loading}
        >
          Rechazar
        </button>

      </div>

      {error && (
        <div className="human-error">
          {error}
        </div>
      )}

    </section>
  );
}