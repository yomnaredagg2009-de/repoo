using Cinema.Models;
using Cinema.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Controllers
{
    public class HallController : Controller
    {
        private readonly IHallRepository _hallRepo;

        public HallController(IHallRepository hallRepo)
        {
            _hallRepo = hallRepo;
        }

        public IActionResult Index()
        {
            return View(_hallRepo.GetAll());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Hall hall)
        {
            if (ModelState.IsValid)
            {
                _hallRepo.Add(hall);
                return RedirectToAction("Index");
            }
            return View(hall);
        }

    }
}
