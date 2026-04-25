using Cinema.Date;
using Cinema.Models;
using Cinema.Repositories.Interface;

namespace Cinema.Repositories
{
    public class UserRepository : IUserRepository
    {
        protected readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }



        public List<User> GetAll() => _context.Users.ToList();

        public User GetById(int id) => _context.Users.Find(id);

      
    }
}
