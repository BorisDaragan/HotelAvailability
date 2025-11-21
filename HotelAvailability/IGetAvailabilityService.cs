namespace HotelAvailability
{
    public interface IGetAvailabilityService
    {
        int GetAvailability(string hotelId, string roomType, string from, string to);
    }
}
