using P7CreateRestApi.DTO;

namespace P7CreateRestApi.Services.Interfaces
{
    public interface IRatingService
        : IGenericService<RatingDTO, CreateRatingDTO, UpdateRatingDTO>
    { }
}