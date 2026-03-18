using Microsoft.AspNetCore.Mvc;

using System.Threading.Tasks;
using PokeNugetDPG.Repositories;
using PokeNugetDPG.Models;

namespace PruebaPokemonXml.Controllers
{
    public class PokemonController : Controller
    {
        private RepositoryPokemon repo;
        public PokemonController(RepositoryPokemon repo)
        {
            this.repo = repo;
        }
        public async Task<IActionResult> Index(string? name)
        {
            var listaPokemones = this.repo.SearchByName(name);

          
            ViewData["FiltroActual"] = name;

            // 3. Enviamos la lista a la vista
            return View(listaPokemones);
        }
        
    }
}
