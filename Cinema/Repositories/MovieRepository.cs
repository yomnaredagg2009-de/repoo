using Cinema.Date;
using Cinema.Models;
using Cinema.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        protected readonly AppDbContext _context;
        public MovieRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Movies> GetAll() => _context.Movies.ToList();

        public Movies GetById(int id) => _context.Movies.Find(id);

        public void Add(Movies movies)
        {
            _context.Movies.Add(movies);
            _context.SaveChanges();            
        }    

        
        public List<Movies> Search(string title)
        {
            var query = _context.Movies.AsQueryable();

            if (!string.IsNullOrEmpty(title))
            {
                query = query.Where(x => x.Title.Contains(title));
            }

   

            return query.ToList();
           
        }
    
        public void Delete(int id)
        {
            var movie = _context.Movies.Find(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
                _context.SaveChanges();
            }
        }
        public void Update(Movies movies)
        {
            _context.Movies.Update(movies);
            _context.SaveChanges();
        }
    }
}
