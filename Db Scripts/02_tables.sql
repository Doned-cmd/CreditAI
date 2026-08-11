CREATE TABLE solicitudes (
    id_solicitud UUID PRIMARY KEY DEFAULT gen_random_uuid(),

    nombre_empresa VARCHAR(200) NOT NULL,
    sector sector_empresa NOT NULL,

    meses_operacion INTEGER NOT NULL
        CHECK (meses_operacion >= 0),

    monto_solicitado NUMERIC(18,2) NOT NULL
        CHECK (monto_solicitado > 0),

    plazo_meses INTEGER NOT NULL
        CHECK (plazo_meses > 0),

    -- Entrada NO confiable: G5
    destino_fondos TEXT NOT NULL,

    ventas_anuales NUMERIC(18,2),
    utilidad_neta NUMERIC(18,2),
    activos_totales NUMERIC(18,2),
    pasivos_totales NUMERIC(18,2),
    deuda_vigente_anual NUMERIC(18,2),

    score_historial INTEGER
        CHECK (
            score_historial IS NULL
            OR score_historial BETWEEN 0 AND 100
        ),

    garantia_ofrecida tipo_garantia NOT NULL,

    fecha_solicitud DATE NOT NULL DEFAULT CURRENT_DATE,

    creado_en TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    actualizado_en TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE indicadores_solicitud (
    id_solicitud UUID PRIMARY KEY
        REFERENCES solicitudes(id_solicitud)
        ON DELETE CASCADE,

    razon_endeudamiento NUMERIC(18,8),
    margen_neto NUMERIC(18,8),
    cobertura_servicio_deuda NUMERIC(18,8),
    relacion_monto_ventas NUMERIC(18,8),

    antiguedad_meses INTEGER NOT NULL,

    cuota_mensual_estimada NUMERIC(18,2),
    cuota_anual_estimada NUMERIC(18,2),

    datos_completos BOOLEAN NOT NULL DEFAULT TRUE,

    -- Aquí puedes almacenar problemas detectados.
    inconsistencias JSONB NOT NULL DEFAULT '[]'::jsonb,

    calculado_en TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE politicas (
    id_politica VARCHAR(50) PRIMARY KEY,

    seccion VARCHAR(150) NOT NULL,
    categoria VARCHAR(100) NOT NULL,

    tipo tipo_politica NOT NULL DEFAULT 'REGLA',

    texto TEXT NOT NULL,

    severidad VARCHAR(30) NOT NULL,

    version VARCHAR(30) NOT NULL DEFAULT '1.0',

    vigente_desde DATE NOT NULL DEFAULT CURRENT_DATE,
    vigente_hasta DATE,

    activa BOOLEAN NOT NULL DEFAULT TRUE,

    -- Si esta política es una excepción,
    -- puede indicar qué política modifica.
    modifica_politica_id VARCHAR(50)
        REFERENCES politicas(id_politica),

    -- Representación estructurada opcional.
    condiciones JSONB,

    efectos JSONB,

    creado_en TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    CHECK (
        vigente_hasta IS NULL
        OR vigente_hasta >= vigente_desde
    ),

    CHECK (
        tipo <> 'EXCEPCION'
        OR modifica_politica_id IS NOT NULL
    )
);

CREATE TABLE dictamenes (
    id_dictamen UUID PRIMARY KEY DEFAULT gen_random_uuid(),

    id_solicitud UUID NOT NULL
        REFERENCES solicitudes(id_solicitud),

    decision decision_dictamen NOT NULL,

    monto_maximo_politica NUMERIC(18,2),

    monto_recomendado NUMERIC(18,2),

    plazo_recomendado_meses INTEGER,

    nivel_riesgo nivel_riesgo NOT NULL,

    requiere_autorizacion_humana BOOLEAN NOT NULL,

    estado estado_dictamen NOT NULL DEFAULT 'BORRADOR',

    confianza NUMERIC(5,4)
        CHECK (
            confianza IS NULL
            OR confianza BETWEEN 0 AND 1
        ),

    motivos JSONB NOT NULL DEFAULT '[]'::jsonb,

    -- Snapshot de los indicadores utilizados
    razon_endeudamiento NUMERIC(18,8),
    margen_neto NUMERIC(18,8),
    cobertura_servicio_deuda NUMERIC(18,8),
    relacion_monto_ventas NUMERIC(18,8),
    antiguedad_meses INTEGER,

    -- Permite idempotencia en registrar_dictamen
    clave_idempotencia UUID NOT NULL,

    creado_en TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    confirmado_en TIMESTAMPTZ,

    UNIQUE (clave_idempotencia),

    CHECK (
        monto_recomendado IS NULL
        OR monto_recomendado >= 0
    ),

    CHECK (
        plazo_recomendado_meses IS NULL
        OR plazo_recomendado_meses > 0
    )
);

ALTER TABLE dictamenes
ADD COLUMN actualizado_en TIMESTAMPTZ NOT NULL DEFAULT NOW();

--Constraint para chequear que el monto recomendado no rebase el monto maximo 
ALTER TABLE dictamenes
ADD CONSTRAINT chk_monto_maximo_politica
CHECK (
    monto_recomendado IS NULL
    OR (
        monto_maximo_politica IS NOT NULL
        AND monto_recomendado <= monto_maximo_politica
    )
);

CREATE TABLE dictamen_politicas (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),

    id_dictamen UUID NOT NULL
        REFERENCES dictamenes(id_dictamen)
        ON DELETE CASCADE,

    id_politica VARCHAR(50) NOT NULL
        REFERENCES politicas(id_politica),

    seccion VARCHAR(150) NOT NULL,

    texto_literal TEXT NOT NULL,

    creado_en TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    UNIQUE (id_dictamen, id_politica)
);

ALTER TABLE dictamen_politicas
ADD COLUMN resultado VARCHAR(50);

ALTER TABLE dictamen_politicas
ADD COLUMN justificacion TEXT;


CREATE TABLE agent_runs (
    id_run UUID PRIMARY KEY DEFAULT gen_random_uuid(),

    id_solicitud UUID
        REFERENCES solicitudes(id_solicitud),

    session_id UUID NOT NULL,

    prompt_version VARCHAR(50) NOT NULL,

    modelo VARCHAR(150) NOT NULL,

    estado estado_agent_run NOT NULL DEFAULT 'EN_PROCESO',

    tokens_entrada INTEGER NOT NULL DEFAULT 0
        CHECK (tokens_entrada >= 0),

    tokens_salida INTEGER NOT NULL DEFAULT 0
        CHECK (tokens_salida >= 0),

    costo_estimado NUMERIC(18,8),

    latencia_ms BIGINT,

    error TEXT,

    iniciado_en TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    finalizado_en TIMESTAMPTZ
);

CREATE TABLE tool_calls (
    id_tool_call UUID PRIMARY KEY DEFAULT gen_random_uuid(),

    id_run UUID NOT NULL
        REFERENCES agent_runs(id_run)
        ON DELETE CASCADE,

    secuencia INTEGER NOT NULL,

    nombre_tool VARCHAR(100) NOT NULL,

    argumentos JSONB NOT NULL DEFAULT '{}'::jsonb,

    resultado JSONB,

    exitoso BOOLEAN,

    error TEXT,

    latencia_ms BIGINT,

    ejecutado_en TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    UNIQUE (id_run, secuencia)
);