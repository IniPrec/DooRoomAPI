using DooRoom.Domain.Entities;
using DooRoom.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace DooRoom.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        DbSet<User> Users { get; set; }
        DbSet<Room> Rooms { get; set; }
        DbSet<Character> Characters { get; set; }
        DbSet<ToDoTask> Tasks { get; set; }
        DbSet<KeywordMapping> KeywordMappings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasOne<Character>("Character")
                .WithOne("User")
                .HasForeignKey<Character>("UserId")
                .IsRequired();

            modelBuilder.Entity<User>()
                .HasIndex(nameof(User.Email))
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(nameof(User.Username))
                .IsUnique();

            modelBuilder.Entity<User>()
                .Property(nameof(User.Role))
                .HasConversion<string>();

            modelBuilder.Entity<Room>()
                .HasOne<User>("User")
                .WithMany("Rooms")
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Room>()
                .HasIndex(nameof(Room.UserId), nameof(Room.RoomType))
                .IsUnique();

            modelBuilder.Entity<Room>()
                .Property(nameof(Room.RoomType))
                .HasConversion<string>();

            modelBuilder.Entity<Room>()
                .Property(nameof(Room.RoomStatus))
                .HasConversion<string>();

            modelBuilder.Entity<ToDoTask>()
                .HasOne<User>("User")
                .WithMany("Tasks")
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ToDoTask>()
                .HasOne<Room>("Room")
                .WithMany("Tasks")
                .HasForeignKey("RoomId")
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ToDoTask>()
                .HasIndex(nameof(ToDoTask.UserId), nameof(ToDoTask.Status));

            modelBuilder.Entity<ToDoTask>()
                .Property(nameof(ToDoTask.Status))
                .HasConversion<string>();

            modelBuilder.Entity<Character>()
                .HasOne<Room>("CurrentRoom")
                .WithMany()
                .HasForeignKey("CurrentRoomId")
                .OnDelete(DeleteBehavior.ClientSetNull);

            modelBuilder.Entity<KeywordMapping>()
                .HasIndex(nameof(KeywordMapping.Keyword))
                .IsUnique();

            modelBuilder.Entity<KeywordMapping>()
                .Property(nameof(KeywordMapping.RoomType))
                .HasConversion<string>();

            modelBuilder.Entity<KeywordMapping>()
                .HasData(new KeywordMapping { Id = Guid.Parse("1abd2d9e-3bef-4bda-8aec-c110a502c9c5"), Keyword = "study", RoomType = RoomType.Study },
                    new KeywordMapping { Id = Guid.Parse("b0c42f50-2c33-449b-9cfb-8793c36d4401"), Keyword = "edit", RoomType = RoomType.Creative },
                    new KeywordMapping { Id = Guid.Parse("d4d56d1a-28b3-4c5c-9413-b9f91d8357bc"), Keyword = "cook", RoomType = RoomType.Kitchen },
                    new KeywordMapping { Id = Guid.Parse("1cbb6977-2290-4f63-bf85-a9fc634c2e1a"), Keyword = "dishes", RoomType = RoomType.Kitchen },
                    new KeywordMapping { Id = Guid.Parse("633e4825-3007-4f2b-9e33-8ac04df13741"), Keyword = "laundry", RoomType = RoomType.Laundry },
                    new KeywordMapping { Id = Guid.Parse("2dd84b18-d7bf-4d65-a04d-754f06935b65"), Keyword = "clothes", RoomType = RoomType.Laundry },
                    new KeywordMapping { Id = Guid.Parse("dae1a6ec-748b-4bc7-a8ca-a267b9a07807"), Keyword = "iron", RoomType = RoomType.Laundry },
                    new KeywordMapping { Id = Guid.Parse("0edcc763-1034-49a2-9d08-e083468e24de"), Keyword = "bed", RoomType = RoomType.Bedroom },
                    new KeywordMapping { Id = Guid.Parse("cc8ccc47-ab5b-488c-968a-13d1f5d4c5ae"), Keyword = "sleep", RoomType = RoomType.Bedroom },
                    new KeywordMapping { Id = Guid.Parse("2d17543c-4e07-4689-9fe3-5bc48f214842"), Keyword = "tidy", RoomType = RoomType.Bedroom },
                    new KeywordMapping { Id = Guid.Parse("9ce8a251-e732-439b-a088-515a12ebdc9b"), Keyword = "wardrobe", RoomType = RoomType.Bedroom },
                    new KeywordMapping { Id = Guid.Parse("f5a47d5f-4344-4f5b-a1d8-aa26018ea1f1"), Keyword = "vacuum", RoomType = RoomType.LivingRoom },
                    new KeywordMapping { Id = Guid.Parse("27a0e590-be67-4887-bcc5-b2eae3369b7e"), Keyword = "clean", RoomType = RoomType.LivingRoom },
                    new KeywordMapping { Id = Guid.Parse("ef618119-997a-43b8-8c03-a54b6b3641f9"), Keyword = "sweep", RoomType = RoomType.LivingRoom },
                    new KeywordMapping { Id = Guid.Parse("771869c0-1ee3-417b-9673-a527572c725f"), Keyword = "dust", RoomType = RoomType.LivingRoom },
                    new KeywordMapping { Id = Guid.Parse("c990ebd6-d6ef-4006-b8a9-c7278e818f4b"), Keyword = "declutter", RoomType = RoomType.LivingRoom },
                    new KeywordMapping { Id = Guid.Parse("4ce74ab3-bc0f-41fa-ab7d-6a764ecb176a"), Keyword = "sofa", RoomType = RoomType.LivingRoom }
                    );
        }
    }
}