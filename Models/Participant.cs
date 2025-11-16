namespace AgilionBackend.Models
{
    public class Participant
    {
        public int Id { get; set; }  // Bu sadece katılımcının kendi ID'si
        public int RoomCode { get; set; } // FK olarak Room.Code kullanacak
        public string DisplayName { get; set; } = string.Empty;
        public ParticipantRole Role { get; set; } = ParticipantRole.Member;

        public string? SelectedCard { get; set; } // EKLENEN ALAN


        // Navigation
        public Room? Room { get; set; }
    }
}
