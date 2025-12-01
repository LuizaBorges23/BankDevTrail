using BankDevTrail.Domain.Enums;
using BankDevTrail.Models;
using BankDevTrail.Repositories.Interfaces;
using BankDevTrail.Services;
using BankDevTrail.Services.Strategies;
using Moq;
using Xunit;
using System;

namespace BankDevTrail.Tests.Service
{
    public class BankServiceTests
    {
        private readonly Mock<IAccountRepository> _accountRepoMock;
        private readonly Mock<IClientRepository> _clientRepoMock;
        private readonly Mock<ITransactionRepository> _transactionRepoMock;
        private readonly Mock<IFeeCalculator> _feeCalculatorMock; 

        private readonly BankService _bankService;

        public BankServiceTests()
        {
            _accountRepoMock = new Mock<IAccountRepository>();
            _clientRepoMock = new Mock<IClientRepository>();
            _transactionRepoMock = new Mock<ITransactionRepository>();
            _feeCalculatorMock = new Mock<IFeeCalculator>(); 

            
            _bankService = new BankService(
                _accountRepoMock.Object,
                _clientRepoMock.Object,
                _transactionRepoMock.Object,
                _feeCalculatorMock.Object
            );
        }

        [Fact(DisplayName = "Transferência deve aplicar taxa de 0.5% corretamente")]
        public void Transfer_DeveDebitarValorMaisTaxa_QuandoSaldoSuficiente()
        {
            // Arrange
            var clienteId = Guid.NewGuid();
            var remetente = new ContaCorrente("1001", clienteId);
            remetente.Credit(1000); 

            var destinatario = new ContaPoupanca("2002", clienteId);

            _accountRepoMock.Setup(x => x.GetByNumero("1001")).Returns(remetente);
            _accountRepoMock.Setup(x => x.GetByNumero("2002")).Returns(destinatario);

           
            _feeCalculatorMock.Setup(x => x.CalculateFee(100m)).Returns(0.50m);

            decimal valorTransferencia = 100m;

            // Act
            _bankService.Transfer("1001", "2002", valorTransferencia);

            // Assert
            Assert.Equal(899.50m, remetente.Balance);
            Assert.Equal(100m, destinatario.Balance);

            _accountRepoMock.Verify(x => x.Update(It.IsAny<Account>()), Times.Exactly(2));
            _transactionRepoMock.Verify(x => x.Add(It.IsAny<Transaction>()), Times.AtLeast(2));
        }

        [Fact(DisplayName = "Deve lançar erro quando saldo é insuficiente para Valor + Taxa")]
        public void Transfer_DeveFalhar_QuandoSaldoInsuficiente()
        {
            // Arrange
            var remetente = new ContaCorrente("1001", Guid.NewGuid());
            remetente.Credit(100); 

            var destinatario = new ContaPoupanca("2002", Guid.NewGuid());

            _accountRepoMock.Setup(x => x.GetByNumero("1001")).Returns(remetente);
            _accountRepoMock.Setup(x => x.GetByNumero("2002")).Returns(destinatario);

            
            _feeCalculatorMock.Setup(x => x.CalculateFee(100m)).Returns(0.50m);

            // Act & Assert
            
            var excecao = Assert.Throws<InvalidOperationException>(() =>
                _bankService.Transfer("1001", "2002", 100m)
            );

            Assert.Contains("Saldo insuficiente", excecao.Message);
        }
    }
}