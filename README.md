# Guia Passo a Passo de Execução - OmniaDevEval

`LEIA COM ATENÇÃO`

##  Pré-requisitos

Antes de começar, certifique-se de ter instalado:

1.	.NET 8 SDK
2.	PostgreSQL
3.	Visual Studio 2022 ou Visual Studio Code
4.	Git (para controle de versão)
5.	Docker (opcional, para executar em modo conteinerização)

##  1. Configuração do Banco de Dados PostgreSQL

- Verifique se o PostgreSQL está instalado e rodando

`psql --version`

**Nota:** Não é necessário criar o banco de dados ele sera criado quando executar o Migrations.

- Configurar o arquivo appsettings.json com a com a ConnectionString.

`"ConnectionStrings": { "DefaultConnection": "Host=localhost;Port=5432;Database=DeveloperEvaluation;Username=postgres;Password=root;SSL Mode=Disable" }`

##  2. Configuração do Projeto

- Executar o Migrations

A partir do projeto ORM no Console do Package Mananger executar os comandos:

`Add-Migration InitialCreate`

`Update-Database`

- Verificar se as Tabelas Foram Criadas No PostgreSQL:

-- Conectar ao banco

\c DeveloperEvaluation

-- Listar tabelas
\dt

-- Você deve ver:

-- - Users

-- - Products

-- - Sales

-- - SaleItems

-- - __EFMigrationsHistory

- Executar via Visual Studio:

1.	Defina Ambev.DeveloperEvaluation.WebApi como projeto de inicialização
2.	Pressione F5 ou clique em ▶ Start
3.	Acessar a API / A aplicação será iniciada em:

*	HTTP: http://localhost:5000
*	HTTPS: https://localhost:5001
*   Swagger UI: https://localhost:5001/swagger

5. Verificar Health Checks:

*	HTTP: http://localhost:5000
*	HTTPS: https://localhost:5001
*   Swagger UI: https://localhost:5001/swagger

6. Executar Testes no Visual Studio:

*	Abra Test Explorer (Ctrl + E, T)
*	Clique em ▶ Run All ou selecione testes específicos

ou `# Na raiz do projeto: dotnet test`

##  3. Estrutura do Projeto

<pre> ```text Ambev.DeveloperEvaluation/ 
├── src/ 
│ 
├── Ambev.DeveloperEvaluation.Application/ # Camada de Aplicação (MediatR) 
│ 
├── Ambev.DeveloperEvaluation.Common/ # Utilitários Comuns 
│ 
├── Ambev.DeveloperEvaluation.Domain/ # Entidades e Regras de Negócio 
│ 
├── Ambev.DeveloperEvaluation.IoC/ # Injeção de Dependência 
│ 
├── Ambev.DeveloperEvaluation.ORM/ # Entity Framework & Migrations 
│ 
└── Ambev.DeveloperEvaluation.WebApi/ # API REST 
└── tests/ 
├── Ambev.DeveloperEvaluation.Unit/ # Testes Unitários (xUnit) 
├── Ambev.DeveloperEvaluation.Integration/ # Testes de Integração 
└── Ambev.DeveloperEvaluation.Functional/ # Testes Funcionais ``` </pre>