using Cinema.Models;

namespace Cinema.Repositories.Interface
{
    public interface IShowtimeRepository
    {
        public List<Showtimes> GetAll(DateTime? Date, int? MovieId, int? HallId);
       
        public Showtimes GetById(int id);
        public void Add(Showtimes showtimes);
        public void Update(Showtimes showtimes);
        public void Delete(int id);
    }
}
