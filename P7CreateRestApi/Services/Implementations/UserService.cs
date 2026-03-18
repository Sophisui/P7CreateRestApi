using P7CreateRestApi.Domain;
using P7CreateRestApi.DTO;
using P7CreateRestApi.Repositories.Interfaces;
using P7CreateRestApi.Services.Interfaces;

namespace P7CreateRestApi.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;

        public UserService(IUserRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<UserDTO> GetAll()
        {
            return _repository.GetAllAsync().Select(u => ToDTO(u));
        }

        public UserDTO? GetById(int id)
        {
            return null;
        }

        public UserDTO? GetByStringId(string id)
        {
            var entity = _repository.GetByIdAsync(id);
            return entity == null ? null : ToDTO(entity);
        }

        public UserDTO Create(CreateUserDTO dto)
        {
            var entity = new User
            {
                UserName = dto.Username,
                Fullname = dto.Fullname,
                Role = dto.Role
            };
            var created = _repository.AddAsync(entity);
            return ToDTO(created);
        }

        public UserDTO? Update(int id, UpdateUserDTO dto)
        {
            return null;
        }

        public UserDTO? UpdateByStringId(string id, UpdateUserDTO dto)
        {
            var existing = _repository.GetByIdAsync(id);
            if (existing == null) return null;

            existing.UserName = dto.Username;
            existing.Fullname = dto.Fullname;
            existing.Role = dto.Role;

            var updated = _repository.UpdateAsync(existing);
            return updated == null ? null : ToDTO(updated);
        }

        public void Delete(int id)
        {
        }

        public void DeleteByStringId(string id)
        {
            _repository.DeleteAsync(id);
        }

        private static UserDTO ToDTO(User entity)
        {
            return new UserDTO
            {
                Id = entity.Id,
                Username = entity.UserName ?? string.Empty,
                Fullname = entity.Fullname,
                Role = entity.Role
            };
        }
    }
}