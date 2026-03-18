using CartasPokemonPGL.Models;
using CartasPokemonPGL.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace MvcTestPokemons.Controllers
{
    public class PokemonController : Controller
    {
        private RepositoryPokemon repo;
        public PokemonController(RepositoryPokemon repo)
        {
            this.repo = repo;
        }
        public async Task<IActionResult> Index()
        {
            List<Carta> cartas = this.repo.GetCartasAsync();
            return View(cartas);
        }

        [HttpPost]
        public async Task<IActionResult> Index(string nombre)
        {
            List<Carta> cartas = this.repo.GetCartasByNameAsync(nombre);
            return View(cartas);
        }
    }
}
