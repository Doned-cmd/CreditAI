CREATE INDEX idx_solicitudes_fecha
ON solicitudes(fecha_solicitud);

CREATE INDEX idx_solicitudes_sector
ON solicitudes(sector);

CREATE INDEX idx_solicitudes_score
ON solicitudes(score_historial);

CREATE INDEX idx_politicas_categoria
ON politicas(categoria);

CREATE INDEX idx_politicas_activa
ON politicas(activa);

CREATE INDEX idx_politicas_vigencia
ON politicas(vigente_desde, vigente_hasta);

CREATE INDEX idx_politicas_modifica
ON politicas(modifica_politica_id);

CREATE INDEX idx_dictamenes_solicitud
ON dictamenes(id_solicitud);

CREATE INDEX idx_dictamenes_estado
ON dictamenes(estado);

CREATE INDEX idx_dictamenes_decision
ON dictamenes(decision);

CREATE INDEX idx_agent_runs_session
ON agent_runs(session_id);

CREATE INDEX idx_agent_runs_solicitud
ON agent_runs(id_solicitud);

CREATE INDEX idx_tool_calls_run
ON tool_calls(id_run);