using P7CreateRestApi.Domain;
using P7CreateRestApi.Repositories.Interfaces;

namespace P7CreateRestApi.Repositories.Interfaces
{
    public interface IUserRepository : IGenericRepository<User, string> { }
}