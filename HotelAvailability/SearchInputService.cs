using HotelAvailability;
using HotelAvailability.Models;

public class SearchInputService : IInputService
{
    private IGetAvailabilityService _getAvailabilityService;

    public SearchInputService(IGetAvailabilityService getAvailabilityService)
    {
        _getAvailabilityService = getAvailabilityService;
    }

    public bool CanHandle(string input) => input.StartsWith("Search");

    public void Handle(string input, List<Hotel> hotels, List<Booking> bookings)
    {

        // Format: Search(H1, 365, SGL)
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentNullException(nameof(input), "Input cannot be null or empty.");

        int openParen = input.IndexOf('(');
        int closeParen = input.IndexOf(')');

        if (openParen < 0 || closeParen < 0 || closeParen <= openParen)
            throw new FormatException("Input must be in the format: Search(hotelId, days, roomType)");

        string inner = input.Substring(openParen + 1, closeParen - openParen - 1);
        var parts = inner.Split(',').Select(p => p.Trim()).ToArray();

        if (parts.Length != 3)
            throw new FormatException("Input must contain exactly 3 parts: hotelId, days, roomType");

        string hotelId = parts[0];
        string daysStr = parts[1];
        string roomType = parts[2];

        if (string.IsNullOrWhiteSpace(hotelId))
            throw new ArgumentException("Hotel ID cannot be empty.");
        if (string.IsNullOrWhiteSpace(daysStr))
            throw new ArgumentException("Days cannot be empty.");
        if (string.IsNullOrWhiteSpace(roomType))
            throw new ArgumentException("Room type cannot be empty.");

        if (!int.TryParse(daysStr, out int days) || days < 0)
            throw new FormatException("Days must be a non-negative integer.");


        DateTime today = DateTime.Today;
        List<string> results = new List<string>();

        DateTime windowStart = today;
        DateTime windowEnd = today.AddDays(days);

        DateTime current = windowStart;
        while (current <= windowEnd)
        {
            int availability = _getAvailabilityService.GetAvailability(hotelId, roomType, current.ToString("yyyyMMdd"), current.ToString("yyyyMMdd"));
            if (availability > 0)
            {
                DateTime rangeStart = current;
                DateTime rangeEnd = current;

                while (rangeEnd <= windowEnd)
                {
                    int nextAvail = _getAvailabilityService.GetAvailability(hotelId, roomType, rangeEnd.ToString("yyyyMMdd"), rangeEnd.ToString("yyyyMMdd"));
                    if (nextAvail <= 0) break;
                    rangeEnd = rangeEnd.AddDays(1);
                }

                results.Add($"({rangeStart:yyyyMMdd}-{rangeEnd.AddDays(-1):yyyyMMdd}, {availability})");
                current = rangeEnd;
            }
            else
            {
                current = current.AddDays(1);
            }
        }

        Console.WriteLine(results.Count > 0 ? string.Join(", ", results) : "");
    }
}

