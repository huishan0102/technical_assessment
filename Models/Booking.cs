public class Booking
{
    public int Id {get; set;}
    public string GuestName {get; set;}=string.Empty;
    public int RoomID {get; set;}
    public DateTime CheckInDate {get; set;}
    public DateTime CheckOutDate {get; set;}

    // Room property might be null, even though RoomID exists
    public Room? Room {get; set;}
}