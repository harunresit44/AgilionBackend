using System.Collections.Generic;

namespace AgilionBackend.Models
{
    public class Round
    {
        public int Id { get; set; }
        public int RoomCode { get; set; } = 000000;
        public int Index { get; set; }
        public string Status { get; set; } = "open"; // open/revealed

        // Navigation
        public Room? Room { get; set; }
    }
}
