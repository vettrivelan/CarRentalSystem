public class FeedbackDto
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public int UserId { get; set; }
    public int CarId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
}