using AgilionBackend.Data;
using AgilionBackend.Models;
using AgilionBackend.Models.Dtos;
using AgilionBackend.Models.Responses;
using AgilionBackend.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AgilionBackend.Services.Implementations
{
    public class ParticipantService : IParticipantService
    {
        private readonly AppDbContext _context;

        public ParticipantService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ParticipantResponse> JoinRoomAsync(ParticipantCreateRequest request)
        {
            var room = await _context.Rooms
                .Include(r => r.Participants)
                .FirstOrDefaultAsync(r => r.Code == request.RoomCode);


            if (room == null) throw new BaseResponseException(101);

            if (string.IsNullOrWhiteSpace(request.DisplayName) || request.DisplayName.Length < 2)
                throw new BaseResponseException(110);

            bool isPasswordTrue = BCrypt.Net.BCrypt.Verify(request.Pin.ToString(), room!.PinHash);

            if (isPasswordTrue == false) throw new BaseResponseException(111);

            var participant = new Participant
            {
                DisplayName = request.DisplayName,
                RoomCode = room.Code,
                Role = ParticipantRole.Member
            };

            _context.Participants.Add(participant);
            await _context.SaveChangesAsync();

            return new ParticipantResponse
            {
                Id = participant.Id,
                RoomCode = participant.RoomCode,
                DisplayName = participant.DisplayName,
                Role = participant.Role
            };
        }

        public async Task<IEnumerable<ParticipantResponse>> GetParticipantsAsync(int roomCode)
        {
            if (roomCode < 100000)
                throw new BaseResponseException(103);

            var participants = await _context.Participants
                .Where(p => p.RoomCode == roomCode)
                .ToListAsync();

            if (participants.Count == 0)
                throw new BaseResponseException(112);

            return participants.Select(p => new ParticipantResponse
            {
                Id = p.Id,
                RoomCode = p.RoomCode,
                DisplayName = p.DisplayName,
                Role = p.Role
            });
        }

        public async Task<MessageResponse> RemoveParticipantAsync(int participantId)
        {
          
            var participant = await _context.Participants.FindAsync(participantId);
             
            if (participant == null)
                throw new BaseResponseException(113);

            var returnMessage = new MessageResponse{
                Message = "katılımcı başarıyla çıkarıldı"
            };

            _context.Participants.Remove(participant);
            await _context.SaveChangesAsync();
            return returnMessage;
        }
    }
}
