# Sistema Bancário API

API RESTful de um sistema bancário desenvolvida em C# e ASP.NET Core, com gerenciamento de clientes, contas bancárias e investimentos.

## Sobre o projeto

Este projeto consiste em uma API para gerenciamento de um sistema bancário, permitindo cadastrar clientes, criar contas, realizar operações bancárias e administrar investimentos.

O projeto foi desenvolvido com foco na aplicação prática de conceitos de Programação Orientada a Objetos, desenvolvimento de APIs REST, Injeção de Dependência, Services, Middleware e tratamento centralizado de exceções.

Os dados são armazenados em memória durante a execução da aplicação e não são persistidos em um banco de dados.

## Funcionalidades

### Clientes

- Cadastro de clientes
- Busca de clientes
- Listagem de clientes
- Alteração de nome
- Validação de dados
- Verificação de CPF duplicado

### Contas

- Criação de conta corrente
- Criação de conta poupança
- Consulta de saldo
- Depósito
- Saque
- Listagem de contas
- Validação de dados
- Validação de saldo
- Tratamento de saldo insuficiente

### Investimentos

- Criação de CDB
- Criação de Tesouro Direto
- Aplicação de rendimento
- Consulta de investimentos
- Resgate de investimentos
- Remoção de investimentos
- Validação de dados

## Tecnologias utilizadas

- C#
- .NET
- ASP.NET Core Web API
- HTTP / REST
- JSON
- Postman
- Git / GitHub

## Conceitos aplicados

### Programação

- Programação Orientada a Objetos
- Encapsulamento
- Herança
- Abstração
- Polimorfismo
- Interfaces
- Collections (List)
- Métodos e propriedades

### ASP.NET Core

- Web API
- Controllers
- Endpoints
- HTTP Status Codes
- JSON
- Model Binding
- Injeção de Dependência (DI)
- Dependency Injection Container
- Singleton
- Services
- Middleware
- Pipeline HTTP
- Tratamento centralizado de exceções
- Tratamento de erros
- try/catch
- Exceções personalizadas
- ArgumentException
- SaldoInsuficienteException
- Exceções de recursos não encontrados
- ExceptionMiddleware
- Conversão de exceções em respostas HTTP

## Arquitetura

O projeto foi estruturado utilizando separação de responsabilidades entre Controllers, Services e as classes responsáveis pelo domínio do sistema.

```text
SistemaBancarioAPI
│
├── Controllers
│   ├── ClienteController.cs
│   ├── ContaController.cs
│   └── InvestimentoController.cs
│
├── Services
│   ├── ClienteService.cs
│   ├── ContaService.cs
│   └── InvestimentoService.cs
│
├── Middleware
│   └── ExceptionMiddleware.cs
│
├── Models
│   ├── Abstracts
│   ├── Exceptions
│   ├── Interfaces
│   ├── Banco.cs
│   ├── Cliente.cs
│   ├── ContaCorrente.cs
│   ├── ContaPoupanca.cs
│   ├── Cdb.cs
│   └── TesouroDireto.cs
│
└── Program.cs
```

### Fluxo da aplicação

```text
HTTP Request
     ↓
ExceptionMiddleware
     ↓
Controller
     ↓
Service
     ↓
Models / Banco
     ↓
Service
     ↓
Controller
     ↓
HTTP Response
```

Os Controllers ficam responsáveis pela comunicação HTTP, enquanto os Services concentram a lógica das operações da aplicação.

A Injeção de Dependência é utilizada para fornecer as dependências necessárias aos Controllers e Services.

O Banco é registrado como Singleton, mantendo a mesma instância em memória durante a execução da aplicação.

## Endpoints

| Método | Endpoint | Descrição |
|---|---|---|
| POST | `/Cliente` | Cadastra cliente |
| GET | `/Cliente/BuscarCliente` | Busca cliente |
| GET | `/Cliente/ListarTodosClientes` | Lista clientes |
| PATCH | `/Cliente` | Altera nome |
| POST | `/Conta/CriarContaCorrente` | Cria conta corrente |
| POST | `/Conta/CriarContaPoupanca` | Cria conta poupança |
| PATCH | `/Conta/Depositar` | Realiza depósito |
| PATCH | `/Conta/Sacar` | Realiza saque |
| GET | `/Conta/ConsultarSaldo` | Consulta saldo |
| GET | `/Conta/ListarContas` | Lista contas |
| POST | `/Investimento/CriarCdb` | Cria CDB |
| POST | `/Investimento/CriarTesouroDireto` | Cria Tesouro Direto |
| POST | `/Investimento/AplicarRendimento` | Aplica rendimento |
| POST | `/Investimento/ResgatarInvestimento` | Realiza resgate |
| GET | `/Investimento/ListarInvestimento` | Lista investimentos |
| DELETE | `/Investimento/RemoverInvestimento` | Remove investimento |

Os endpoints acima são baseados nos Controllers presentes no projeto enviado; por exemplo, o ContaController possui operações de criação, depósito, saque, consulta de saldo e listagem de contas.

## Como executar

### Pré-requisitos

- .NET SDK instalado
- Visual Studio ou outra IDE compatível com .NET

### Executando o projeto

Clone o repositório:

```bash
git clone URL_DO_REPOSITORIO
```

Entre na pasta:

```bash
cd sistema-bancario-api
```

Execute:

```bash
dotnet run
```

A API estará disponível no endereço indicado pelo ASP.NET Core ao iniciar a aplicação.

## Testes

As requisições da API podem ser realizadas utilizando o Postman.

A coleção de testes contém requisições para clientes, contas e investimentos.

## Armazenamento

O projeto utiliza armazenamento em memória.

O Banco mantém os dados durante a execução da aplicação, porém nenhuma informação é persistida em um banco de dados.

Consequentemente, os dados são perdidos quando a aplicação é encerrada.
