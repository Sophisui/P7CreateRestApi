using Moq;
using P7CreateRestApi.Domain;
using P7CreateRestApi.DTO;
using P7CreateRestApi.Repositories.Interfaces;
using P7CreateRestApi.Services.Implementations;
using Xunit;

namespace P7CreateRestApi.Tests
{
    public class TradeServiceTests
    {
        private readonly Mock<IGenericRepository<Trade>> _mockRepository;
        private readonly TradeService _service;

        public TradeServiceTests()
        {
            _mockRepository = new Mock<IGenericRepository<Trade>>();
            _service = new TradeService(_mockRepository.Object);
        }

        [Fact]
        public void GetAll_ShouldReturnAllTrades()
        {
            // Arrange
            var trades = new List<Trade>
            {
                new Trade { TradeId = 1, Account = "Account1", AccountType = "Type1" },
                new Trade { TradeId = 2, Account = "Account2", AccountType = "Type2" }
            };
            _mockRepository.Setup(r => r.GetAllAsync()).Returns(trades);

            // Act
            var result = _service.GetAll();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public void GetById_ShouldReturnTrade_WhenExists()
        {
            // Arrange
            var trade = new Trade { TradeId = 1, Account = "Account1", AccountType = "Type1" };
            _mockRepository.Setup(r => r.GetByIdAsync(1)).Returns(trade);

            // Act
            var result = _service.GetById(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Account1", result.Account);
            Assert.Equal("Type1", result.AccountType);
        }

        [Fact]
        public void GetById_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync(999)).Returns((Trade?)null);

            // Act
            var result = _service.GetById(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void Create_ShouldReturnCreatedTrade()
        {
            // Arrange
            var dto = new CreateTradeDTO
            {
                Account = "Account1",
                AccountType = "Type1",
                BuyQuantity = 100.0,
                SellQuantity = 50.0,
                BuyPrice = 10.0,
                SellPrice = 12.0,
                Trader = "Trader1"
            };
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<Trade>()))
                .Returns((Trade t) => t);

            // Act
            var result = _service.Create(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Account1", result.Account);
            Assert.Equal("Type1", result.AccountType);
            Assert.Equal(100.0, result.BuyQuantity);
        }

        [Fact]
        public void Update_ShouldReturnUpdatedTrade_WhenExists()
        {
            // Arrange
            var existing = new Trade { TradeId = 1, Account = "OldAccount", AccountType = "OldType" };
            var dto = new UpdateTradeDTO
            {
                Account = "NewAccount",
                AccountType = "NewType",
                Trader = "NewTrader"
            };

            _mockRepository.Setup(r => r.GetByIdAsync(1)).Returns(existing);
            _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<Trade>()))
                .Returns((Trade t) => t);

            // Act
            var result = _service.Update(1, dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("NewAccount", result.Account);
            Assert.Equal("NewType", result.AccountType);
        }

        [Fact]
        public void Update_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync(999)).Returns((Trade?)null);

            // Act
            var result = _service.Update(999, new UpdateTradeDTO());

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void Delete_ShouldCallRepository_WhenExists()
        {
            // Arrange
            _mockRepository.Setup(r => r.DeleteAsync(1));

            // Act
            _service.Delete(1);

            // Assert
            _mockRepository.Verify(r => r.DeleteAsync(1), Times.Once);
        }
    }
}