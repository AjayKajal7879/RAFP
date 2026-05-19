using DTP_BusinessService.Dtos;

namespace DTP_BusinessService.Client
{
    public class LobAccessClient : ILobAccessClient
    {


        private readonly HttpClient _httpClient;

        public LobAccessClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<LobDto>> GetLobsAsync()
        {
            var lobs = await _httpClient.GetFromJsonAsync<List<LobDto>>("/api/LOB");

            return lobs ?? [];
        }
    }
}
