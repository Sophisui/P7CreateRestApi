using P7CreateRestApi.DTO;

namespace P7CreateRestApi.Services.Interfaces
{
    public interface IUserService : IGenericService<UserDTO, CreateUserDTO, UpdateUserDTO>
    {
        UserDTO? GetByStringId(string id);
        UserDTO? UpdateByStringId(string id, UpdateUserDTO dto);
        void DeleteByStringId(string id);
    }
}