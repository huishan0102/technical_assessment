public class CreateBookingRequest
{
    public string GuestName {get; set;}=string.Empty;
    public int RoomID {get; set;}
    public DateTime checkInDate {get; set;}
    public DateTime checkOutDate {get; set;}
}