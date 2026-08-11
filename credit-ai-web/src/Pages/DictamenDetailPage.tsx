import {
  useEffect,
  useState,
} from "react";

import {
  Link,
  useParams,
} from "react-router-dom";

import type {
  Dictamen,
} from "../Types/dictamen";

import {
  obtenerDictamen,
} from "../Api/DictamenesApi";

import DictamenCard
  from "../Components/DictamenCard";

import PolicyList
  from "../Components/PolicyList";

import HumanAuthorization
  from "../Components/HumanAuthorization";

import "./css/DictamenDetailPage.css";
import "./css/FinancialIndicators.css";

export default function DictamenDetailPage() {
  const { idDictamen } =
    useParams();

  const [dictamen, setDictamen] =
    useState<Dictamen | null>(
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
      if (!idDictamen) {
        setLoading(false);
        return;
      }

      try {
        setLoading(true);

        const data =
          await obtenerDictamen(
            idDictamen
          );

        setDictamen(data);
      }
      catch (error) {
        console.error(error);

        setError(
          "No fue posible cargar el dictamen."
        );
      }
      finally {
        setLoading(false);
      }
    }

    cargar();
  }, [idDictamen]);

  if (loading) {
    return (
      <main className="dictamen-detail-page">
        Cargando dictamen...
      </main>
    );
  }

  if (error || !dictamen) {
    return (
      <main className="dictamen-detail-page">
        {error ??
          "Dictamen no encontrado."}
      </main>
    );
  }

  return (
    <main className="dictamen-detail-page">

      <div className="dictamen-detail-container">

        <header className="dictamen-detail-header">

          <Link
            to="/dictamenes"
            className="back-link"
          >
            ← Volver al historial
          </Link>

          <h1>
            Detalle del dictamen
          </h1>

          <p>
            {dictamen.idDictamen}
          </p>

        </header>

        <DictamenCard
          dictamen={dictamen}
        />

        <HumanAuthorization
          dictamen={dictamen}
          onUpdated={actualizado => {
  setDictamen(
    actualizado
  );
}}
        />

        {dictamen.politicas &&
          dictamen.politicas.length >
            0 && (

          <PolicyList
            politicas={
              dictamen.politicas
            }
          />

        )}

      </div>

    </main>
  );
}