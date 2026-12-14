namespace DooRoom.Domain.Entities
{
    public class Character
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public int Level { get; set; }
        public int CurrentStreak { get; set; }
        public int LongestStreak { get; set; }
        public DateTime? LastCompletedDate { get; set; }
        public Guid? CurrentRoomId { get; set; }

        public User User { get; set; } = null!;
        public Room? CurrentRoom { get; set; }
    }
}
