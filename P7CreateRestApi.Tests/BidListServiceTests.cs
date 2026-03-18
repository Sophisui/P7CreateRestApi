using Moq;
using P7CreateRestApi.Domain;
using P7CreateRestApi.DTO;
using P7CreateRestApi.Repositories.Interfaces;
using P7CreateRestApi.Services.Implementations;
using Xunit;

namespace P7CreateRestApi.Tests
{
    public class BidListServiceTests
    {
        private readonly Mock<IGenericRepository<BidList>> _mockRepository;
        private readonly BidListService _service;

        public BidListServiceTests()
        {
            _mockRepository = new Mock<IGenericRepository<BidList>>();
            _service = new BidListService(_mockRepository.Object);
        }

        [Fact]
        public void GetAll_ShouldReturnAllBidLists()
        {
            // Arrange
            var bidLists = new List<BidList>
            {
                new BidList { BidListId = 1, Account = "Account1", BidType = "Type1" },
                new BidList { BidListId = 2, Account = "Account2", BidType = "Type2" }
            };
            _mockRepository.Setup(r => r.GetAllAsync()).Returns(bidLists);

            // Act
            var result = _service.GetAll();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public void GetById_ShouldReturnBidList_WhenExists()
        {
            // Arrange
            var bidList = new BidList { BidListId = 1, Account = "Account1", BidType = "Type1" };
            _mockRepository.Setup(r => r.GetByIdAsync(1)).Returns(bidList);

            // Act
            var result = _service.GetById(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Account1", result.Account);
        }

        [Fact]
        public void GetById_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync(999)).Returns((BidList?)null);

            // Act
            var result = _service.GetById(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void Create_ShouldReturnCreatedBidList()
        {
            // Arrange
            var dto = new CreateBidListDTO
            {
                Account = "Account1",
                BidType = "Type1",
                BidQuantity = 100
            };
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<BidList>()))
                .Returns((BidList b) => b);

            // Act
            var result = _service.Create(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Account1", result.Account);
            Assert.Equal("Type1", result.BidType);
        }

        [Fact]
        public void Update_ShouldReturnUpdatedBidList_WhenExists()
        {
            // Arrange
            var existing = new BidList { BidListId = 1, Account = "OldAccount", BidType = "OldType" };
            var dto = new UpdateBidListDTO { Account = "NewAccount", BidType = "NewType" };

            _mockRepository.Setup(r => r.GetByIdAsync(1)).Returns(existing);
            _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<BidList>()))
                .Returns((BidList b) => b);

            // Act
            var result = _service.Update(1, dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("NewAccount", result.Account);
            Assert.Equal("NewType", result.BidType);
        }

        [Fact]
        public void Update_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync(999)).Returns((BidList?)null);

            // Act
            var result = _service.Update(999, new UpdateBidListDTO());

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