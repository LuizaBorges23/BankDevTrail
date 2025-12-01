BankDevTrail - Core Banking API

Versão: 1.0.0
Framework: .NET 9
Arquitetura: N-Tier (Camadas)
Segurança: JWT + ASP.NET Core Identity

1. Visão Geral do Projeto

O BankDevTrail é uma API RESTful de alta performance que simula as operações centrais de um Banco Digital. O sistema foi projetado para garantir a integridade transacional (ACID), segurança de dados sensíveis e escalabilidade através de padrões de projeto modernos.

Principais Funcionalidades

Gestão de Identidade: Cadastro e Login seguro com Criptografia e JWT.

Gestão de Contas: Abertura de Contas Correntes e Poupança (Polimorfismo).

Transações: Depósitos, Saques e Transferências entre contas.

Ledger Imutável: Histórico de transações auditável.

Inovação: Aplicação de taxas dinâmicas via Strategy Pattern.

2. Arquitetura e Padrões de Projeto

O projeto segue a Arquitetura em Camadas (Layered Architecture) para garantir a Separação de Responsabilidades (SoC).

2.1. Camadas do Sistema

Presentation Layer (Controllers): * Responsável por receber requisições HTTP e validar DTOs.

Não contém regras de negócio.

Ex: AccountsController, ClientsController.

Service Layer (Business Logic):

Onde as regras de negócio residem (ex: "Tem saldo?", "Calcula Taxa").

Orquestra as operações atômicas.

Ex: BankService, TokenService.

Domain Layer (Core):

Contém as Entidades (Account, Client) e Interfaces (IBankService).

Independente de tecnologias externas.

Infrastructure Layer (Data):

Implementação do acesso a dados com Entity Framework Core.

Ex: AccountRepositoryEF, AppDbContext.

2.2. Design Patterns Aplicados

Dependency Injection (DI): Utilizamos o container nativo do .NET para injetar repositórios e serviços, garantindo baixo acoplamento e testabilidade.

Repository Pattern: Abstração da camada de dados. O BankService não sabe que existe um SQL Server, ele apenas conversa com a interface IAccountRepository.

Strategy Pattern (Destaque ): * Utilizado para o cálculo de taxas de transferência.

Interface: IFeeCalculator.

Implementação: StandardFeeCalculator (0.5%).

Benefício: Permite mudar a regra de cobrança sem alterar o código da transferência.

3. Segurança e Identidade 

A segurança foi construída sobre três pilares:

ASP.NET Core Identity: Gerencia a tabela de usuários (AspNetUsers), roles e hash de senhas.

JWT (JSON Web Token): Autenticação Stateless. O usuário faz login e recebe um Token assinado digitalmente contendo suas Claims (ID, Nome, Role).

Authorization Policies:

[Authorize]: Protege rotas sensíveis.

[Authorize(Roles = "Client")]: Garante que apenas clientes acessem dados bancários.

4. Modelo de Dados (Database) 🗄️

O banco de dados é SQL Server, gerenciado via Entity Framework Core (Code-First).

Entidades Principais

Clients: Dados cadastrais do correntista.

Accounts: Tabela única utilizando a estratégia TPH (Table Per Hierarchy).

Coluna Discriminator: Define se é "ContaCorrente" ou "ContaPoupanca".

Transactions: Registro histórico.

Relacionamento de Auto-Referência lógica (Origem -> Destino).

Tipos mapeados via Enum (1=Depósito, 2=Saque, 3=Transferência, 4=Taxa).

5. Estrutura do Projeto (Pacotes)

BankDevTrail/
├── Controllers/       # Endpoints da API (A entrada)
├── DTOs/              # Objetos de Transferência de Dados (Contratos JSON)
├── Data/              # Contexto do Banco (AppDbContext)
├── Models/            # Classes do Domínio (Client, Account, Transaction)
├── Repositories/      # Acesso ao Banco (EF Core implementations)
│   └── Interfaces/    # Contratos dos Repositórios
├── Services/          # Lógica de Negócio
│   ├── Interfaces/    # Contratos dos Serviços
│   └── Strategies/    # Regras de Taxas (Strategy Pattern)
└── Program.cs         # Configuração de DI, Pipeline e Middleware


6. Engenharia de Qualidade (Testes) 🧪

O projeto inclui uma suíte de testes robusta (BankDevTrail.Tests):

Testes de Unidade (xUnit + Moq):

Focam na lógica do BankService.

Utilizam Mocks para simular o banco de dados.

Validam se a taxa de 0.5% é debitada corretamente e se o saldo é validado.

Testes de Integração (InMemory DB):

Validam se os Repositórios conseguem salvar e recuperar dados corretamente usando o Entity Framework.
