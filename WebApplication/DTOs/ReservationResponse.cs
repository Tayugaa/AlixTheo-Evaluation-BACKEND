namespace WebApplication.DTOs;

public class ReservationResponse
{
    public int Id { get; set; }
    public int SalleId { get; set; }
    public int UserId { get; set; }
    public DateTime Debut { get; set; }
    public DateTime Fin { get; set; }
}