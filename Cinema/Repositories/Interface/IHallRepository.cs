using Cinema.Models;

namespace Cinema.Repositories.Interface
{
    public interface IHallRepository
    {
        public List<Hall> GetAll();
        public Hall GetById(int id);
        public void Add(Hall hall);
        
    }
}
