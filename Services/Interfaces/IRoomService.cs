using AgilionBackend.Models.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgilionBackend.Services.Interfaces
{
    public interface IRoomService
    {
        Task<RoomResponse> CreateRoomAsync(RoomCreateRequest request);
        Task<RoomResponse?> GetRoomByCodeAsync(int? code);
        Task<IEnumerable<RoomResponse>> GetAllRoomsAsync();
        Task<MessageResponse> DeleteRoomAsync(int? code);
    }
}
