using DTP_DataService.Data;
using DTP_DataService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DTP_DataService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LOBController : ControllerBase
    {

        private readonly AppDbContext _context;

        public LOBController(AppDbContext context)
        {
            _context = context;
        }


        private static readonly List<LOB> Lobs =
            [
                new LOB
        {
            Id = 1,
            Name = "Laptop"
        },
        new LOB
        {
            Id = 2,
            Name = "Keyboard"
        },
        new LOB
        {
            Id = 3,
            Name = "Mouse"
        }
            ];

        [HttpGet]
        public ActionResult<List<LOB>> GetLOBs()
        {
            return Ok(Lobs.OrderByDescending(x => x.Id).ToList());
        }

        //[HttpGet]
        //public async Task<IActionResult> GetLobs() => Ok(await _context.LOBs.ToListAsync());

    }
}
