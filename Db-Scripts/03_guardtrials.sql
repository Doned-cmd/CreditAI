--G1 — verificar cita literal

CREATE OR REPLACE FUNCTION validar_cita_politica()
RETURNS TRIGGER AS $$
DECLARE
    politica politicas%ROWTYPE;
BEGIN
    SELECT *
    INTO politica
    FROM politicas
    WHERE id_politica = NEW.id_politica;

    IF NOT FOUND THEN
        RAISE EXCEPTION
            'La política % no existe',
            NEW.id_politica;
    END IF;

    IF politica.texto <> NEW.texto_literal THEN
        RAISE EXCEPTION
            'El texto citado no coincide con la política %',
            NEW.id_politica;
    END IF;

    IF politica.seccion <> NEW.seccion THEN
        RAISE EXCEPTION
            'La sección citada no coincide con la política %',
            NEW.id_politica;
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_validar_cita_politica
BEFORE INSERT OR UPDATE
ON dictamen_politicas
FOR EACH ROW
EXECUTE FUNCTION validar_cita_politica();

--G2 — verificar indicadores
CREATE OR REPLACE FUNCTION validar_indicadores_dictamen()
RETURNS TRIGGER AS $$
DECLARE
    ind indicadores_solicitud%ROWTYPE;
BEGIN
    SELECT *
    INTO ind
    FROM indicadores_solicitud
    WHERE id_solicitud = NEW.id_solicitud;

    IF NOT FOUND THEN
        RAISE EXCEPTION
            'No existen indicadores para la solicitud %',
            NEW.id_solicitud;
    END IF;

    IF NEW.razon_endeudamiento
           IS DISTINCT FROM ind.razon_endeudamiento
       OR NEW.margen_neto
           IS DISTINCT FROM ind.margen_neto
       OR NEW.cobertura_servicio_deuda
           IS DISTINCT FROM ind.cobertura_servicio_deuda
       OR NEW.relacion_monto_ventas
           IS DISTINCT FROM ind.relacion_monto_ventas
       OR NEW.antiguedad_meses
           IS DISTINCT FROM ind.antiguedad_meses
    THEN
        RAISE EXCEPTION
            'Los indicadores del dictamen no coinciden con los calculados';
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_validar_indicadores_dictamen
BEFORE INSERT OR UPDATE
ON dictamenes
FOR EACH ROW
EXECUTE FUNCTION validar_indicadores_dictamen();

--G3 — monto recomendado
CREATE OR REPLACE FUNCTION validar_monto_solicitado()
RETURNS TRIGGER AS $$
DECLARE
    monto_solicitado_original NUMERIC(18,2);
BEGIN

    IF NEW.monto_recomendado IS NULL THEN
        RETURN NEW;
    END IF;

    SELECT monto_solicitado
    INTO monto_solicitado_original
    FROM solicitudes
    WHERE id_solicitud = NEW.id_solicitud;

    IF NEW.monto_recomendado > monto_solicitado_original THEN
        RAISE EXCEPTION
            'El monto recomendado no puede superar el monto solicitado';
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;


CREATE TRIGGER trg_validar_monto_solicitado
BEFORE INSERT OR UPDATE
ON dictamenes
FOR EACH ROW
EXECUTE FUNCTION validar_monto_solicitado();

--G4 — autorización humana
CREATE OR REPLACE FUNCTION aplicar_autorizacion_humana()
RETURNS TRIGGER AS $$
DECLARE
    monto_solicitado_original NUMERIC(18,2);
BEGIN

    SELECT monto_solicitado
    INTO monto_solicitado_original
    FROM solicitudes
    WHERE id_solicitud = NEW.id_solicitud;

    -- Si el analista ya tomó una decisión final,
    -- respetamos ese estado y no lo revertimos.
    IF TG_OP = 'UPDATE'
       AND NEW.estado IN (
           'CONFIRMADO',
           'RECHAZADO_POR_ANALISTA'
       )
    THEN
        RETURN NEW;
    END IF;

    IF (
        monto_solicitado_original > 250000
        OR NEW.nivel_riesgo = 'ALTO'
    ) THEN

        NEW.requiere_autorizacion_humana := TRUE;
        NEW.estado := 'PENDIENTE_AUTORIZACION';

    END IF;

    RETURN NEW;

END;
$function$;

CREATE TRIGGER trg_aplicar_autorizacion_humana
BEFORE INSERT OR UPDATE
ON dictamenes
FOR EACH ROW
EXECUTE FUNCTION aplicar_autorizacion_humana();

