using HotelAvailability.Models;

public interface IInputService
{
    bool CanHandle(string input);
    void Handle(string input, List<Hotel> hotels, List<Booking> bookings);
}

