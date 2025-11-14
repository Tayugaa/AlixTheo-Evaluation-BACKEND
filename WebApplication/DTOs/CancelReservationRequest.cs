namespace WebApplication.DTOs;

public class CancelReservationRequest
{
    public int ReservationId { get; set; }
    public int UserId { get; set; }
}