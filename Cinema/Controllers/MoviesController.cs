using Cinema.Models;
using Cinema.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Controllers
{
    public class MoviesController : Controller
    {
        private readonly IMovieRepository repo;

        public MoviesController(IMovieRepository movieRepo)
        {
            repo = movieRepo;
        }
        public IActionResult Index() => View(repo.GetAll());

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Movies movies)
        {
            repo.Add(movies);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var t = repo.GetById(id);
            if (t == null)
            {
                return NotFound();
            }
            return View(t);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Movies collection)
        {
            repo.Update(collection);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            repo.Delete(id);
            return RedirectToAction(nameof(Index));
        }


        public IActionResult Search(string title)
        {
            var data = repo.Search(title);
            return View("Index",data);
        }

    } 
}
