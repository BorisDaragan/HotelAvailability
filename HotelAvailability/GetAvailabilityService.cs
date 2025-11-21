using HotelAvailability.Models;
using System.Globalization;

namespace HotelAvailability
{
    public class GetAvailabilityService : IGetAvailabilityService
    {
        private readonly List<Hotel> _hotels = new();
        private readonly List<Booking> _bookings = new();

        public GetAvailabilityService(
            IEnumerable<Hotel> hotels,
            IEnumerable<Booking> bookings)
        {
            _hotels = hotels?.ToList() ?? [];
            _bookings = bookings?.ToList() ?? [];
        }

        public int GetAvailability(string hotelId, string roomType, string from, string to)
        {
            var hotel = _hotels.First(h => h.Id == hotelId);
            int totalRooms = hotel.Rooms.Count(r => r.RoomType == roomType);

            DateTime start = DateTime.ParseExact(from, "yyyyMMdd", CultureInfo.InvariantCulture);
            DateTime end = DateTime.ParseExact(to, "yyyyMMdd", CultureInfo.InvariantCulture);

            int booked = 0;
            foreach (var b in _bookings.Where(b => b.HotelId == hotelId && b.RoomType == roomType))
            {
                DateTime bookingArrival = DateTime.ParseExact(b.Arrival, "yyyyMMdd", CultureInfo.InvariantCulture);
                DateTime bookingDeparture = DateTime.ParseExact(b.Departure, "yyyyMMdd", CultureInfo.InvariantCulture);

                if (start < bookingDeparture && end >= bookingArrival) booked++;
            }

            return totalRooms - booked;
        }
    }
}
