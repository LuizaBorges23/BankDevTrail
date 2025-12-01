# BankDevTrail 

## Visão Geral do Projeto

O **BankDevTrail** é uma API RESTful de alta performance desenvolvida em **.NET 9** que simula as operações centrais de um Banco Digital. O projeto foi concebido com foco em **integridade transacional (ACID)**, segurança robusta e escalabilidade, utilizando padrões de projeto modernos para garantir um sistema manutenível e pronto para a evolução do mercado financeiro.

## 1. Arquitetura e Padrões de Projeto

O BankDevTrail adota a **Arquitetura em Camadas (N-Tier)** estrita, um modelo que garante a **Separação de Responsabilidades (SoC)** e o **Baixo Acoplamento** entre os componentes.

### 1.1. Estrutura em Camadas

| Camada | Responsabilidade Principal | Componentes Chave |
| :--- | :--- | :--- |
| **Presentation (Controllers)** | Receber requisições HTTP e validar DTOs. | `AccountsController`, `ClientsController`. |
| **Service (Business Logic)** | Implementar as regras de negócio e orquestrar operações atômicas. | `BankService`, `TokenService`. |
| **Domain (Core)** | Definir Entidades, Interfaces e Regras de Negócio. | `Account`, `Client`, `IBankService`, `IAccountRepository`. |
| **Infrastructure (Data)** | Implementar o acesso a dados (Persistência). | `AccountRepositoryEF`, `AppDbContext`. |

### 1.2. Design Patterns Aplicados

*   **Dependency Injection (DI):** Utiliza o container nativo do .NET para injetar dependências (Serviços e Repositórios) via construtor, promovendo o **Inversion of Control (IoC)** e facilitando a testabilidade.
*   **Repository Pattern:** Abstrai a camada de persistência. O `BankService` interage apenas com a interface `IAccountRepository`, desconhecendo a implementação subjacente (SQL Server via EF Core).
*   **Strategy Pattern:** Implementado para o cálculo de taxas de transferência. A interface `IFeeCalculator` permite que diferentes estratégias de cobrança (`StandardFeeCalculator` com 0.5%) sejam injetadas e trocadas em tempo de execução, sem a necessidade de modificar o código central de transferência.

## 2. Segurança e Identidade

A segurança é um pilar fundamental, construída sobre o ecossistema ASP.NET Core:

*   **ASP.NET Core Identity:** Gerencia a base de usuários (`AspNetUsers`), roles e o processo de *hashing* de senhas.
*   **JWT (JSON Web Token):** Utilizado para autenticação *stateless*. Após o login, o usuário recebe um token assinado que contém suas *Claims* (ID, Nome, Role), que é validado em cada requisição subsequente.
*   **Authorization Policies:** Rotas sensíveis são protegidas por atributos como `[Authorize]` e `[Authorize(Roles = "Client")]`, garantindo que apenas usuários autenticados e com a permissão correta acessem os recursos bancários.

## 3. Modelo de Dados e Persistência

O projeto utiliza **SQL Server** como banco de dados, gerenciado pelo **Entity Framework Core (Code-First)**.

*   **Accounts:** A tabela de contas utiliza a estratégia **Table Per Hierarchy (TPH)**, onde `ContaCorrente` e `ContaPoupanca` são armazenadas na mesma tabela, diferenciadas por uma coluna `Discriminator`. Isso simplifica consultas e o polimorfismo em C#.
*   **Transactions:** Possui um relacionamento de auto-referência lógica (Origem -> Destino) e utiliza `Enum` para mapear tipos de transação (Depósito, Saque, Transferência, Taxa).

*   ## 4. Engenharia de Qualidade (Testes) 🧪

O projeto possui uma suíte de testes robusta (`BankDevTrail.Tests`) para garantir a qualidade e a regressão:

*   **Testes de Unidade (xUnit + Moq):** Focam exclusivamente na lógica do `BankService`. Utilizam **Mocks** para simular o `IAccountRepository`, garantindo que o teste seja rápido e avalie apenas a regra de negócio (ex: validação de saldo e cálculo de taxa de 0.5%).
*   **Testes de Integração (InMemory DB):** Validam o ciclo de vida completo da persistência. Utilizam um banco de dados **InMemory** para verificar se os Repositórios e o Entity Framework estão salvando e recuperando dados corretamente, incluindo as restrições do modelo.
