namespace CreditAI.Agent.Observability;

public class AgentExecutionContext
{
    private int _secuencia;

    public Guid? IdRun { get; private set; }

    public Guid? SessionId { get; private set; }

    public void Iniciar(
        Guid idRun,
        Guid sessionId)
    {
        IdRun = idRun;
        SessionId = sessionId;
        _secuencia = 0;
    }

    public int SiguienteSecuencia()
    {
        return Interlocked.Increment(
            ref _secuencia);
    }

    public void Limpiar()
    {
        IdRun = null;
        SessionId = null;
        _secuencia = 0;
    }
}