using Moq;
using P7CreateRestApi.Domain;
using P7CreateRestApi.DTO;
using P7CreateRestApi.Repositories.Interfaces;
using P7CreateRestApi.Services.Implementations;
using Xunit;

namespace P7CreateRestApi.Tests
{
    public class RatingServiceTests
    {
        private readonly Mock<IGenericRepository<Rating>> _mockRepository;
        private readonly RatingService _service;

        public RatingServiceTests()
        {
            _mockRepository = new Mock<IGenericRepository<Rating>>();
            _service = new RatingService(_mockRepository.Object);
        }

        [Fact]
        public void GetAll_ShouldReturnAllRatings()
        {
            // Arrange
            var ratings = new List<Rating>
            {
                new Rating { Id = 1, MoodysRating = "Aaa", SandPRating = "AAA", FitchRating = "AAA" },
                new Rating { Id = 2, MoodysRating = "Aa1", SandPRating = "AA+", FitchRating = "AA+" }
            };
            _mockRepository.Setup(r => r.GetAllAsync()).Returns(ratings);

            // Act
            var result = _service.GetAll();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public void GetById_ShouldReturnRating_WhenExists()
        {
            // Arrange
            var rating = new Rating { Id = 1, MoodysRating = "Aaa", SandPRating = "AAA", FitchRating = "AAA" };
            _mockRepository.Setup(r => r.GetByIdAsync(1)).Returns(rating);

            // Act
            var result = _service.GetById(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Aaa", result.MoodysRating);
            Assert.Equal("AAA", result.SandPRating);
        }

        [Fact]
        public void GetById_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync(999)).Returns((Rating?)null);

            // Act
            var result = _service.GetById(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void Create_ShouldReturnCreatedRating()
        {
            // Arrange
            var dto = new CreateRatingDTO
            {
                MoodysRating = "Aaa",
                SandPRating = "AAA",
                FitchRating = "AAA",
                OrderNumber = 1
            };
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<Rating>()))
                .Returns((Rating r) => r);

            // Act
            var result = _service.Create(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Aaa", result.MoodysRating);
            Assert.Equal("AAA", result.FitchRating);
        }

        [Fact]
        public void Update_ShouldReturnUpdatedRating_WhenExists()
        {
            // Arrange
            var existing = new Rating { Id = 1, MoodysRating = "Aaa", SandPRating = "AAA", FitchRating = "AAA" };
            var dto = new UpdateRatingDTO { MoodysRating = "Aa1", SandPRating = "AA+", FitchRating = "AA+" };

            _mockRepository.Setup(r => r.GetByIdAsync(1)).Returns(existing);
            _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<Rating>()))
                .Returns((Rating r) => r);

            // Act
            var result = _service.Update(1, dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Aa1", result.MoodysRating);
            Assert.Equal("AA+", result.SandPRating);
        }

        [Fact]
        public void Update_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync(999)).Returns((Rating?)null);

            // Act
            var result = _service.Update(999, new UpdateRatingDTO());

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