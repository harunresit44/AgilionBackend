namespace AgilionBackend.Models.Dtos
{
    public class ParticipantCreateRequest
    {
        public int RoomCode { get; set; }      // Katılınacak oda kodu
        public string DisplayName { get; set; } = string.Empty;
        public int Pin { get; set; } // Oda şifresi
    }


}
