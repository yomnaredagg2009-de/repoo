using Cinema.Date;
using Cinema.Models;
using Cinema.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Repositories
{
    public class ShowtimeRepository : IShowtimeRepository
    {

        protected readonly AppDbContext _context;
        public ShowtimeRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(Showtimes showtimes)
        {
            _context.Showtimes.Add(showtimes);
            _context.SaveChanges();
         
        }

        public void Delete(int id)
        {
            var showtime = _context.Showtimes.Find(id);
            if (showtime != null)
            {
                _context.Showtimes.Remove(showtime);
                _context.SaveChanges();
            }
        }

        //public List<Showtimes> Filter(DateTime? Date, int? MovieId, int? HallId)
        //{

        //}
        public List<Showtimes> GetAll(DateTime? Date, int? MovieId, int? HallId)
        {

            var query = _context.Showtimes.Include(e => e.Movies).Include(e => e.Hall).AsQueryable().ToList();
            if (MovieId.HasValue)
            {
                query = query.Where(e => e.MovieId == MovieId).ToList();
            }
            if (HallId.HasValue)
            {
                query = query.Where(e => e.HallId == HallId).ToList();
            }
            if (Date.HasValue)
            {
                query = query.Where(e => e.StartTime == Date.Value.Date).ToList();
            }
            return query.ToList();
        }

        public Showtimes GetById(int id) => _context.Showtimes.Include(e => e.Movies).Include(e => e.Hall).FirstOrDefault(s => s.ShowtimesId==id);

        public void Update(Showtimes showtimes)
        {
            _context.Showtimes.Update(showtimes);
            _context.SaveChanges();
        }
    }
}
