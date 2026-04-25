using Cinema.Models;

namespace Cinema.Repositories.Interface
{
    public interface IUserRepository
    {
        public List<User> GetAll();
        public User GetById(int id);
        public void Add(User user);


    }
}
