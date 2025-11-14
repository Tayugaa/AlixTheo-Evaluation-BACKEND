using WebApplication.DataAccess.Models;

namespace WebApplication.DataAccess.Interfaces;

public interface ISalleDataAccess
{
    Task<List<Salle>> GetAllSalles();
    Task<Salle?> GetSalleById(int id);
}