using BankStatementAPI.Controllers;
using BankStatementAPI.DTOs;
using BankStatementAPI.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BankStatementAPI.Tests.Controllers
{
    public class StatementControllerTests
    {
        private readonly Mock<IStatementService>
            _serviceMock;

        private readonly StatementsController
            _controller;

        public StatementControllerTests()
        {
            _serviceMock =
                new Mock<IStatementService>();

            _controller =
                new StatementsController(
                    _serviceMock.Object);
        }

        [Fact]
        public async Task
            GetStatement_ShouldReturnOkResult()
        {
            // Arrange

            var accountId =
                Guid.NewGuid();

            var response =
                new StatementResponseDto
                {
                    AccountId = accountId,
                    TotalCredits = 5000,
                    TotalDebits = 1000,
                    Transactions =
                        new List<TransactionDto>()
                };

            _serviceMock
                .Setup(x =>
                    x.GetStatementAsync(
                        accountId,
                        It.IsAny<DateTime>(),
                        It.IsAny<DateTime>(),
                        1,
                        10))
                .ReturnsAsync(response);

            // Act

            var result =
                await _controller
                    .GetStatement(
                        accountId,
                        DateTime.UtcNow
                            .AddDays(-30),
                        DateTime.UtcNow,
                        1,
                        10);

            // Assert

            result.Should()
                .NotBeNull();

            var okResult =
                result as OkObjectResult;

            okResult.Should()
                .NotBeNull();

            okResult!.StatusCode
                .Should()
                .Be(200);
        }

        [Fact]
        public async Task
            GetStatement_ShouldReturnCorrectData()
        {
            // Arrange

            var accountId =
                Guid.NewGuid();

            var response =
                new StatementResponseDto
                {
                    AccountId = accountId,
                    TotalCredits = 7000,
                    TotalDebits = 1500,
                    Transactions =
                        new List<TransactionDto>()
                };

            _serviceMock
                .Setup(x =>
                    x.GetStatementAsync(
                        accountId,
                        It.IsAny<DateTime>(),
                        It.IsAny<DateTime>(),
                        1,
                        10))
                .ReturnsAsync(response);

            // Act

            var result =
                await _controller
                    .GetStatement(
                        accountId,
                        DateTime.UtcNow
                            .AddDays(-30),
                        DateTime.UtcNow,
                        1,
                        10);

            // Assert

            var okResult =
                result as OkObjectResult;

            var data =
                okResult!.Value
                as StatementResponseDto;

            data.Should()
                .NotBeNull();

            data!.TotalCredits
                .Should()
                .Be(7000);

            data.TotalDebits
                .Should()
                .Be(1500);
        }
    }
}