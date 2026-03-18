using P7CreateRestApi.Domain;
using P7CreateRestApi.DTO;
using P7CreateRestApi.Repositories.Interfaces;
using P7CreateRestApi.Services.Interfaces;

namespace P7CreateRestApi.Services.Implementations
{
    public class RatingService : IRatingService
    {
        private readonly IGenericRepository<Rating> _repository;

        public RatingService(IGenericRepository<Rating> repository)
        {
            _repository = repository;
        }

        public IEnumerable<RatingDTO> GetAll()
        {
            return _repository.GetAllAsync().Select(r => ToDTO(r));
        }

        public RatingDTO? GetById(int id)
        {
            var entity = _repository.GetByIdAsync(id);
            return entity == null ? null : ToDTO(entity);
        }

        public RatingDTO Create(CreateRatingDTO dto)
        {
            var entity = new Rating
            {
                MoodysRating = dto.MoodysRating,
                SandPRating = dto.SandPRating,
                FitchRating = dto.FitchRating,
                OrderNumber = dto.OrderNumber
            };
            var created = _repository.AddAsync(entity);
            return ToDTO(created);
        }

        public RatingDTO? Update(int id, UpdateRatingDTO dto)
        {
            var existing = _repository.GetByIdAsync(id);
            if (existing == null) return null;

            existing.MoodysRating = dto.MoodysRating;
            existing.SandPRating = dto.SandPRating;
            existing.FitchRating = dto.FitchRating;
            existing.OrderNumber = dto.OrderNumber;

            var updated = _repository.UpdateAsync(existing);
            return updated == null ? null : ToDTO(updated);
        }

        public void Delete(int id)
        {
            _repository.DeleteAsync(id);
        }

        private static RatingDTO ToDTO(Rating entity)
        {
            return new RatingDTO
            {
                Id = entity.Id,
                MoodysRating = entity.MoodysRating,
                SandPRating = entity.SandPRating,
                FitchRating = entity.FitchRating,
                OrderNumber = entity.OrderNumber
            };
        }
    }
}