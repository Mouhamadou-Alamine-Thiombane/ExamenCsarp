
using WebApplication1.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InscriptionApp.Services
{
    public interface IInscriptionService
    {
        Task<Inscription> CreerInscription(Inscription inscription);
        Task<List<Inscription>> GetInscriptionsByClasse(string classeCode);
        Task InitialiserDonnees();
    }
}