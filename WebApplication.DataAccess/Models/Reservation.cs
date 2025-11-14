namespace WebApplication.DataAccess.Models;

public class Reservation
{
    public int Id { get; set; }

    public int SalleId { get; set; }
    public Salle? Salle { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public DateTime Debut { get; set; }
    public DateTime Fin { get; set; }
}