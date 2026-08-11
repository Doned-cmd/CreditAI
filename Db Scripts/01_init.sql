CREATE EXTENSION IF NOT EXISTS pgcrypto;

CREATE TYPE sector_empresa AS ENUM (
    'COMERCIO',
    'MANUFACTURA',
    'SERVICIOS',
    'AGROPECUARIO',
    'TRANSPORTE',
    'CONSTRUCCION',
    'OTROS'
);

CREATE TYPE tipo_garantia AS ENUM (
    'NINGUNA',
    'FIDUCIARIA',
    'PRENDARIA',
    'HIPOTECARIA'
);

CREATE TYPE decision_dictamen AS ENUM (
    'APROBADO',
    'RECHAZADO',
    'ESCALADO_A_COMITE'
);

CREATE TYPE nivel_riesgo AS ENUM (
    'BAJO',
    'MEDIO',
    'ALTO'
);

CREATE TYPE estado_dictamen AS ENUM (
    'BORRADOR',
    'PENDIENTE_AUTORIZACION',
    'CONFIRMADO',
    'RECHAZADO_POR_ANALISTA'
);

CREATE TYPE tipo_politica AS ENUM (
    'REGLA',
    'EXCEPCION',
    'INFORMATIVA'
);

CREATE TYPE estado_agent_run AS ENUM (
    'EN_PROCESO',
    'COMPLETADO',
    'ERROR',
    'CANCELADO'
);