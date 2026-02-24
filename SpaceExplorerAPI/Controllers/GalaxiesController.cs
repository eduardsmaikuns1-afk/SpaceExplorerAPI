using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpaceExplorerAPI.Models;

namespace SpaceExplorerAPI.Controllers
{
    [Authorize] 
    [Route("api/[controller]")]
    [ApiController]
    public class GalaxiesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GalaxiesController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Iegūst visas galaktikas
        /// </summary>
        [HttpGet]
        public IActionResult GetGalaxies()
        {
            var galaxies = _context.Galaxies.Include(g => g.Planets).ToList();
            return Ok(galaxies);
        }

        /// <summary>
        /// Pievieno jaunu galaktiku
        /// </summary>
        [HttpPost]
        public IActionResult AddGalaxy(Galaxy galaxy)
        {
            _context.Galaxies.Add(galaxy);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetGalaxies), new { id = galaxy.Id }, galaxy);
        }
    }
}