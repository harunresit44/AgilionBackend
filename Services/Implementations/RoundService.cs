using AgilionBackend.Data;
using AgilionBackend.Models;
using AgilionBackend.Models.Dtos;
using AgilionBackend.Models.Responses;
using AgilionBackend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgilionBackend.Services.Implementations
{
    public class RoundService : IRoundService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<RoundService> _logger;

        public RoundService(AppDbContext context, ILogger<RoundService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ✅ Yeni round başlat
        public async Task<RoundResponse> StartRoundAsync(RoundCreateRequest request)
        {
            var room = await _context.Rooms
                .Include(r => r.Participants)
                .Include(r => r.Rounds)
                .FirstOrDefaultAsync(r => r.Code == request.RoomCode);

            if (room == null)
                throw new BaseResponseException(101);

            var owner = room.Participants.FirstOrDefault(p => p.Id == request.OwnerId && p.Role == ParticipantRole.Owner);
            if (owner == null)
                throw new BaseResponseException(114);

            var activeRound = room.Rounds.FirstOrDefault(r => r.Status == "open");
            if (activeRound != null)
                throw new BaseResponseException(115);

            var nextIndex = room.Rounds.Any() ? room.Rounds.Max(r => r.Index) + 1 : 1;

            var newRound = new Round
            {
                RoomCode = room.Code,
                Index = nextIndex,
                Status = "open"
            };

            _context.Rounds.Add(newRound);
            await _context.SaveChangesAsync();

            return new RoundResponse
            {
                Id = newRound.Id,
                RoomCode = newRound.RoomCode,
                Index = newRound.Index,
                Status = newRound.Status
            };
        }

        // ✅ Aktif round’u getir
        public async Task<RoundResponse?> GetActiveRoundAsync(int roomCode)
        {
            if (roomCode < 100000)
                throw new BaseResponseException(103);

            var round = await _context.Rounds
                .FirstOrDefaultAsync(r => r.RoomCode == roomCode && r.Status == "open");

            if (round == null) throw new BaseResponseException(116);

            return new RoundResponse
            {
                Id = round.Id,
                RoomCode = round.RoomCode,
                Index = round.Index,
                Status = round.Status
            };
        }

        // ✅ Round’u reveal et (görünür yap)
        public async Task<RoundResponse?> RevealRoundAsync(int roomCode)
        {
            if (roomCode < 100000)
                throw new BaseResponseException(103);

            var round = await _context.Rounds
                .Where(r => r.RoomCode == roomCode && r.Status == "open")
                .OrderByDescending(r => r.Index)
                .FirstOrDefaultAsync();

            if (round == null)
                throw new BaseResponseException(115);

            round.Status = "revealed";
            await _context.SaveChangesAsync();

            return new RoundResponse
            {
                Id = round.Id,
                RoomCode = round.RoomCode,
                Index = round.Index,
                Status = round.Status
            };
        }
    }
}
