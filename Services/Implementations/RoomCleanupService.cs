using AgilionBackend.Data;
using Microsoft.EntityFrameworkCore;

namespace AgilionBackend.Services.Implementations
{
    public class RoomCleanupService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public RoomCleanupService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                var expiredRooms = await context.Rooms
                    .Where(r => r.ExpiresAt <= DateTime.UtcNow)
                    .ToListAsync(stoppingToken);

                if (expiredRooms.Any())
                {
                    context.Rooms.RemoveRange(expiredRooms);
                    await context.SaveChangesAsync(stoppingToken);
                }

                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken); // 5 saniyede bir kontrol
            }
        }
    }
}
