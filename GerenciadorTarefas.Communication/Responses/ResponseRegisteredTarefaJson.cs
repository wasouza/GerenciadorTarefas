using GerenciadorTarefas.Communication.Enums;

namespace GerenciadorTarefas.Communication.Responses;

public class ResponseRegisteredTarefaJson
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public TarefaPrioridade Prioridade { get; set; }
    public DateTime DataLimite { get; set; }
    public TarefaStatus Status { get; set; }
}
