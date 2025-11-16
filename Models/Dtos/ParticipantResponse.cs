namespace AgilionBackend.Models.Dtos
{   
    public class ParticipantResponse
    {
        public int Id { get; set; }
        public int RoomCode { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public ParticipantRole Role { get; set; } = ParticipantRole.Member;
    }

}