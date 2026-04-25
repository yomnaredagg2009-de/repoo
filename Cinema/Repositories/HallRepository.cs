using Cinema.Date;
using Cinema.Models;
using Cinema.Repositories.Interface;

namespace Cinema.Repositories
{
    public class HallRepository : IHallRepository
    {
        protected readonly AppDbContext _context;
        public HallRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Hall hall)
        {
            _context.Halls.Add(hall);
            _context.SaveChanges();
        }

        public List<Hall> GetAll() => _context.Halls.ToList();

        public Hall GetById(int id) => _context.Halls.Find(id);
    }
}
