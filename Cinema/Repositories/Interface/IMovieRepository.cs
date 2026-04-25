using Cinema.Models;

namespace Cinema.Repositories.Interface
{
    public interface IMovieRepository
    {
        public List<Movies> GetAll();
        public List<Movies> Search(string title);
        public Movies GetById(int id);
        public void Add(Movies movies);
        public void Update(Movies movies);
        public void Delete(int id);
    }
}
