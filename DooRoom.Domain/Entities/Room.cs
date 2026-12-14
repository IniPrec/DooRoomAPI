using DooRoom.Domain.Enums;

namespace DooRoom.Domain.Entities
{
    public class Room
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public RoomType RoomType { get; set; }
        public RoomStatus RoomStatus { get; set; }
        public DateTime? UnlockedAt { get; set; }

        public List<ToDoTask> Tasks { get; set; } = new List<ToDoTask>();
        public User User { get; set; } = null!;
    }
}
