namespace AgilionBackend.Models.Dtos
{
    public class RoomResponse
    {
        public int Code { get; set; }              // 6-digit room code as int (e.g. 482019)
        public int OwnerId { get; set; }
        public string OwnerDisplayName { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }    // TTL (4 saat sonrası)
    }
}
