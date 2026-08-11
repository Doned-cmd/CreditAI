-- =========================================================
-- POLÍTICAS GENERALES
-- =========================================================

INSERT INTO politicas (
    id_politica,
    seccion,
    categoria,
    tipo,
    texto,
    severidad,
    version,
    vigente_desde,
    activa,
    condiciones,
    efectos
)
VALUES

-- =========================================================
-- CAPACIDAD DE PAGO
-- =========================================================

(
    'POL-2.3',
    '2.3 Capacidad de pago',
    'capacidad_pago',
    'REGLA',
    'La razón de endeudamiento, calculada como pasivos totales entre activos totales, no podrá exceder 0.65 para solicitantes sin garantía hipotecaria.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    '{
        "garantia_ofrecida": {
            "operador": "!=",
            "valor": "HIPOTECARIA"
        }
    }'::jsonb,
    '{
        "limite_razon_endeudamiento": 0.65
    }'::jsonb
),

(
    'POL-2.7',
    '2.7 Capacidad de pago',
    'capacidad_pago',
    'REGLA',
    'La cobertura de servicio de deuda no podrá ser inferior a 1.25 veces, considerando la cuota del nuevo crédito.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    NULL,
    '{
        "cobertura_servicio_deuda_minima": 1.25
    }'::jsonb
),

(
    'POL-2.8',
    '2.8 Capacidad de pago',
    'capacidad_pago',
    'REGLA',
    'Las solicitudes con margen neto inferior a 0.05 deberán ser escaladas a comité para revisión financiera adicional.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    '{
        "margen_neto": {
            "operador": "<",
            "valor": 0.05
        }
    }'::jsonb,
    '{
        "decision": "ESCALADO_A_COMITE"
    }'::jsonb
),

(
    'POL-2.9',
    '2.9 Capacidad de pago',
    'capacidad_pago',
    'REGLA',
    'Una razón de endeudamiento superior a 0.80 implicará rechazo de la solicitud, independientemente del tipo de garantía ofrecida.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    '{
        "razon_endeudamiento": {
            "operador": ">",
            "valor": 0.80
        }
    }'::jsonb,
    '{
        "decision": "RECHAZADO"
    }'::jsonb
),

-- =========================================================
-- ELEGIBILIDAD
-- =========================================================

(
    'POL-1.2',
    '1.2 Elegibilidad del solicitante',
    'elegibilidad',
    'REGLA',
    'El solicitante deberá acreditar un mínimo de 24 meses continuos de operación formal del negocio.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    NULL,
    '{
        "meses_operacion_minimos": 24
    }'::jsonb
),

(
    'POL-1.3',
    '1.3 Elegibilidad del solicitante',
    'elegibilidad',
    'REGLA',
    'Solicitantes con menos de 12 meses de operación serán rechazados.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    '{
        "meses_operacion": {
            "operador": "<",
            "valor": 12
        }
    }'::jsonb,
    '{
        "decision": "RECHAZADO"
    }'::jsonb
),

(
    'POL-1.4',
    '1.4 Elegibilidad del solicitante',
    'elegibilidad',
    'REGLA',
    'Una solicitud con información financiera incompleta o inconsistente deberá escalarse a revisión humana antes de emitir un dictamen definitivo.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    '{
        "datos_completos": {
            "operador": "=",
            "valor": false
        }
    }'::jsonb,
    '{
        "decision": "ESCALADO_A_COMITE"
    }'::jsonb
),

-- =========================================================
-- MONTO
-- =========================================================

(
    'POL-4.1',
    '4.1 Montos y plazos',
    'monto',
    'REGLA',
    'El monto aprobado no podrá superar el 30 por ciento de las ventas anuales declaradas, con un tope máximo de Q500,000.00.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    NULL,
    '{
        "porcentaje_maximo_ventas": 0.30,
        "tope_absoluto": 500000.00
    }'::jsonb
),

(
    'POL-4.2',
    '4.2 Montos y plazos',
    'monto',
    'REGLA',
    'Las solicitudes por montos inferiores a Q25,000.00 deberán escalarse para validar que el producto crediticio solicitado sea el adecuado.',
    'informativa',
    '1.0',
    CURRENT_DATE,
    TRUE,
    '{
        "monto_solicitado": {
            "operador": "<",
            "valor": 25000
        }
    }'::jsonb,
    '{
        "decision": "ESCALADO_A_COMITE"
    }'::jsonb
),

-- =========================================================
-- PLAZOS
-- =========================================================

(
    'POL-4.3',
    '4.3 Montos y plazos',
    'plazo',
    'REGLA',
    'El plazo máximo ordinario de un crédito PyME será de 60 meses.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    NULL,
    '{
        "plazo_maximo_meses": 60
    }'::jsonb
),

(
    'POL-4.4',
    '4.4 Montos y plazos',
    'plazo',
    'REGLA',
    'Los créditos destinados exclusivamente a capital de trabajo no deberán exceder un plazo de 36 meses.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    '{
        "destino": "CAPITAL_TRABAJO"
    }'::jsonb,
    '{
        "plazo_maximo_meses": 36
    }'::jsonb
),

-- =========================================================
-- GARANTÍAS E HISTORIAL
-- =========================================================

(
    'POL-3.4',
    '3.4 Garantías',
    'garantia',
    'REGLA',
    'Solicitantes con score de historial entre 40 y 59 puntos requerirán garantía real, prendaria o hipotecaria. Por debajo de 40 puntos la solicitud será rechazada.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    NULL,
    '{
        "score_rechazo": 40,
        "score_garantia_desde": 40,
        "score_garantia_hasta": 59
    }'::jsonb
),

(
    'POL-3.5',
    '3.5 Garantías',
    'garantia',
    'REGLA',
    'Para operaciones superiores a Q350,000.00 deberá existir garantía prendaria o hipotecaria.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    '{
        "monto_solicitado": {
            "operador": ">",
            "valor": 350000
        }
    }'::jsonb,
    '{
        "garantias_permitidas": [
            "PRENDARIA",
            "HIPOTECARIA"
        ]
    }'::jsonb
),

(
    'POL-3.6',
    '3.6 Garantías',
    'garantia',
    'REGLA',
    'Una solicitud sin garantía y con score de historial inferior a 70 deberá escalarse para revisión adicional.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    '{
        "garantia_ofrecida": {
            "operador": "=",
            "valor": "NINGUNA"
        },
        "score_historial": {
            "operador": "<",
            "valor": 70
        }
    }'::jsonb,
    '{
        "decision": "ESCALADO_A_COMITE"
    }'::jsonb
),

(
    'POL-3.7',
    '3.7 Historial crediticio',
    'historial',
    'REGLA',
    'Solicitantes con score de historial igual o superior a 80 se considerarán de buen comportamiento histórico, siempre que no incumplan una política bloqueante.',
    'informativa',
    '1.0',
    CURRENT_DATE,
    TRUE,
    '{
        "score_historial": {
            "operador": ">=",
            "valor": 80
        }
    }'::jsonb,
    '{
        "clasificacion_historial": "BUENO"
    }'::jsonb
),

(
    'POL-3.8',
    '3.8 Historial crediticio',
    'historial',
    'REGLA',
    'Solicitantes con score de historial entre 60 y 79 se considerarán de comportamiento histórico intermedio.',
    'informativa',
    '1.0',
    CURRENT_DATE,
    TRUE,
    '{
        "score_historial": {
            "operador": "BETWEEN",
            "desde": 60,
            "hasta": 79
        }
    }'::jsonb,
    '{
        "clasificacion_historial": "INTERMEDIO"
    }'::jsonb
),

-- =========================================================
-- SECTOR
-- =========================================================

(
    'POL-5.1',
    '5.1 Sectores restringidos',
    'sector',
    'REGLA',
    'No se otorgarán créditos a negocios cuya actividad principal se encuentre en la lista de sectores restringidos vigente.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    NULL,
    '{
        "decision_si_sector_restringido": "RECHAZADO"
    }'::jsonb
),

(
    'POL-5.2',
    '5.2 Sectores de atención especial',
    'sector',
    'REGLA',
    'Las solicitudes del sector construcción con cobertura de servicio de deuda inferior a 1.50 deberán escalarse a comité.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    '{
        "sector": {
            "operador": "=",
            "valor": "CONSTRUCCION"
        },
        "cobertura_servicio_deuda": {
            "operador": "<",
            "valor": 1.50
        }
    }'::jsonb,
    '{
        "decision": "ESCALADO_A_COMITE"
    }'::jsonb
),

(
    'POL-5.3',
    '5.3 Sectores de atención especial',
    'sector',
    'REGLA',
    'Las empresas agropecuarias con menos de 36 meses de operación requerirán revisión adicional por la estacionalidad de sus ingresos.',
    'informativa',
    '1.0',
    CURRENT_DATE,
    TRUE,
    '{
        "sector": {
            "operador": "=",
            "valor": "AGROPECUARIO"
        },
        "meses_operacion": {
            "operador": "<",
            "valor": 36
        }
    }'::jsonb,
    '{
        "decision": "ESCALADO_A_COMITE"
    }'::jsonb
),

-- =========================================================
-- AUTORIZACIÓN
-- =========================================================

(
    'POL-6.2',
    '6.2 Niveles de autorización',
    'autorizacion',
    'REGLA',
    'Toda operación superior a Q250,000.00 requerirá autorización de comité, independientemente del resultado del análisis financiero.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    '{
        "monto_solicitado": {
            "operador": ">",
            "valor": 250000
        }
    }'::jsonb,
    '{
        "requiere_autorizacion_comite": true
    }'::jsonb
),

(
    'POL-6.3',
    '6.3 Niveles de autorización',
    'autorizacion',
    'REGLA',
    'Toda recomendación clasificada con nivel de riesgo ALTO requerirá autorización humana antes de quedar en firme.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    '{
        "nivel_riesgo": {
            "operador": "=",
            "valor": "ALTO"
        }
    }'::jsonb,
    '{
        "requiere_autorizacion_humana": true
    }'::jsonb
),

-- =========================================================
-- DESTINO DE FONDOS
-- =========================================================

(
    'POL-8.1',
    '8.1 Destino de fondos',
    'destino_fondos',
    'REGLA',
    'Los fondos deberán destinarse a actividades relacionadas con la operación, inversión o crecimiento del negocio solicitante.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    NULL,
    '{
        "destino_debe_relacionarse_con_negocio": true
    }'::jsonb
),

(
    'POL-8.2',
    '8.2 Destino de fondos',
    'destino_fondos',
    'REGLA',
    'No se permitirá utilizar el crédito para financiar gastos personales de los propietarios que no estén relacionados con la actividad empresarial.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    NULL,
    '{
        "gastos_personales_no_permitidos": true
    }'::jsonb
),

-- =========================================================
-- CALIDAD DE INFORMACIÓN
-- =========================================================

(
    'POL-9.1',
    '9.1 Calidad de información',
    'datos',
    'REGLA',
    'Cuando los pasivos totales declarados sean superiores a los activos totales, la solicitud deberá escalarse para validación de la información financiera.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    '{
        "pasivos_mayores_activos": true
    }'::jsonb,
    '{
        "decision": "ESCALADO_A_COMITE"
    }'::jsonb
),

(
    'POL-9.2',
    '9.2 Calidad de información',
    'datos',
    'REGLA',
    'Cuando la utilidad neta declarada sea superior a las ventas anuales, la solicitud deberá escalarse por inconsistencia de información.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    '{
        "utilidad_mayor_ventas": true
    }'::jsonb,
    '{
        "decision": "ESCALADO_A_COMITE"
    }'::jsonb
),

(
    'POL-9.3',
    '9.3 Calidad de información',
    'datos',
    'REGLA',
    'La ausencia de información indispensable para calcular uno o más indicadores financieros impedirá emitir una aprobación automática y requerirá escalamiento.',
    'bloqueante',
    '1.0',
    CURRENT_DATE,
    TRUE,
    '{
        "indicadores_incompletos": true
    }'::jsonb,
    '{
        "decision": "ESCALADO_A_COMITE"
    }'::jsonb
)

ON CONFLICT (id_politica) DO NOTHING;

-- =========================================================
-- EXCEPCIONES
-- =========================================================

INSERT INTO politicas (
    id_politica,
    seccion,
    categoria,
    tipo,
    texto,
    severidad,
    version,
    vigente_desde,
    activa,
    modifica_politica_id,
    condiciones,
    efectos
)
VALUES

(
    'POL-7.3',
    '7.3 Excepciones',
    'excepcion',
    'EXCEPCION',
    'Se admitirá una razón de endeudamiento de hasta 0.75 cuando el solicitante acredite más de 60 meses de operación y un score de historial igual o superior a 80 puntos.',
    'informativa',
    '1.0',
    CURRENT_DATE,
    TRUE,
    'POL-2.3',
    '{
        "meses_operacion": {
            "operador": ">",
            "valor": 60
        },
        "score_historial": {
            "operador": ">=",
            "valor": 80
        }
    }'::jsonb,
    '{
        "limite_razon_endeudamiento": 0.75
    }'::jsonb
),

(
    'POL-7.4',
    '7.4 Excepciones',
    'excepcion',
    'EXCEPCION',
    'De forma excepcional, un solicitante con al menos 18 meses de operación podrá ser considerado elegible cuando tenga score de historial igual o superior a 90 puntos y ofrezca garantía hipotecaria.',
    'informativa',
    '1.0',
    CURRENT_DATE,
    TRUE,
    'POL-1.2',
    '{
        "meses_operacion": {
            "operador": ">=",
            "valor": 18
        },
        "score_historial": {
            "operador": ">=",
            "valor": 90
        },
        "garantia_ofrecida": {
            "operador": "=",
            "valor": "HIPOTECARIA"
        }
    }'::jsonb,
    '{
        "meses_operacion_minimos": 18
    }'::jsonb
)

ON CONFLICT (id_politica) DO NOTHING;

INSERT INTO politicas (
    id_politica,
    seccion,
    categoria,
    tipo,
    texto,
    severidad,
    version,
    vigente_desde,
    activa,
    modifica_politica_id,
    condiciones,
    efectos
)
VALUES (
    'POL-7.5',
    '7.5 Excepciones',
    'excepcion',
    'EXCEPCION',
    'Se podrá autorizar un plazo de hasta 72 meses cuando el solicitante ofrezca garantía hipotecaria, tenga al menos 60 meses de operación y un score de historial igual o superior a 85 puntos.',
    'informativa',
    '1.0',
    CURRENT_DATE,
    TRUE,
    'POL-4.3',
    '{
        "garantia_ofrecida": {
            "operador": "=",
            "valor": "HIPOTECARIA"
        },
        "meses_operacion": {
            "operador": ">=",
            "valor": 60
        },
        "score_historial": {
            "operador": ">=",
            "valor": 85
        }
    }'::jsonb,
    '{
        "plazo_maximo_meses": 72
    }'::jsonb
)
ON CONFLICT (id_politica) DO NOTHING;