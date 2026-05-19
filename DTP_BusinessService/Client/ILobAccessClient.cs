using DTP_BusinessService.Dtos;

namespace DTP_BusinessService.Client
{
    public interface ILobAccessClient
    {
        Task<List<LobDto>> GetLobsAsync();
    }
}
