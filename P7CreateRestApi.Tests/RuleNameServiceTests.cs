using Moq;
using P7CreateRestApi.Domain;
using P7CreateRestApi.DTO;
using P7CreateRestApi.Repositories.Interfaces;
using P7CreateRestApi.Services.Implementations;
using Xunit;

namespace P7CreateRestApi.Tests
{
    public class RuleNameServiceTests
    {
        private readonly Mock<IGenericRepository<RuleName>> _mockRepository;
        private readonly RuleNameService _service;

        public RuleNameServiceTests()
        {
            _mockRepository = new Mock<IGenericRepository<RuleName>>();
            _service = new RuleNameService(_mockRepository.Object);
        }

        [Fact]
        public void GetAll_ShouldReturnAllRuleNames()
        {
            // Arrange
            var ruleNames = new List<RuleName>
            {
                new RuleName { Id = 1, Name = "Rule1", Description = "Description1" },
                new RuleName { Id = 2, Name = "Rule2", Description = "Description2" }
            };
            _mockRepository.Setup(r => r.GetAllAsync()).Returns(ruleNames);

            // Act
            var result = _service.GetAll();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public void GetById_ShouldReturnRuleName_WhenExists()
        {
            // Arrange
            var ruleName = new RuleName { Id = 1, Name = "Rule1", Description = "Description1" };
            _mockRepository.Setup(r => r.GetByIdAsync(1)).Returns(ruleName);

            // Act
            var result = _service.GetById(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Rule1", result.Name);
            Assert.Equal("Description1", result.Description);
        }

        [Fact]
        public void GetById_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync(999)).Returns((RuleName?)null);

            // Act
            var result = _service.GetById(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void Create_ShouldReturnCreatedRuleName()
        {
            // Arrange
            var dto = new CreateRuleNameDTO
            {
                Name = "Rule1",
                Description = "Description1",
                Json = "{}",
                Template = "Template1",
                SqlStr = "SELECT *",
                SqlPart = "WHERE id = 1"
            };
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<RuleName>()))
                .Returns((RuleName r) => r);

            // Act
            var result = _service.Create(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Rule1", result.Name);
            Assert.Equal("Description1", result.Description);
        }

        [Fact]
        public void Update_ShouldReturnUpdatedRuleName_WhenExists()
        {
            // Arrange
            var existing = new RuleName { Id = 1, Name = "Rule1", Description = "Description1" };
            var dto = new UpdateRuleNameDTO { Name = "UpdatedRule", Description = "UpdatedDescription" };

            _mockRepository.Setup(r => r.GetByIdAsync(1)).Returns(existing);
            _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<RuleName>()))
                .Returns((RuleName r) => r);

            // Act
            var result = _service.Update(1, dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("UpdatedRule", result.Name);
            Assert.Equal("UpdatedDescription", result.Description);
        }

        [Fact]
        public void Update_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync(999)).Returns((RuleName?)null);

            // Act
            var result = _service.Update(999, new UpdateRuleNameDTO());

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