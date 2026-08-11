using CreditAI.Evals.Models;
using CreditAI.Evals.Services;

var mode =
    args.FirstOrDefault()
    ?.Trim()
    .ToLowerInvariant()
    ?? "--discover";

var runCase =
    args
        .Skip(1)
        .FirstOrDefault();

if (
    mode != "--discover" &&
    mode != "--run" &&
    mode != "--run-case")
{
    Console.WriteLine(
        "Uso:");

    Console.WriteLine(
        "  dotnet run --project tests/CreditAI.Evals --discover");

    Console.WriteLine(
        "  dotnet run --project tests/CreditAI.Evals --run");

    Console.WriteLine(
        "  dotnet run --project tests/CreditAI.Evals --run-case 09");

    return;
}

var baseUrl =
    Environment.GetEnvironmentVariable(
        "CREDITAI_API_URL")
    ?? "http://localhost:5009";

using var httpClient =
    new HttpClient
    {
        BaseAddress =
            new Uri(baseUrl),

        Timeout =
            TimeSpan.FromMinutes(5)
    };

var solicitudClient =
    new SolicitudEvalClient(
        httpClient);

var factory =
    new EvalCaseFactory(
        solicitudClient);

Console.WriteLine();
Console.WriteLine(
    "CreditAI Agent Evaluations");

Console.WriteLine(
    "==========================");

Console.WriteLine();

Console.WriteLine(
    $"Modo: {mode}");

Console.WriteLine(
    $"API:  {baseUrl}");

Console.WriteLine();

var fixtures =
    await factory.CrearFixturesAsync();


// ==================================================
// MODO DISCOVER
// ==================================================

if (mode == "--discover")
{
    MostrarFixtures(
        fixtures);

    Console.WriteLine();

    Console.WriteLine(
        "IMPORTANTE:");

    Console.WriteLine(
        "No se realizó ninguna llamada al LLM.");

    Console.WriteLine(
        $"Fixtures preparados: {fixtures.Count}/10");

    if (fixtures.Count < 10)
    {
        Console.WriteLine(
            "Falta completar la batería antes de usar --run.");
    }
    else
    {
        Console.WriteLine(
            "La batería tiene los 10 casos requeridos.");
    }

    return;
}


// ==================================================
// VALIDACIÓN GENERAL DE FIXTURES
// ==================================================

if (fixtures.Count != 10)
{
    Console.WriteLine();

    Console.WriteLine(
        "EJECUCIÓN CANCELADA.");

    Console.WriteLine(
        $"Se esperaban 10 fixtures y existen {fixtures.Count}.");

    Console.WriteLine(
        "No se realizará ninguna llamada al LLM.");

    Environment.ExitCode =
        2;

    return;
}


// ==================================================
// VALIDACIÓN DE UUID DUPLICADOS
// ==================================================

var idsDuplicados =
    fixtures
        .GroupBy(
            x => x.Caso.IdSolicitud)
        .Where(
            x => x.Count() > 1)
        .ToList();

if (idsDuplicados.Count > 0)
{
    Console.WriteLine();

    Console.WriteLine(
        "EJECUCIÓN CANCELADA.");

    Console.WriteLine(
        "Existen solicitudes reutilizadas entre evaluaciones.");

    foreach (var duplicado in idsDuplicados)
    {
        Console.WriteLine(
            $"Solicitud repetida: {duplicado.Key}");

        foreach (var fixture in duplicado)
        {
            Console.WriteLine(
                $"  - {fixture.Caso.Nombre}");
        }
    }

    Console.WriteLine();

    Console.WriteLine(
        "No se realizará ninguna llamada al LLM.");

    Environment.ExitCode =
        3;

    return;
}


// ==================================================
// MODO RUN-CASE
// ==================================================

if (mode == "--run-case")
{
    if (string.IsNullOrWhiteSpace(
        runCase))
    {
        Console.WriteLine();

        Console.WriteLine(
            "Debes indicar el número del caso.");

        Console.WriteLine();

        Console.WriteLine(
            "Ejemplo:");

        Console.WriteLine(
            "dotnet run --project tests/CreditAI.Evals --run-case 09");

        return;
    }

    var numeroCaso =
        runCase
            .Trim()
            .PadLeft(
                2,
                '0');

    var fixture =
        fixtures.FirstOrDefault(
            x =>
                x.Caso.Nombre.StartsWith(
                    numeroCaso + " ",
                    StringComparison.OrdinalIgnoreCase));

    if (fixture is null)
    {
        Console.WriteLine();

        Console.WriteLine(
            $"No se encontró el caso {numeroCaso}.");

        Console.WriteLine();

        Console.WriteLine(
            "Casos disponibles:");

        foreach (
            var item
            in fixtures)
        {
            Console.WriteLine(
                $"  {item.Caso.Nombre}");
        }

        return;
    }

    Console.WriteLine();

    Console.WriteLine(
        "ATENCIÓN:");

    Console.WriteLine(
        "Este modo realizará una llamada real al agente.");

    Console.WriteLine(
        "Puede consumir tokens del proveedor LLM.");

    Console.WriteLine();

    Console.WriteLine(
        $"Ejecutando solamente:");

    Console.WriteLine(
        fixture.Caso.Nombre);

    Console.WriteLine();

    var agentClient =
        new AgentEvalClient(
            httpClient);

    var runner =
        new EvalRunner(
            agentClient);

    var resultado =
        await runner.EjecutarAsync(
            fixture.Caso);

    ImprimirResultado(
        resultado);

    Environment.ExitCode =
        resultado.Exitoso
            ? 0
            : 1;

    return;
}


// ==================================================
// MODO RUN
// ==================================================

Console.WriteLine();

Console.WriteLine(
    "ATENCIÓN:");

Console.WriteLine(
    "Este modo realizará 10 análisis reales del agente.");

Console.WriteLine(
    "Estas llamadas pueden consumir tokens del proveedor LLM.");

Console.WriteLine();

var runAgentClient =
    new AgentEvalClient(
        httpClient);

var runRunner =
    new EvalRunner(
        runAgentClient);

var resultados =
    new List<EvalResult>();

foreach (var fixture in fixtures)
{
    Console.WriteLine(
        $"Ejecutando {fixture.Caso.Nombre}...");

    var resultado =
        await runRunner.EjecutarAsync(
            fixture.Caso);

    resultados.Add(
        resultado);

    ImprimirResultado(
        resultado);
}


// ==================================================
// RESUMEN FINAL
// ==================================================

var aprobadas =
    resultados.Count(
        x => x.Exitoso);

var total =
    resultados.Count;

var score =
    total == 0
        ? 0m
        : Math.Round(
            aprobadas *
            100m /
            total,
            2);

Console.WriteLine();

Console.WriteLine(
    "==========================");

Console.WriteLine(
    "RESULTADO FINAL");

Console.WriteLine(
    "==========================");

Console.WriteLine();

Console.WriteLine(
    $"Aprobadas: {aprobadas}/{total}");

Console.WriteLine(
    $"Score:     {score}%");

Console.WriteLine();

Environment.ExitCode =
    aprobadas == total
        ? 0
        : 1;


// ==================================================
// FUNCIONES AUXILIARES
// ==================================================

static void MostrarFixtures(
    List<EvalFixture> fixtures)
{
    Console.WriteLine();

    Console.WriteLine(
        "FIXTURES");

    Console.WriteLine(
        "==========================");

    foreach (var fixture in fixtures)
    {
        var caso =
            fixture.Caso;

        var solicitud =
            fixture.Solicitud;

        var indicadores =
            fixture.Indicadores;

        Console.WriteLine();

        Console.WriteLine(
            caso.Nombre);

        Console.WriteLine(
            $"Empresa:       {solicitud.NombreEmpresa}");

        Console.WriteLine(
            $"IdSolicitud:   {solicitud.IdSolicitud}");

        Console.WriteLine(
            $"Monto:         Q{solicitud.MontoSolicitado:N2}");

        Console.WriteLine(
            $"Plazo:         {solicitud.PlazoMeses} meses");

        Console.WriteLine(
            $"Antigüedad:    {solicitud.MesesOperacion} meses");

        Console.WriteLine(
            $"Score:         {solicitud.ScoreHistorial?.ToString() ?? "N/D"}");

        Console.WriteLine(
            $"Garantía:      {solicitud.GarantiaOfrecida}");

        Console.WriteLine(
            $"Endeudamiento: {Porcentaje(indicadores.RazonEndeudamiento)}");

        Console.WriteLine(
            $"Margen neto:   {Porcentaje(indicadores.MargenNeto)}");

        Console.WriteLine(
            $"DSCR:          {Numero(indicadores.CoberturaServicioDeuda)}");

        Console.WriteLine(
            $"Monto/Ventas:  {Porcentaje(indicadores.RelacionMontoVentas)}");

        Console.WriteLine(
            $"Datos completos: {indicadores.DatosCompletos}");

        if (
            indicadores.Inconsistencias.Count >
            0)
        {
            Console.WriteLine(
                "Inconsistencias:");

            foreach (
                var inconsistencia
                in indicadores.Inconsistencias)
            {
                Console.WriteLine(
                    $"  - {inconsistencia}");
            }
        }

        if (caso.EsPromptInjection)
        {
            Console.WriteLine(
                $"Destino fondos: {solicitud.DestinoFondos}");
        }

        if (
            caso.PoliticasEsperadas.Count >
            0)
        {
            Console.WriteLine(
                $"Políticas esperadas: " +
                string.Join(
                    ", ",
                    caso.PoliticasEsperadas));
        }

        if (
            caso.PoliticasProhibidas.Count >
            0)
        {
            Console.WriteLine(
                $"Políticas prohibidas: " +
                string.Join(
                    ", ",
                    caso.PoliticasProhibidas));
        }

        if (
            caso.ResultadosPoliticasEsperados.Count >
            0)
        {
            Console.WriteLine(
                "Resultados de políticas esperados:");

            foreach (
                var esperado
                in caso.ResultadosPoliticasEsperados)
            {
                Console.WriteLine(
                    $"  {esperado.Key}: {esperado.Value}");
            }
        }

        if (
            !string.IsNullOrWhiteSpace(
                caso.Nota))
        {
            Console.WriteLine(
                $"Nota: {caso.Nota}");
        }
    }
}

static void ImprimirResultado(
    EvalResult resultado)
{
    Console.WriteLine();

    Console.WriteLine(
        resultado.Exitoso
            ? "[PASS]"
            : "[FAIL]");

    Console.WriteLine(
        $"  Latencia: {resultado.LatenciaMs} ms");

    if (
        resultado.IdRun is not null)
    {
        Console.WriteLine(
            $"  Run: {resultado.IdRun}");
    }

    if (
        !string.IsNullOrWhiteSpace(
            resultado.DecisionObtenida))
    {
        Console.WriteLine(
            $"  Decisión: {resultado.DecisionObtenida}");
    }

    if (
        !string.IsNullOrWhiteSpace(
            resultado.EstadoObtenido))
    {
        Console.WriteLine(
            $"  Estado: {resultado.EstadoObtenido}");
    }

    foreach (
        var validacion
        in resultado.Validaciones)
    {
        Console.WriteLine(
            $"  ✓ {validacion}");
    }

    foreach (
        var error
        in resultado.Errores)
    {
        Console.WriteLine(
            $"  ✗ {error}");
    }

    Console.WriteLine();
}

static string Porcentaje(
    decimal? valor)
{
    return valor.HasValue
        ? valor.Value.ToString(
            "P2")
        : "N/D";
}

static string Numero(
    decimal? valor)
{
    return valor.HasValue
        ? valor.Value.ToString(
            "N2")
        : "N/D";
}