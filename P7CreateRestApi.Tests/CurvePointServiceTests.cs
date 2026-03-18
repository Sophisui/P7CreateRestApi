using Moq;
using P7CreateRestApi.Domain;
using P7CreateRestApi.DTO;
using P7CreateRestApi.Repositories.Interfaces;
using P7CreateRestApi.Services.Implementations;
using Xunit;

namespace P7CreateRestApi.Tests
{
    public class CurvePointServiceTests
    {
        private readonly Mock<IGenericRepository<CurvePoint>> _mockRepository;
        private readonly CurvePointService _service;

        public CurvePointServiceTests()
        {
            _mockRepository = new Mock<IGenericRepository<CurvePoint>>();
            _service = new CurvePointService(_mockRepository.Object);
        }

        [Fact]
        public void GetAll_ShouldReturnAllCurvePoints()
        {
            // Arrange
            var curvePoints = new List<CurvePoint>
            {
                new CurvePoint { Id = 1, CurveId = 1, Term = 1.0, CurvePointValue = 100.0 },
                new CurvePoint { Id = 2, CurveId = 2, Term = 2.0, CurvePointValue = 200.0 }
            };
            _mockRepository.Setup(r => r.GetAllAsync()).Returns(curvePoints);

            // Act
            var result = _service.GetAll();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public void GetById_ShouldReturnCurvePoint_WhenExists()
        {
            // Arrange
            var curvePoint = new CurvePoint { Id = 1, CurveId = 1, Term = 1.0, CurvePointValue = 100.0 };
            _mockRepository.Setup(r => r.GetByIdAsync(1)).Returns(curvePoint);

            // Act
            var result = _service.GetById(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal((byte)1, result.CurveId);
            Assert.Equal(100.0, result.CurvePointValue);
        }

        [Fact]
        public void GetById_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync(999)).Returns((CurvePoint?)null);

            // Act
            var result = _service.GetById(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void Create_ShouldReturnCreatedCurvePoint()
        {
            // Arrange
            var dto = new CreateCurvePointDTO
            {
                CurveId = 1,
                Term = 1.0,
                CurvePointValue = 100.0,
                AsOfDate = DateTime.UtcNow
            };
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<CurvePoint>()))
                .Returns((CurvePoint c) => c);

            // Act
            var result = _service.Create(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal((byte)1, result.CurveId);
            Assert.Equal(100.0, result.CurvePointValue);
        }

        [Fact]
        public void Update_ShouldReturnUpdatedCurvePoint_WhenExists()
        {
            // Arrange
            var existing = new CurvePoint { Id = 1, CurveId = 1, Term = 1.0, CurvePointValue = 100.0 };
            var dto = new UpdateCurvePointDTO { CurveId = 2, Term = 2.0, CurvePointValue = 200.0 };

            _mockRepository.Setup(r => r.GetByIdAsync(1)).Returns(existing);
            _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<CurvePoint>()))
                .Returns((CurvePoint c) => c);

            // Act
            var result = _service.Update(1, dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(200.0, result.CurvePointValue);
            Assert.Equal(2.0, result.Term);
        }

        [Fact]
        public void Update_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync(999)).Returns((CurvePoint?)null);

            // Act
            var result = _service.Update(999, new UpdateCurvePointDTO());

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