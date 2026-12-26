# Gerenciador de Estoque (C# / .NET)

Aplicação de console para controle de estoque com cadastro, busca, atualização, remoção e relatório de itens com estoque baixo.

## O que foi praticado
- Programação Orientada a Objetos com separação entre modelo (`Produto`), regras de negócio (`EstoqueService`) e interface de console (`Program`)
- Consultas e agregações com LINQ (`Where`, `OrderBy`, `FirstOrDefault`, `Max`, `Sum`)
- Persistência automática em JSON usando `System.Text.Json`
- Validação de entradas no terminal (`TryParse`) e tratamento de exceções de arquivo

## Como rodar
Com o .NET SDK instalado, execute na pasta do projeto:

`dotnet run`