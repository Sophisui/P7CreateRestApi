using P7CreateRestApi.Domain;
using P7CreateRestApi.DTO;
using P7CreateRestApi.Repositories.Interfaces;
using P7CreateRestApi.Services.Interfaces;

namespace P7CreateRestApi.Services.Implementations
{
    public class RuleNameService : IRuleNameService
    {
        private readonly IGenericRepository<RuleName> _repository;

        public RuleNameService(IGenericRepository<RuleName> repository)
        {
            _repository = repository;
        }

        public IEnumerable<RuleNameDTO> GetAll()
        {
            return _repository.GetAllAsync().Select(r => ToDTO(r));
        }

        public RuleNameDTO? GetById(int id)
        {
            var entity = _repository.GetByIdAsync(id);
            return entity == null ? null : ToDTO(entity);
        }

        public RuleNameDTO Create(CreateRuleNameDTO dto)
        {
            var entity = new RuleName
            {
                Name = dto.Name,
                Description = dto.Description,
                Json = dto.Json,
                Template = dto.Template,
                SqlStr = dto.SqlStr,
                SqlPart = dto.SqlPart
            };
            var created = _repository.AddAsync(entity);
            return ToDTO(created);
        }

        public RuleNameDTO? Update(int id, UpdateRuleNameDTO dto)
        {
            var existing = _repository.GetByIdAsync(id);
            if (existing == null) return null;

            existing.Name = dto.Name;
            existing.Description = dto.Description;
            existing.Json = dto.Json;
            existing.Template = dto.Template;
            existing.SqlStr = dto.SqlStr;
            existing.SqlPart = dto.SqlPart;

            var updated = _repository.UpdateAsync(existing);
            return updated == null ? null : ToDTO(updated);
        }

        public void Delete(int id)
        {
            _repository.DeleteAsync(id);
        }

        private static RuleNameDTO ToDTO(RuleName entity)
        {
            return new RuleNameDTO
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                Json = entity.Json,
                Template = entity.Template,
                SqlStr = entity.SqlStr,
                SqlPart = entity.SqlPart
            };
        }
    }
}