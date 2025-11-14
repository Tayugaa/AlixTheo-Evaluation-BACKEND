using WebApplication.DataAccess.Models;

namespace WebApplication.DataAccess.Interfaces;

public interface IReservationDataAccess
{
    Task<Reservation> CreateReservation(Reservation reservation);
    Task<List<Reservation>> GetReservationsByUser(int userId);
    Task<bool> CancelReservation(int reservationId, int userId);
}