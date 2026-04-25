using Cinema.Models;
using System;

namespace Cinema.Repositories.Interface
{
    public interface IBookingRepository
    {
        public List<Booking> GetAll(int? userId, DateTime? date);
      //  List<Booking> Filter(int? userId = null, DateTime? date = null);
        public Booking GetById(int id);
        public string Add(Booking booking);
        public void Update(Booking booking);
        public void Delete(int id);
    }
}
