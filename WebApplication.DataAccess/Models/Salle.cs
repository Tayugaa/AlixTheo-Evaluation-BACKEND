namespace WebApplication.DataAccess.Models;

public class Salle
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public int Capacite { get; set; }

    public List<Reservation> Reservations { get; set; } = new();
}