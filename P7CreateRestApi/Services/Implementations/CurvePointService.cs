using P7CreateRestApi.Domain;
using P7CreateRestApi.DTO;
using P7CreateRestApi.Repositories.Interfaces;
using P7CreateRestApi.Services.Interfaces;

namespace P7CreateRestApi.Services.Implementations
{
    public class CurvePointService : ICurvePointService
    {
        private readonly IGenericRepository<CurvePoint> _repository;

        public CurvePointService(IGenericRepository<CurvePoint> repository)
        {
            _repository = repository;
        }

        public IEnumerable<CurvePointDTO> GetAll()
        {
            return _repository.GetAllAsync().Select(c => ToDTO(c));
        }

        public CurvePointDTO? GetById(int id)
        {
            var entity = _repository.GetByIdAsync(id);
            return entity == null ? null : ToDTO(entity);
        }

        public CurvePointDTO Create(CreateCurvePointDTO dto)
        {
            var entity = new CurvePoint
            {
                CurveId = dto.CurveId,
                AsOfDate = dto.AsOfDate,
                Term = dto.Term,
                CurvePointValue = dto.CurvePointValue,
                CreationDate = DateTime.UtcNow
            };
            var created = _repository.AddAsync(entity);
            return ToDTO(created);
        }

        public CurvePointDTO? Update(int id, UpdateCurvePointDTO dto)
        {
            var existing = _repository.GetByIdAsync(id);
            if (existing == null) return null;

            existing.CurveId = dto.CurveId;
            existing.AsOfDate = dto.AsOfDate;
            existing.Term = dto.Term;
            existing.CurvePointValue = dto.CurvePointValue;

            var updated = _repository.UpdateAsync(existing);
            return updated == null ? null : ToDTO(updated);
        }

        public void Delete(int id)
        {
            _repository.DeleteAsync(id);
        }

        private static CurvePointDTO ToDTO(CurvePoint entity)
        {
            return new CurvePointDTO
            {
                Id = entity.Id,
                CurveId = entity.CurveId,
                AsOfDate = entity.AsOfDate,
                Term = entity.Term,
                CurvePointValue = entity.CurvePointValue,
                CreationDate = entity.CreationDate
            };
        }
    }
}