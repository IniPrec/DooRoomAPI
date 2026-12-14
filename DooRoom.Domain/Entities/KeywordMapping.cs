using DooRoom.Domain.Enums;

namespace DooRoom.Domain.Entities
{
    public class KeywordMapping
    {
        public Guid Id { get; set; }
        public string Keyword { get; set; } = string.Empty;
        public RoomType RoomType { get; set; }
    }
}
