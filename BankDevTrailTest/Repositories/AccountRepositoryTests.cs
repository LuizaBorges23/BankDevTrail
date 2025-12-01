using BankDevTrail.Data;
using BankDevTrail.Models;
using BankDevTrail.Repositories.EF;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankDevTrailTest.Repositories
{
    public class AccountRepositoryTests
    {
        private AppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Nome único evita conflito entre testes
                .Options;

            return new AppDbContext(options);
        }
        [Fact(DisplayName = "Deve salvar uma nova conta no banco")]
        public void Add_DevePersistirConta()
        {
            //Arrange
            var context = GetInMemoryDbContext();
            var repository = new AccountRepositoryEF(context);
            var conta = new ContaCorrente("12345", Guid.NewGuid());

            // Act
            repository.Add(conta);

            // Assert 
            var contaSalva = context.Accounts.FirstOrDefault(a => a.Numero == "12345");
            Assert.NotNull(contaSalva);
            Assert.Equal("12345", contaSalva.Numero);
        }

        [Fact]
        public async Task GetByNumeroAsync()
        {
            //Arrenge
            var context = GetInMemoryDbContext();
            var repository = new AccountRepositoryEF(context);

            //Act
            Assert.NotNull(repository);
            
        }

        [Fact(DisplayName = "Deve buscar conta pelo número corretamente")]
        public void GetByNumero_DeveRetornarContaCorreta()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var repository = new AccountRepositoryEF(context);

            
            var cliente = new Client("João ", "12345678900", DateTime.Now, "97979797");
            context.Clients.Add(cliente);

            
            var conta = new ContaPoupanca("9999", cliente.Id);
            context.Accounts.Add(conta);

            context.SaveChanges(); 

            // Act
            var resultado = repository.GetByNumero("9999");

            //  Assert
            Assert.NotNull(resultado); 
            Assert.Equal(conta.Id, resultado.Id);
        }

        [Fact(DisplayName = "Não deve permitir contas com número duplicado")]
        public void Add_NumeroDuplicado_DeveFalhar()
        {
            //Arrange
            var context = GetInMemoryDbContext();
            var repository = new AccountRepositoryEF(context);

            var conta1 = new ContaCorrente("1000", Guid.NewGuid());
            var conta2 = new ContaPoupanca("1000", Guid.NewGuid()); 

            //  Act
            repository.Add(conta1);

            //  Assert
            Assert.Throws<InvalidOperationException>(() => repository.Add(conta2));
        }

    }

}
