using AgilionBackend.Models.Dtos;

namespace AgilionBackend.Services.Interfaces
{
    public interface IRoundService
    {
        Task<RoundResponse> StartRoundAsync(RoundCreateRequest request);
        Task<RoundResponse?> GetActiveRoundAsync(int roomCode);
        Task<RoundResponse?> RevealRoundAsync(int roomCode);
    }
}
