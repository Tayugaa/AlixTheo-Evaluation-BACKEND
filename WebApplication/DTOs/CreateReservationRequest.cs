namespace WebApplication.DTOs;

public class CreateReservationRequest
{
    public int SalleId { get; set; }
    public int UserId { get; set; }
    public DateTime Debut { get; set; }
    public DateTime Fin { get; set; }
}