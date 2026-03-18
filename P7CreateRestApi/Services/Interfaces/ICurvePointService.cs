using P7CreateRestApi.DTO;

namespace P7CreateRestApi.Services.Interfaces
{
    public interface ICurvePointService
        : IGenericService<CurvePointDTO, CreateCurvePointDTO, UpdateCurvePointDTO>
    { }
}