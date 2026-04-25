using Cinema.Date;
using Cinema.Models;
using Cinema.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Repositories
{
    public class BookingRepository : IBookingRepository
    {

        protected readonly AppDbContext _context;
        public BookingRepository(AppDbContext context)
        {
            _context = context;
        }
        public string Add(Booking booking)
        {
            var showtime = _context.Showtimes.Include(s => s.Hall)
                .FirstOrDefault(s => s.ShowtimesId == booking.ShowtiemId);

            if (showtime == null) return "Showtime not found";

            int bookingSeats = _context.Bookings
                .Where(b => b.ShowtiemId == booking.ShowtiemId)
                .Sum(b => b.NumberOfSeats);

            if(bookingSeats + booking.NumberOfSeats > showtime.Hall.Capacity)
            {
                return "Overbooking not allowed";
            }
           _context.Bookings.Add(booking);
            _context.SaveChanges();

            return "Booking Successful";
        }

        public void Delete(int id)
        {
            var booking = _context.Bookings.Find(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                _context.SaveChanges();
            }
        }

        //public List<Booking> Filter(int? userId, DateTime? date)
        //{
        //    var query = _context.Bookings.AsQueryable();

        //    if (userId.HasValue)
        //        query = query.Where(b => b.UserId == userId);


        //    if (date.HasValue)
        //    {                
        //       query = query.Where(b => b.BookingDate == date.Value.Date);
        //    }
        //    return query.ToList();
        //}




        public List<Booking> GetAll(int? userId, DateTime? date)
        {
            var query = _context.Bookings.Include(e => e.User).Include(e => e.Showtimes).AsQueryable().ToList();

            if (userId.HasValue)
            {
                query = query.Where(b => b.UserId == userId).ToList();
            }

            if (date.HasValue)
            {
                query = query.Where(b => b.BookingDate == date.Value.Date).ToList();
            }
            return query.ToList();
        }

        public Booking GetById(int id) => _context.Bookings.Find(id);

        public void Update(Booking booking)
        {
            _context.Bookings.Update(booking);
            _context.SaveChanges();
        }
    }
}
