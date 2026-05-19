using BankStatementAPI.Models;
using BankStatementAPI.Repositories;
using BankStatementAPI.Services;
using FluentAssertions;
using Moq;

namespace BankStatementAPI.Tests.Services
{
    public class StatementServiceTests
    {
        private readonly Mock<IStatementRepository>
            _repositoryMock;

        private readonly StatementService
            _statementService;

        public StatementServiceTests()
        {
            _repositoryMock =
                new Mock<IStatementRepository>();

            _statementService =
                new StatementService(
                    _repositoryMock.Object);
        }

        [Fact]
        public async Task
            GetStatementAsync_ShouldReturnTransactions()
        {
            // Arrange

            var accountId =
                Guid.NewGuid();

            var transactions =
                new List<Transaction>
                {
                    new Transaction
                    {
                        Id = 1,
                        AccountId = accountId,
                        Amount = 5000,
                        Type = "credit",
                        Description = "Salary",
                        TransactionDate =
                            DateTime.UtcNow
                    },

                    new Transaction
                    {
                        Id = 2,
                        AccountId = accountId,
                        Amount = 1000,
                        Type = "debit",
                        Description = "Shopping",
                        TransactionDate =
                            DateTime.UtcNow
                    }
                };

            _repositoryMock
                .Setup(x =>
                    x.GetTransactionsAsync(
                        accountId,
                        It.IsAny<DateTime>(),
                        It.IsAny<DateTime>(),
                        1,
                        10))
                .ReturnsAsync(transactions);

            // Act

            var result =
                await _statementService
                    .GetStatementAsync(
                        accountId,
                        DateTime.UtcNow
                            .AddDays(-30),
                        DateTime.UtcNow,
                        1,
                        10);

            // Assert

            result.Should()
                .NotBeNull();

            result.Transactions
                .Count.Should()
                .Be(2);

            result.TotalCredits
                .Should()
                .Be(5000);

            result.TotalDebits
                .Should()
                .Be(1000);
        }


        [Fact]
public async Task
    GetStatementAsync_ShouldReturnEmptyTransactions()
{
    // Arrange

    var accountId =
        Guid.NewGuid();

    _repositoryMock
        .Setup(x =>
            x.GetTransactionsAsync(
                accountId,
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>(),
                1,
                10))
        .ReturnsAsync(new List<Transaction>());

    // Act

    var result =
        await _statementService
            .GetStatementAsync(
                accountId,
                DateTime.UtcNow.AddDays(-30),
                DateTime.UtcNow,
                1,
                10);

    // Assert

    result.Should().NotBeNull();

    result.Transactions
        .Should().BeEmpty();

    result.TotalCredits
        .Should().Be(0);

    result.TotalDebits
        .Should().Be(0);
}

[Fact]
public async Task
    GetStatementAsync_ShouldCalculateTotalsCorrectly()
{
    // Arrange

    var accountId =
        Guid.NewGuid();

    var transactions =
        new List<Transaction>
        {
            new Transaction
            {
                Amount = 1000,
                Type = "credit"
            },

            new Transaction
            {
                Amount = 3000,
                Type = "credit"
            },

            new Transaction
            {
                Amount = 500,
                Type = "debit"
            }
        };

    _repositoryMock
        .Setup(x =>
            x.GetTransactionsAsync(
                accountId,
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>(),
                1,
                10))
        .ReturnsAsync(transactions);

    // Act

    var result =
        await _statementService
            .GetStatementAsync(
                accountId,
                DateTime.UtcNow.AddDays(-30),
                DateTime.UtcNow,
                1,
                10);

    // Assert

    result.TotalCredits
        .Should().Be(4000);

    result.TotalDebits
        .Should().Be(500);
}
    }
}