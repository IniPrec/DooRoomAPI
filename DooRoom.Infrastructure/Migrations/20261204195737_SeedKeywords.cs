using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DooRoom.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedKeywords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "KeywordMappings",
                columns: new[] { "Id", "Keyword", "RoomType" },
                values: new object[,]
                {
                    { new Guid("0edcc763-1034-49a2-9d08-e083468e24de"), "bed", "Bedroom" },
                    { new Guid("1abd2d9e-3bef-4bda-8aec-c110a502c9c5"), "study", "Study" },
                    { new Guid("1cbb6977-2290-4f63-bf85-a9fc634c2e1a"), "dishes", "Kitchen" },
                    { new Guid("27a0e590-be67-4887-bcc5-b2eae3369b7e"), "clean", "LivingRoom" },
                    { new Guid("2d17543c-4e07-4689-9fe3-5bc48f214842"), "tidy", "Bedroom" },
                    { new Guid("2dd84b18-d7bf-4d65-a04d-754f06935b65"), "clothes", "Laundry" },
                    { new Guid("4ce74ab3-bc0f-41fa-ab7d-6a764ecb176a"), "sofa", "LivingRoom" },
                    { new Guid("633e4825-3007-4f2b-9e33-8ac04df13741"), "laundry", "Laundry" },
                    { new Guid("771869c0-1ee3-417b-9673-a527572c725f"), "dust", "LivingRoom" },
                    { new Guid("9ce8a251-e732-439b-a088-515a12ebdc9b"), "wardrobe", "Bedroom" },
                    { new Guid("b0c42f50-2c33-449b-9cfb-8793c36d4401"), "edit", "Creative" },
                    { new Guid("c990ebd6-d6ef-4006-b8a9-c7278e818f4b"), "declutter", "LivingRoom" },
                    { new Guid("cc8ccc47-ab5b-488c-968a-13d1f5d4c5ae"), "sleep", "Bedroom" },
                    { new Guid("d4d56d1a-28b3-4c5c-9413-b9f91d8357bc"), "cook", "Kitchen" },
                    { new Guid("dae1a6ec-748b-4bc7-a8ca-a267b9a07807"), "iron", "Laundry" },
                    { new Guid("ef618119-997a-43b8-8c03-a54b6b3641f9"), "sweep", "LivingRoom" },
                    { new Guid("f5a47d5f-4344-4f5b-a1d8-aa26018ea1f1"), "vacuum", "LivingRoom" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "KeywordMappings",
                keyColumn: "Id",
                keyValue: new Guid("0edcc763-1034-49a2-9d08-e083468e24de"));

            migrationBuilder.DeleteData(
                table: "KeywordMappings",
                keyColumn: "Id",
                keyValue: new Guid("1abd2d9e-3bef-4bda-8aec-c110a502c9c5"));

            migrationBuilder.DeleteData(
                table: "KeywordMappings",
                keyColumn: "Id",
                keyValue: new Guid("1cbb6977-2290-4f63-bf85-a9fc634c2e1a"));

            migrationBuilder.DeleteData(
                table: "KeywordMappings",
                keyColumn: "Id",
                keyValue: new Guid("27a0e590-be67-4887-bcc5-b2eae3369b7e"));

            migrationBuilder.DeleteData(
                table: "KeywordMappings",
                keyColumn: "Id",
                keyValue: new Guid("2d17543c-4e07-4689-9fe3-5bc48f214842"));

            migrationBuilder.DeleteData(
                table: "KeywordMappings",
                keyColumn: "Id",
                keyValue: new Guid("2dd84b18-d7bf-4d65-a04d-754f06935b65"));

            migrationBuilder.DeleteData(
                table: "KeywordMappings",
                keyColumn: "Id",
                keyValue: new Guid("4ce74ab3-bc0f-41fa-ab7d-6a764ecb176a"));

            migrationBuilder.DeleteData(
                table: "KeywordMappings",
                keyColumn: "Id",
                keyValue: new Guid("633e4825-3007-4f2b-9e33-8ac04df13741"));

            migrationBuilder.DeleteData(
                table: "KeywordMappings",
                keyColumn: "Id",
                keyValue: new Guid("771869c0-1ee3-417b-9673-a527572c725f"));

            migrationBuilder.DeleteData(
                table: "KeywordMappings",
                keyColumn: "Id",
                keyValue: new Guid("9ce8a251-e732-439b-a088-515a12ebdc9b"));

            migrationBuilder.DeleteData(
                table: "KeywordMappings",
                keyColumn: "Id",
                keyValue: new Guid("b0c42f50-2c33-449b-9cfb-8793c36d4401"));

            migrationBuilder.DeleteData(
                table: "KeywordMappings",
                keyColumn: "Id",
                keyValue: new Guid("c990ebd6-d6ef-4006-b8a9-c7278e818f4b"));

            migrationBuilder.DeleteData(
                table: "KeywordMappings",
                keyColumn: "Id",
                keyValue: new Guid("cc8ccc47-ab5b-488c-968a-13d1f5d4c5ae"));

            migrationBuilder.DeleteData(
                table: "KeywordMappings",
                keyColumn: "Id",
                keyValue: new Guid("d4d56d1a-28b3-4c5c-9413-b9f91d8357bc"));

            migrationBuilder.DeleteData(
                table: "KeywordMappings",
                keyColumn: "Id",
                keyValue: new Guid("dae1a6ec-748b-4bc7-a8ca-a267b9a07807"));

            migrationBuilder.DeleteData(
                table: "KeywordMappings",
                keyColumn: "Id",
                keyValue: new Guid("ef618119-997a-43b8-8c03-a54b6b3641f9"));

            migrationBuilder.DeleteData(
                table: "KeywordMappings",
                keyColumn: "Id",
                keyValue: new Guid("f5a47d5f-4344-4f5b-a1d8-aa26018ea1f1"));
        }
    }
}
