using Microsoft.EntityFrameworkCore;

public class BookingService : IBookingService
{
    private readonly AppDbContext _context;

    public BookingService(AppDbContext context)
    {
        _context=context;
    }

    public async Task<List<Booking>> GetAllBookingsAsync()
    {
        return await _context.Bookings.Include(b=>b.Room).ToListAsync();
    }

    public async Task<(bool Success, string Message)> CreateBookingAsync(CreateBookingRequest request)
    {
        var room = await _context.Rooms.FindAsync(request.RoomID);

        if (room==null)
        {
            return (false, "Room not found.");
        }

        if(room.IsAvailable==false)
        {
            return (false, "Room is not available.");
        }

        var booking = new Booking
        {
            GuestName=request.GuestName,
            RoomID=request.RoomID,
            CheckInDate=request.checkInDate,
            CheckOutDate=request.checkOutDate
        };

        room.IsAvailable = false;
        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        return(true, "Booking successful!");


    }
}