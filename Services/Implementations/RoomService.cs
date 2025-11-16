using AgilionBackend.Data;
using AgilionBackend.Models;
using AgilionBackend.Models.Dtos;
using AgilionBackend.Models.Responses;
using AgilionBackend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgilionBackend.Services.Implementations
{
    public class RoomService : IRoomService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<RoomService> _logger;
        private static readonly Random _rng = new();

        public RoomService(AppDbContext context, ILogger<RoomService> logger)
        {
            _context = context;
            _logger = logger;
        }


        private async Task<int> GenerateUniqueRoomCodeAsync(int digits = 6)
        {
            var min = (int)Math.Pow(10, digits - 1);   // 100000
            var max = (int)Math.Pow(10, digits) - 1;   // 999999

            for (int attempt = 0; attempt < 10; attempt++)
            {
                var code = _rng.Next(min, max + 1);
                var exists = await _context.Rooms.AnyAsync(r => r.Code == code);
                if (!exists) return code;
            }

            return Math.Abs(Guid.NewGuid().GetHashCode()) % (max - min + 1) + min;
        }

        public async Task<RoomResponse> CreateRoomAsync(RoomCreateRequest request)
        {
            // Kullanıcı adı boş
            if (string.IsNullOrWhiteSpace(request.OwnerDisplayName))
                throw new BaseResponseException(109);
        
            // Kullanıcı adı uzunluğu 2-32 karakter
            if (request.OwnerDisplayName.Length < 2 || request.OwnerDisplayName.Length > 32)
                throw new BaseResponseException(110);
        
            if (!request.Pin.HasValue)
                throw new BaseResponseException(105);
            
            // PIN boş
            if (request.Pin == 0 )
                throw new BaseResponseException(105);
        
            // PIN 4 haneli değil
            if (request.Pin < 1000 || request.Pin > 9999)
                throw new BaseResponseException(106);
        
            // PIN 0 ile başlıyor
            if (request.Pin.ToString()!.StartsWith("0"))
                throw new BaseResponseException(107);
        
            // PIN sadece sayı değil (zaten int geldiği için ekstra kontrol gerekmez)
        
            var code = await GenerateUniqueRoomCodeAsync();
        
            var room = new Room
            {
                Code = code,
                ExpiresAt = DateTime.UtcNow.AddMinutes(3),
                PinHash = BCrypt.Net.BCrypt.HashPassword(request.Pin.ToString())
            };
        
            var owner = new Participant
            {
                DisplayName = request.OwnerDisplayName,
                RoomCode = code,
                Role = ParticipantRole.Owner
            };
        
            room.Participants.Add(owner);
            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();
        
            room.OwnerId = owner.Id;
            await _context.SaveChangesAsync();
        
            return new RoomResponse
            {
                Code = room.Code,
                OwnerId = owner.Id,
                OwnerDisplayName = owner.DisplayName,
                ExpiresAt = room.ExpiresAt
            };
        }

        public async Task<RoomResponse?> GetRoomByCodeAsync(int? code)
        {
        if (code == null || code == 0) 
            throw new BaseResponseException(102);

        var room = await _context.Rooms
            .Include(r => r.Participants)
            .FirstOrDefaultAsync(r => r.Code == code);

        if (room == null) 
            throw new BaseResponseException(101);


        var owner = room.Participants.FirstOrDefault(p => p.Role == ParticipantRole.Owner);

        return new RoomResponse
        {
            Code = room.Code,
            OwnerId = owner?.Id ?? 0,
            OwnerDisplayName = owner?.DisplayName ?? "",
            ExpiresAt = room.ExpiresAt
        };
        }

        public async Task<IEnumerable<RoomResponse>> GetAllRoomsAsync()
        {
            var rooms = await _context.Rooms
                .Include(r => r.Participants)
                .ToListAsync();

            return rooms.Select(room =>
            {
                var owner = room.Participants.FirstOrDefault(p => p.Role == ParticipantRole.Owner);
                return new RoomResponse
                {
                    Code = room.Code,
                    OwnerId = owner?.Id ?? 0,
                    OwnerDisplayName = owner?.DisplayName ?? "",
                    ExpiresAt = room.ExpiresAt
                };
            });
        }
    
        public async Task<MessageResponse> DeleteRoomAsync(int? code)
        {
            if (code == null) throw new BaseResponseException(102);

            var room = await _context.Rooms
                .Include(r => r.Participants)
                .FirstOrDefaultAsync(r => r.Code == code);

            if (room == null) throw new BaseResponseException(101);

            var returnMessage = new MessageResponse{
                Message = "Kullanıcı silme işlemi başarılı"
            };

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();
            return returnMessage;
        }

        
    }
}
