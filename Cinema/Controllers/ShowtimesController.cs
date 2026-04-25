using Cinema.Models;
using Cinema.Repositories.Interface;
using Cinema.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Controllers
{
    public class ShowtimesController : Controller
    {
        protected readonly IShowtimeRepository repo;
        protected readonly IMovieRepository movieRepository;
        protected readonly IHallRepository hallRepository;

        public ShowtimesController(IShowtimeRepository repo, IMovieRepository movieRepository, IHallRepository hallRepository)
        {
            this.repo = repo;
            this.movieRepository = movieRepository;
            this.hallRepository = hallRepository;
        }

        public IActionResult Index(DateTime? Date, int? MovieId, int? HallId)
        {
            var vm = new ShowingMHVM()
            {
                Showtimes = repo.GetAll(Date, MovieId, HallId),
                MovieList = movieRepository.GetAll(),
                HallList = hallRepository.GetAll(),
                DateFilter = Date,
                MovieFilter = MovieId,
                HallFilter = HallId
            };
            return View(vm);
        }

        public IActionResult Create()
        {
            var vm = new ShowingMHVM()
            {
                MovieList = movieRepository.GetAll(),
                HallList = hallRepository.GetAll()
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult Create(ShowingMHVM vm)
        {
            if (vm.MovieId == 0 || vm.HallId == 0)
            {
                ModelState.AddModelError("", "Please select Movie and Hall");

                vm.MovieList = movieRepository.GetAll();
                vm.HallList = hallRepository.GetAll();

                return View(vm);
            }
            var date = new Showtimes()
            {
                StartTime = vm.StartTime,
                HallId = vm.HallId,
                MovieId = vm.MovieId,
                //ShowtimesId = vm.ShowtimeId
            };
            repo.Add(date);
            return RedirectToAction("Index");
        }


    }
}
