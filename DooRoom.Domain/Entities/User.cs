using DooRoom.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace DooRoom.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public Role Role { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public List<Room> Rooms { get; set; } = new List<Room>();
        public List<ToDoTask> Tasks { get; set; } = new List<ToDoTask>();
        public Character? Character { get; set; }
    }
}
