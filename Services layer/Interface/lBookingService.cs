public interface IBookingService
{
    Task<List<Booking>> GetAllBookingsAsync();
    Task<(bool Success, string Message)> CreateBookingAsync(CreateBookingRequest request);
}