using AgilionBackend.Models;
using AgilionBackend.Models.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgilionBackend.Services.Interfaces
{
    public interface IParticipantService
    {
        Task<ParticipantResponse> JoinRoomAsync(ParticipantCreateRequest request);
        Task<IEnumerable<ParticipantResponse>> GetParticipantsAsync(int roomCode);
        Task<MessageResponse> RemoveParticipantAsync(int participantId);
    }
}
