using GerenciadorTarefas.Communication.Enums;
using GerenciadorTarefas.Communication.Requests;
using GerenciadorTarefas.Communication.Responses;

namespace GerenciadorTarefas.Application.Tarefas.Register;

public class RegisterTarefaUseCase
{
    public ResponseRegisteredTarefaJson Execute(RequestTarefaJson request)
    {
        // Lógica para registrar a tarefa (exemplo simplificado)
        return new ResponseRegisteredTarefaJson
        {
            Id = new Random().Next(1, 1000), // Simula a geração de um ID
            Nome = request.Nome,
            Descricao = request.Descricao,
            Prioridade = request.Prioridade,
            DataLimite = request.DataLimite,
            Status = TarefaStatus.Pendente // Status inicial
        };
    }
}
