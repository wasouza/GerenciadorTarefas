using GerenciadorTarefas.Communication.Responses;

namespace GerenciadorTarefas.Application.Tarefas.GetAll;

public class GetAllTarefasUseCase
{
    public ResponseAllTarefaJson Execute()
    {
        return new ResponseAllTarefaJson
        {
            Tarefas = new List<ResponseShortTarefaJson>
            {
                new ResponseShortTarefaJson
                {
                    Id = 1,
                    Nome = "Tarefa 1",
                    Descricao = "Descrição da Tarefa 1",
                    Prioridade = Communication.Enums.TarefaPrioridade.Alta,
                    DataLimite = DateTime.Now.AddDays(5),
                    Status = Communication.Enums.TarefaStatus.Pendente
                },
                new ResponseShortTarefaJson
                {
                    Id = 2,
                    Nome = "Tarefa 2",
                    Descricao = "Descrição da Tarefa 2",
                    Prioridade = Communication.Enums.TarefaPrioridade.Media,
                    DataLimite = DateTime.Now.AddDays(10),
                    Status = Communication.Enums.TarefaStatus.EmAndamento
                }
            }
        };
    }
}
