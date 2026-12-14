using DooRoom.Domain.Enums;

namespace DooRoom.Domain.Entities
{
    public class ToDoTask
    {
        public Guid Id { get; set; }
        public Guid RoomId { get; set; }
        public Guid UserId { get; set; }
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public ToDoTaskStatus Status { get; set; }
        public DateTime? CompletedAt { get; set; }

        public User User { get; set; } = null!;
        public Room Room { get; set; } = null!;
    }
}
