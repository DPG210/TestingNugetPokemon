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
        public async Task<IActionResult> Index(string name)
        {
            List<Pokemon> pokemons;

            // 1. Verificamos si el usuario escribió algo en el buscador
            if (!string.IsNullOrWhiteSpace(name))
            {
                // Traemos solo los filtrados
                pokemons = this.repo.SearchByName(name);
                ViewData["FiltroActual"] = name;
            }
            else
            {
                // Si no hay búsqueda, traemos todos
                pokemons = this.repo.GetPokemons();
                ViewData["FiltroActual"] = ""; // Limpiamos el texto
            }

            // 2. Enviamos la lista final a la vista
            return View(pokemons);
        }
    }
}
