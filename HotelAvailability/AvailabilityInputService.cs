
using HotelAvailability;
using HotelAvailability.Models;

public class AvailabilityInputService : IInputService
{
    private IGetAvailabilityService _getAvailabilityService;

    public AvailabilityInputService(IGetAvailabilityService getAvailabilityService)
    {
        _getAvailabilityService = getAvailabilityService;
    }

    public bool CanHandle(string input) => input.StartsWith("Availability");

    public void Handle(string input, List<Hotel> hotels, List<Booking> bookings)
    {
        // Format: Availability(H1, 20240901-20240903, SGL)

        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentNullException(nameof(input), "Input cannot be null or empty.");

        int openParen = input.IndexOf('(');
        int closeParen = input.IndexOf(')');

        if (openParen < 0 || closeParen < 0 || closeParen <= openParen)
            throw new FormatException("Input must be in the format: Availability(hotelId, date or date-range, roomType)");

        string inner = input.Substring(openParen + 1, closeParen - openParen - 1);
        var parts = inner.Split(',').Select(p => p.Trim()).ToArray();

        if (parts.Length != 3)
            throw new FormatException("Input must contain exactly 3 parts: hotelId, date or date-range, roomType");

        string hotelId = parts[0];
        string datePart = parts[1];
        string roomType = parts[2];

        string start, end;
        if (datePart.Contains('-'))
        {
            var dr = datePart.Split('-');
            start = dr[0];
            end = dr[1];
        }
        else
        {
            start = datePart;
            end = datePart;
        }

        int availability = _getAvailabilityService.GetAvailability(hotelId, roomType, start, end);
        Console.WriteLine(availability);
    }
}

