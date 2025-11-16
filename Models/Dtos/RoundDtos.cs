namespace AgilionBackend.Models.Dtos
{
    public class RoundCreateRequest
    {
        public int RoomCode { get; set; }
        public int OwnerId { get; set; } // sadece oda sahibi başlatabilir
    }

    public class RoundResponse
    {
        public int Id { get; set; }
        public int RoomCode { get; set; }
        public int Index { get; set; }
        public string Status { get; set; } = "open";
    }
}
