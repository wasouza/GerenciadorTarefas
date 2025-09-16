# Gerenciador de Tarefas

Este projeto é uma API RESTful desenvolvida em C# (.NET 8) para gerenciamento de tarefas. Permite criar, listar, atualizar, buscar e remover tarefas, com controle de prioridade e data limite.

## Funcionalidades

- **Criar Tarefa:** Adiciona uma nova tarefa com nome, descrição, prioridade e data limite.
- **Listar Tarefas:** Retorna todas as tarefas cadastradas.
- **Buscar Tarefa por ID:** Retorna os detalhes de uma tarefa específica.
- **Atualizar Tarefa:** Altera os dados de uma tarefa existente.
- **Remover Tarefa:** Exclui uma tarefa pelo ID.

## Estrutura da Tarefa
{ 
    "nome": "string", 
    "descricao": "string", 
    "prioridade": "Baixa | Media | Alta", 
    "dataLimite": "yyyy-MM-ddTHH:mm:ss",
    "Status": "Pendente | EmAndamento | Concluida | Cancelada"
}

## Endpoints

- `POST /api/tarefa`  
  Cria uma nova tarefa.

- `GET /api/tarefa`  
  Lista todas as tarefas.

- `GET /api/tarefa/{id}`  
  Busca uma tarefa pelo ID.

- `PUT /api/tarefa/{id}`  
  Atualiza uma tarefa existente.

- `DELETE /api/tarefa/{id}`  
  Remove uma tarefa pelo ID.

## Como Executar

1. **Pré-requisitos:**  
   - [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

2. **Restaurar dependências:**  
dotnet restore

3. **Executar a API:**  
dotnet run --project GerenciadorTarefas.API

4. **Acessar a API:**  
Por padrão, a API estará disponível em `https://localhost:5001` ou `http://localhost:5000`.