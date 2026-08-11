import {
  BrowserRouter,
  Link,
  Navigate,
  Route,
  Routes,
} from "react-router-dom";


import SolicitudesPage from "./Pages/SolicitudesPage";
import SolicitudDetailPage from "./Pages/SolicitudDetailPage";
import CarteraPage from "./Pages/CarteraPage";
import ObservabilidadPage from "./Pages/ObservabilidadPage";
import DictamenesPage from "./Pages/DictamenesPage";
import DictamenDetailPage from "./Pages/DictamenDetailPage";
import "./App.css";

function App() {
  return (
    <BrowserRouter>

      <nav className="main-navbar">

        <Link
          className="navbar-brand"
          to="/solicitudes"
        >
          CreditAI
        </Link>

        <div className="navbar-links">

          <Link to="/solicitudes">
            Solicitudes
          </Link>

          <Link to="/cartera">
            Cartera
          </Link>
          <Link to="/dictamenes">
            Dictámenes
          </Link>

        </div>

      </nav>

      <Routes>

        <Route
          path="/"
          element={
            <Navigate
              to="/solicitudes"
              replace
            />
          }
        />

        <Route
          path="/solicitudes"
          element={
            <SolicitudesPage />
          }
        />

        <Route
          path="/solicitudes/:idSolicitud"
          element={
            <SolicitudDetailPage />
          }
        />

        <Route
          path="/cartera"
          element={
            <CarteraPage />
          }
        />

        <Route
          path="/observabilidad/:idRun"
          element={
            <ObservabilidadPage />
          }
        />

        <Route
          path="/dictamenes"
          element={
            <DictamenesPage />
          }
        />

        <Route
          path="/dictamenes/:idDictamen"
          element={
            <DictamenDetailPage />
          }
        />

      </Routes>

    </BrowserRouter>
  );
}


export default App;