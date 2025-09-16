using GerenciadorTarefas.Communication.Responses;

namespace GerenciadorTarefas.Application.Tarefas.GetById;

public class GetTarefaByIdUseCase
{
    public ResponseTarefaJson Execute(int id)
    {
        return new ResponseTarefaJson
        {
            Id = id,
            Nome = "Tarefa Exemplo",
            Descricao = "Descrição da Tarefa Exemplo",
            Prioridade = Communication.Enums.TarefaPrioridade.Alta,
            DataLimite = DateTime.Now.AddDays(7),
            Status = Communication.Enums.TarefaStatus.Pendente
        };
    }
}
