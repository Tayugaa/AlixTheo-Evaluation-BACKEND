using Microsoft.EntityFrameworkCore;
using WebApplication.DataAccess.Interfaces;
using WebApplication.DataAccess.Models;

namespace WebApplication.DataAccess;

public class ReservationsDataAccess : IUserDataAccess, ISalleDataAccess, IReservationDataAccess
{
    private readonly ReservationsDbContext _context;

    public ReservationsDataAccess(ReservationsDbContext context)
    {
        _context = context;
    }

    public Task<User?> GetUserByName(string name)
    {
        return _context.Users.FirstOrDefaultAsync(x => x.Nom == name);
    }

    public Task<User?> GetUserById(int id)
    {
        return _context.Users.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<User> CreateUser(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public Task<List<Salle>> GetAllSalles()
    {
        return _context.Salles.ToListAsync();
    }

    public Task<Salle?> GetSalleById(int id)
    {
        return _context.Salles.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Reservation> CreateReservation(Reservation reservation)
    {
        _context.Reservations.Add(reservation);
        await _context.SaveChangesAsync();
        return reservation;
    }

    public Task<List<Reservation>> GetReservationsByUser(int userId)
    {
        return _context.Reservations
            .Where(x => x.UserId == userId)
            .ToListAsync();
    }

    public async Task<bool> CancelReservation(int reservationId, int userId)
    {
        var res = await _context.Reservations
            .FirstOrDefaultAsync(x => x.Id == reservationId && x.UserId == userId);

        if (res == null)
            return false;

        _context.Reservations.Remove(res);
        await _context.SaveChangesAsync();
        return true;
    }
}