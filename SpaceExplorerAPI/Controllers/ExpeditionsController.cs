using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpaceExplorerAPI.Models;

namespace SpaceExplorerAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ExpeditionsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ExpeditionsController(AppDbContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public IActionResult GetExpeditions()
        {
            
            var expeditions = _context.Expeditions.Include(e => e.Planet).ToList();
            return Ok(expeditions);
        }

        
        [HttpPost]
        public IActionResult StartExpedition(Expedition expedition)
        {
            var planetExists = _context.Planets.Any(p => p.Id == expedition.PlanetId);
            if (!planetExists) return BadRequest("Planēta nav atrasta!");

            _context.Expeditions.Add(expedition);
            _context.SaveChanges();
            return Ok(expedition);
        }
    }
}