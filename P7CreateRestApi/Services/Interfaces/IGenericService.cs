namespace P7CreateRestApi.Services.Interfaces
{
    public interface IGenericService<TDto, TCreateDto, TUpdateDto>
    {
        IEnumerable<TDto> GetAll();
        TDto? GetById(int id);
        TDto Create(TCreateDto dto);
        TDto? Update(int id, TUpdateDto dto);
        void Delete(int id);
    }
}