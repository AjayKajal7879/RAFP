using DTP_BusinessService.Client;
using DTP_BusinessService.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace DTP_BusinessService.Controllers
{
    [ApiController]
    [Route("api/business/lobs")]
    public class LobsController : Controller
    {
        private readonly ILobAccessClient _lobAccessClient;
        public LobsController(ILobAccessClient lobAccessClient)
        {
            _lobAccessClient = lobAccessClient;
        }

        [HttpGet]
        public async Task<ActionResult<List<LobDto>>> GetLobs()
        {
            var lobs = await _lobAccessClient.GetLobsAsync();

            return Ok(new
            {
                Source = "Business.Api",
                Count = lobs.Count,
                Items = lobs
            });
        }

    }
}
