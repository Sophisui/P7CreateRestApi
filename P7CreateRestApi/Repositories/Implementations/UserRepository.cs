using P7CreateRestApi.Data;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace P7CreateRestApi.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        protected readonly LocalDbContext _context;

        public UserRepository(LocalDbContext context)
        {
            _context = context;
        }

        public IEnumerable<User> GetAllAsync()
            => _context.Users.ToList();

        public User? GetByIdAsync(string id)
            => _context.Users.Find(id);

        public User AddAsync(User entity)
        {
            _context.Users.Add(entity);
            _context.SaveChanges();
            return entity;
        }

        public User? UpdateAsync(User entity)
        {
            _context.Users.Update(entity);
            _context.SaveChanges();
            return entity;
        }

        public void DeleteAsync(string id)
        {
            var entity = _context.Users.Find(id);
            if (entity != null)
            {
                _context.Users.Remove(entity);
                _context.SaveChanges();
            }
        }

        public bool Exists(string id)
            => _context.Users.Find(id) != null;
    }
}