using HotelAvailability;
using HotelAvailability.Models;
using System.Text.Json;

public class Program
{
    static readonly string DefaultHotelsFile = "hotels.json";
    static readonly string DefaultBookingsFile = "bookings.json";


    public static void Main(string[] args)
    {
        string hotelsFile = GetArgValue(args, "--hotels");
        string bookingsFile = GetArgValue(args, "--bookings");


        if (String.IsNullOrEmpty(hotelsFile))
        {
            Console.WriteLine($"Using default hotels source {DefaultHotelsFile}");

            hotelsFile = DefaultHotelsFile;
        }

        if (String.IsNullOrEmpty(bookingsFile))
        {
            Console.WriteLine($"Using default bookings source {DefaultBookingsFile}");

            bookingsFile = DefaultBookingsFile;
        }

        var hotels = new List<Hotel>();
        var bookings = new List<Booking>();

        // Assume files are small, so no large file optimisations
        try
        {
            hotels = JsonSerializer.Deserialize<List<Hotel>>(File.ReadAllText(hotelsFile));

            if (hotels.Count == 0)
            {
                Console.WriteLine("Error: No hotels in the source");
                throw new ArgumentNullException("Error: No hotels in the source");
            }
        }
        catch (Exception ex) 
        {
            Console.WriteLine($"Error while reading hotelsFile:  {ex.Message}");
            throw;
        }

        try
        {
            bookings = JsonSerializer.Deserialize<List<Booking>>(File.ReadAllText(bookingsFile));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error while reading bookingsFile:  {ex.Message}");
            throw;
        }

        var getAvailabilityService = new GetAvailabilityService(hotels, bookings);

        var availabilityService = new AvailabilityInputService(getAvailabilityService);
        var searchService = new SearchInputService(getAvailabilityService);
    

        while (true)
        {
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("No input, exiting");
                break;
            }

            try
            { 
                if (searchService.CanHandle(input))
                {
                    searchService.Handle(input, hotels, bookings);
                }
                else if (availabilityService.CanHandle(input))
                {
                    availabilityService.Handle(input, hotels, bookings);
                }
                else { Console.WriteLine("Error: Check if input is valid, cannot handle"); }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while processing input{input}, error: {ex.Message}");
            }
        }
    }

    //TODO: Check
    static string GetArgValue(string[] args, string key)
    {
        int index = Array.IndexOf(args, key);
        return index >= 0 && index < args.Length - 1 ? args[index + 1] : null;
    }
}
