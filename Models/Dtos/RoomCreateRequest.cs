namespace AgilionBackend.Models.Dtos
{
    public class RoomCreateRequest
    {
        public string OwnerDisplayName { get; set; } = string.Empty;
        public int? Pin { get; set; } = 1000;// plain 4-digit from client
    }
}
