using System.ComponentModel.DataAnnotations;


namespace AgilionBackend.Models
{
    public class Room
    {
        [Key] // Bu alan PK olacak
        public int Code { get; set; }  // 6 haneli oda kodu, primary key

        public int OwnerId { get; set; } // navigation için owner participant Id
        public DateTime ExpiresAt { get; set; }
        public string PinHash { get; set; } = string.Empty;

        // Navigation
        public List<Participant> Participants { get; set; } = new();
        public List<Round> Rounds { get; set; } = new();
    }
}
