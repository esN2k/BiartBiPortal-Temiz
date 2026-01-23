using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BiartBiPortal.Migrations
{
    /// <inheritdoc />
    public partial class SeedVerileri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "rol-admin", "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa", "Admin", "ADMIN" },
                    { "rol-user", "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb", "User", "USER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "kullanici-admin", 0, "cccccccc-cccc-cccc-cccc-cccccccccccc", "admin@biart.test", true, false, null, "ADMIN@BIART.TEST", "ADMIN@BIART.TEST", "AQAAAAIAAYagAAAAELvJnwvpzV4jrwCneBl/w5UhiDf10EZ/hnrjsp6r8Xqz2tuhUCQXZlcatLZyp3Ll7Q==", null, false, "11111111-1111-1111-1111-111111111111", false, "admin@biart.test" },
                    { "kullanici-user", 0, "dddddddd-dddd-dddd-dddd-dddddddddddd", "kullanici@biart.test", true, false, null, "KULLANICI@BIART.TEST", "KULLANICI@BIART.TEST", "AQAAAAIAAYagAAAAEGhZWD2dU1zlWtlsCI1Gf+rCDDu+ADcQ2vWC3kejIoW2IuXhh1EUipqaIFBC6ecIaQ==", null, false, "22222222-2222-2222-2222-222222222222", false, "kullanici@biart.test" }
                });

            migrationBuilder.InsertData(
                table: "Kategoriler",
                columns: new[] { "Id", "Aciklama", "Ad", "OlusturmaTarihi" },
                values: new object[,]
                {
                    { 1, "Finansal analiz ve raporlar", "Finans Raporlari", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Satis performans raporlari", "Satis Analitigi", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Musteri davranis analizi", "Musteri Istatistikleri", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "rol-admin", "kullanici-admin" },
                    { "rol-user", "kullanici-user" }
                });

            migrationBuilder.InsertData(
                table: "Raporlar",
                columns: new[] { "Id", "Baslik", "GuncellemeTarihi", "Icerik", "OlusturanKullaniciId", "OlusturmaTarihi", "Ozet", "YayinTarihi", "Yayinlandi" },
                values: new object[,]
                {
                    { 1, "2025 Q1 Finans Ozeti", null, "Detayli finansal analiz icerigi. Gelir artis %15, maliyet optimizasyonu basarili. Kar marji hedeflenen seviyede.", "kullanici-admin", new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ilk ceyrek finansal sonuclari ve trend analizi", new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { 2, "Bolgesel Satis Performansi", null, "Bolgesel satis verileri. Istanbul %40, Ankara %35, Izmir %25 pazar payi. Yillik buyume orani %12.", "kullanici-admin", new DateTime(2026, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Istanbul, Ankara, Izmir satis karsilastirmasi", new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { 3, "Musteri Davranis Analizi", null, "Musteri segmentasyon analizi. 3 ana segment: Premium (%20), Standart (%50), Ekonomik (%30). Tekrar alim orani %65.", "kullanici-admin", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Alisveris aliskanliklari ve segmentasyon", new DateTime(2026, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { 4, "Yillik Gelir Projeksiyonu", null, "Gelir tahmin modeli. Konservatif senaryo %12, optimistik senaryo %20 buyume. Henuz yonetim onayi bekleniyor.", "kullanici-admin", new DateTime(2026, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "2026 gelir tahminleri - henuz onaylanmadi", null, false }
                });

            migrationBuilder.InsertData(
                table: "RaporKategorileri",
                columns: new[] { "KategoriId", "RaporId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 2 },
                    { 2, 3 },
                    { 3, 3 },
                    { 1, 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "rol-admin", "kullanici-admin" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "rol-user", "kullanici-user" });

            migrationBuilder.DeleteData(
                table: "RaporKategorileri",
                keyColumns: new[] { "KategoriId", "RaporId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "RaporKategorileri",
                keyColumns: new[] { "KategoriId", "RaporId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "RaporKategorileri",
                keyColumns: new[] { "KategoriId", "RaporId" },
                keyValues: new object[] { 2, 3 });

            migrationBuilder.DeleteData(
                table: "RaporKategorileri",
                keyColumns: new[] { "KategoriId", "RaporId" },
                keyValues: new object[] { 3, 3 });

            migrationBuilder.DeleteData(
                table: "RaporKategorileri",
                keyColumns: new[] { "KategoriId", "RaporId" },
                keyValues: new object[] { 1, 4 });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "rol-admin");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "rol-user");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "kullanici-user");

            migrationBuilder.DeleteData(
                table: "Kategoriler",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Kategoriler",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Kategoriler",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Raporlar",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Raporlar",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Raporlar",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Raporlar",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "kullanici-admin");
        }
    }
}
