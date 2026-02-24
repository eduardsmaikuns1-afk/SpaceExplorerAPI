using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpaceExplorerAPI.Models;

namespace SpaceExplorerAPI.Controllers
{
    [Authorize] 
    [Route("api/[controller]")]
    [ApiController]
    public class PlanetsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PlanetsController(AppDbContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public IActionResult GetAllPlanets()
        {
            // Iekļaujam informāciju par galaktiku, kurai planēta pieder
            var planets = _context.Planets.ToList();
            return Ok(planets);
        }

        // POST: api/planets
        [HttpPost]
        public IActionResult CreatePlanet(Planet planet)
        {
            
            var galaxyExists = _context.Galaxies.Any(g => g.Id == planet.GalaxyId);
            if (!galaxyExists) return BadRequest("Norādītā galaktika neeksistē!");

            _context.Planets.Add(planet);
            _context.SaveChanges();
            return Ok(planet);
        }
    }
}