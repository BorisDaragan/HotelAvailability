using HotelAvailability.Models;

namespace HotelAvailability.Tests
{
    public class GetAvailabilityServiceTests
    {
        private Hotel TestHotel => new Hotel
        {
            Id = "H1",
            Name = "Test Hotel",
            Rooms =
            [
                new Room { RoomId = "101", RoomType = "SGL" },
                new Room { RoomId = "102", RoomType = "SGL" },
                new Room { RoomId = "201", RoomType = "DBL" }
            ],
            RoomTypes =
            [
                new RoomType { Code = "SGL", Description = "Single" },
                new RoomType { Code = "DBL", Description = "Double" }
            ]
        };

        private Booking B(string arrival, string departure, string type) =>
            new Booking
            {
                HotelId = "H1",
                Arrival = arrival,
                Departure = departure,
                RoomType = type,
                RoomRate = "Standard"
            };


        [Fact]
        public void ReturnsFullAvailability_WhenNoBookings()
        {
            var svc = new GetAvailabilityService(
                new[] { TestHotel },
                Array.Empty<Booking>());

            int result = svc.GetAvailability("H1", "SGL", "20240101", "20240101");

            Assert.Equal(2, result);
        }

        [Fact]
        public void ReturnsZero_WhenFullyBooked()
        {
            var svc = new GetAvailabilityService(
                new[] { TestHotel },
                new[]
                {
                    B("20240101","20240105","SGL"),
                    B("20240101","20240105","SGL")
                });

            int result = svc.GetAvailability("H1", "SGL", "20240102", "20240103");

            Assert.Equal(0, result);
        }

        [Fact]
        public void AllowsNegativeAvailability_WhenOverbooked()
        {
            var svc = new GetAvailabilityService(
                new[] { TestHotel },
                new[]
                {
                    B("20240101","20240105","SGL"),
                    B("20240101","20240105","SGL"),
                    B("20240102","20240104","SGL")
                });

            int result = svc.GetAvailability("H1", "SGL", "20240102", "20240103");

            Assert.Equal(-1, result);
        }

        [Fact]
        public void NonOverlappingBookingsDoNotAffectAvailability()
        {
            var svc = new GetAvailabilityService(
                new[] { TestHotel },
                new[]
                {
                    B("20240110","20240112","SGL")
                });

            int result = svc.GetAvailability("H1", "SGL", "20240101", "20240105");

            Assert.Equal(2, result);
        }


        [Fact]
        public void Throws_WhenHotelNotFound()
        {
            var svc = new GetAvailabilityService(
                Array.Empty<Hotel>(),
                Array.Empty<Booking>());

            Assert.Throws<InvalidOperationException>(() =>
                svc.GetAvailability("H1", "SGL", "20240101", "20240101"));
        }

        [Fact]
        public void ReturnsZero_WhenRoomTypeNotInHotel()
        {
            var svc = new GetAvailabilityService(
                new[] { TestHotel },
                new[] { B("20240101", "20240103", "SGL") });

            int result = svc.GetAvailability("H1", "NONEXIST", "20240101", "20240102");

            Assert.Equal(0, result);
        }


        [Fact]
        public void SameDayRange_IsValid()
        {
            var svc = new GetAvailabilityService(
                new[] { TestHotel },
                Array.Empty<Booking>());

            int result = svc.GetAvailability("H1", "SGL", "20240107", "20240107");

            Assert.Equal(2, result);
        }

        [Fact]
        public void Overlapping_BookingStartsBeforeRange()
        {
            var svc = new GetAvailabilityService(
                new[] { TestHotel },
                new[]
                {
                    B("20240101","20240110","SGL")
                });

            int result = svc.GetAvailability("H1", "SGL", "20240105", "20240106");

            Assert.Equal(1, result);
        }

        [Fact]
        public void Overlapping_BookingEndsInsideRange()
        {
            var svc = new GetAvailabilityService(
                new[] { TestHotel },
                new[]
                {
                    B("20240105","20240106","SGL")
                });

            int result = svc.GetAvailability("H1", "SGL", "20240101", "20240110");

            Assert.Equal(1, result);
        }

        [Fact]
        public void Overlapping_BookingFullyInsideRange()
        {
            var svc = new GetAvailabilityService(
                new[] { TestHotel },
                new[]
                {
                    B("20240105","20240106","SGL")
                });

            int result = svc.GetAvailability("H1", "SGL", "20240101", "20240110");

            Assert.Equal(1, result);
        }

        [Fact]
        public void Overlapping_RangeInsideBooking()
        {
            var svc = new GetAvailabilityService(
                new[] { TestHotel },
                new[]
                {
                    B("20240101","20240110","SGL")
                });

            int result = svc.GetAvailability("H1", "SGL", "20240103", "20240104");

            Assert.Equal(1, result);
        }

        [Fact]
        public void Throws_WhenInvalidDateFormat()
        {
            var svc = new GetAvailabilityService(
                new[] { TestHotel },
                Array.Empty<Booking>());

            Assert.Throws<FormatException>(() =>
                svc.GetAvailability("H1", "SGL", "2024-01-01", "20240101"));
        }


        [Fact]
        public void MultipleBookingsCorrectlyCounted()
        {
            var svc = new GetAvailabilityService(
                new[] { TestHotel },
                new[]
                {
                    B("20240102","20240104","SGL"),
                    B("20240103","20240105","SGL")
                });

            int result = svc.GetAvailability("H1", "SGL", "20240103", "20240103");

            Assert.Equal(0, result);
        }
    }
}
