using BankDevTrail.Domain.Enums;
using BankDevTrail.Enums;
using BankDevTrail.Models;
using BankDevTrail.Repositories.Interfaces;
using BankDevTrail.Services.Interfaces;
using BankDevTrail.Services.Strategies;
using BCrypt.Net;
using Microsoft.Extensions.Logging; 
using System;
using System.Collections.Generic;

namespace BankDevTrail.Services
{
    public class BankService : IBankService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IClientRepository _clientRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IFeeCalculator _feeCalculator;
        private readonly TokenService _tokenService;

       
        private readonly ILogger<BankService> _logger;

        public BankService(
            IAccountRepository accountRepo,
            IClientRepository clientRepo,
            ITransactionRepository transactionRepo,
            IFeeCalculator feeCalculator,
            TokenService tokenService,
            ILogger<BankService> logger) 
        {
            _accountRepository = accountRepo;
            _clientRepository = clientRepo;
            _transactionRepository = transactionRepo;
            _feeCalculator = feeCalculator;
            _tokenService = tokenService;
            _logger = logger; 
        }

        public string Login(string cpf, string senha)
        {
            _logger.LogInformation("Tentativa de login para o CPF: {Cpf}", cpf);

            var client = _clientRepository.GetByCpf(cpf);

            if (client == null || !BCrypt.Net.BCrypt.Verify(senha, client.Password))
            {
                _logger.LogWarning("Login falhou para CPF: {Cpf}. Credenciais inválidas.", cpf);
                throw new UnauthorizedAccessException("CPF ou Senha inválidos.");
            }

            _logger.LogInformation("Login bem-sucedido para o cliente: {Nome} ({Id})", client.Nome, client.Id);
            return _tokenService.GenerateToken(client);
        }

        public void Transfer(string origemNumero, string destinoNumero, decimal valor, bool aplicarTaxa = true)
        {
            _logger.LogInformation("Iniciando transferência de {Valor:C} da conta {Origem} para {Destino}", valor, origemNumero, destinoNumero);

            var origin = _accountRepository.GetByNumero(origemNumero);
            var target = _accountRepository.GetByNumero(destinoNumero);

            if (origin == null || target == null)
            {
                _logger.LogError("Transferência falhou. Conta origem ou destino não encontrada.");
                throw new KeyNotFoundException("Conta de origem ou destino não encontrada.");
            }

            decimal tax = aplicarTaxa ? _feeCalculator.CalculateFee(valor) : 0;
            decimal totalDebit = valor + tax;

            _logger.LogInformation("Taxa calculada: {Taxa:C}. Débito total será: {Total:C}", tax, totalDebit);

            if (origin.Balance < totalDebit)
            {
                _logger.LogWarning("Saldo insuficiente na conta {Conta}. Necessário: {Total}, Disponível: {Saldo}", origin.Numero, totalDebit, origin.Balance);
                
            }

            origin.Debit(totalDebit);
            target.Credit(valor);

            var transferTx = new Transaction(TransactionType.Transfer, valor, origin.Id.ToString(), target.Id.ToString());
            _transactionRepository.Add(transferTx);

            if (tax > 0)
            {
                var feeTx = new Transaction(TransactionType.Fee, tax, origin.Id.ToString(), null);
                _transactionRepository.Add(feeTx);
                _logger.LogInformation("Taxa de serviço debitada e registrada.");
            }

            _accountRepository.Update(origin);
            _accountRepository.Update(target);

            _logger.LogInformation("Transferência concluída com sucesso!");
        }

      

        public Client CreateClient(string nome, string cpf, DateTime dataNascimento, string senha)
        {
            var existing = _clientRepository.GetByCpf(cpf);
            if (existing != null) throw new InvalidOperationException("CPF já existe");

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(senha);
            var client = new Client(nome, cpf, dataNascimento, passwordHash);
            _clientRepository.Add(client);

            _logger.LogInformation("Novo cliente cadastrado: {Nome}", nome);
            return client;
        }

        public Account OpenAccount(string numero, Guid clienteId, AccountType tipo)
        {
            var client = _clientRepository.GetById(clienteId);
            if (client == null) throw new KeyNotFoundException("Cliente não encontrado.");

            Account account = (tipo == AccountType.ContaCorrente)
                ? new ContaCorrente(numero, clienteId)
                : new ContaPoupanca(numero, clienteId);

            _accountRepository.Add(account);
            _logger.LogInformation("Nova conta aberta: {Numero} para o cliente {Id}", numero, clienteId);
            return account;
        }

        public void Deposit(string numero, decimal valor)
        {
            var account = _accountRepository.GetByNumero(numero);
            if (account == null) throw new KeyNotFoundException("Conta não encontrada.");
            account.Credit(valor);
            var tx = new Transaction(TransactionType.Deposit, valor, null, account.Id.ToString());
            _transactionRepository.Add(tx);
            _accountRepository.Update(account);
            _logger.LogInformation("Depósito de {Valor} realizado na conta {Conta}", valor, numero);
        }

        public void Withdraw(string numero, decimal valor)
        {
            var account = _accountRepository.GetByNumero(numero);
            if (account == null) throw new KeyNotFoundException("Conta não encontrada.");
            account.Debit(valor);
            var tx = new Transaction(TransactionType.Withdraw, valor, account.Id.ToString(), null);
            _transactionRepository.Add(tx);
            _accountRepository.Update(account);
            _logger.LogInformation("Saque de {Valor} realizado na conta {Conta}", valor, numero);
        }

        public Account? GetAccount(string numero) => _accountRepository.GetByNumero(numero);
        public IEnumerable<Account> GetAccountsByClient(Guid clienteId) => _accountRepository.GetByClienteId(clienteId);
        public IEnumerable<Transaction> GetAccountStatement(string numero) => _transactionRepository.GetByAccountNumero(numero);

        public Client CreateClient(string nome, string cpf, DateTime dataNascimento)
        {
            throw new InvalidOperationException("Use o método com senha.");
        }

        public Client? GetClientById(Guid id) 
        {
            return _clientRepository.GetById(id);
        }
    }
}