using Cinema.Models;
using Cinema.Repositories.Interface;
using Cinema.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Controllers
{
    public class BookingController : Controller
    {
        protected readonly IBookingRepository _bookingRepository;
        protected readonly IShowtimeRepository Showrepo;
        protected readonly IUserRepository userRepository;

        public BookingController(IShowtimeRepository showrepo, IUserRepository userRepository)
        {
            Showrepo = showrepo;
            this.userRepository = userRepository;
        }

        public IActionResult Index(int ?userId,DateTime? date)
        {
            var vm = new BookingUSVM()
            {
                bookings = _bookingRepository.GetAll(userId, date),
                Users = userRepository.GetAll(),
                Showtimes = Showrepo.GetAll(null,null,null)

            };
            return View(vm);
        }

        public IActionResult Create()
        {
            var vm = new BookingUSVM()
            {
                Users = userRepository.GetAll(),
                Showtimes = Showrepo.GetAll(null, null, null)
            };
            return View(vm);
        }

        public IActionResult Create(BookingUSVM VM)
        {
            var item = new Booking()
            {
                UserId = VM.UserFilter,
                ShowtiemId = VM.ShowtimeId,
                BookingDate = VM.BookingDate,
                NumberOfSeats = VM.NumberOfSeats
            };
            _bookingRepository.Add(item);
            return RedirectToAction("Index");
        }
        
    }
}
