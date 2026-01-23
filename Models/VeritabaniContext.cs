using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BiartBiPortal.Models
{
    public class VeritabaniContext : IdentityDbContext
    {
        public VeritabaniContext(DbContextOptions<VeritabaniContext> options)
            : base(options)
        {
        }

        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Rapor> Raporlar { get; set; }
        public DbSet<RaporKategori> RaporKategorileri { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // rapor kategori iliski
            builder.Entity<RaporKategori>()
                .HasKey(rk => new { rk.RaporId, rk.KategoriId });

            builder.Entity<RaporKategori>()
                .HasOne(rk => rk.Rapor)
                .WithMany(r => r.RaporKategorileri)
                .HasForeignKey(rk => rk.RaporId);

            builder.Entity<RaporKategori>()
                .HasOne(rk => rk.Kategori)
                .WithMany(k => k.RaporKategorileri)
                .HasForeignKey(rk => rk.KategoriId);

            // rapor olusturan kullanici iliski
            builder.Entity<Rapor>()
                .HasOne(r => r.OlusturanKullanici)
                .WithMany()
                .HasForeignKey(r => r.OlusturanKullaniciId)
                .OnDelete(DeleteBehavior.SetNull);

            // roller seed
            builder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = "rol-admin",
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    ConcurrencyStamp = "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"
                },
                new IdentityRole
                {
                    Id = "rol-user",
                    Name = "User",
                    NormalizedName = "USER",
                    ConcurrencyStamp = "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"
                }
            );

            // kullanicilar seed
            var adminUser = new IdentityUser
            {
                Id = "kullanici-admin",
                UserName = "admin@biart.test",
                NormalizedUserName = "ADMIN@BIART.TEST",
                Email = "admin@biart.test",
                NormalizedEmail = "ADMIN@BIART.TEST",
                EmailConfirmed = true,
                ConcurrencyStamp = "cccccccc-cccc-cccc-cccc-cccccccccccc",
                SecurityStamp = "11111111-1111-1111-1111-111111111111",
                PasswordHash = "AQAAAAIAAYagAAAAELvJnwvpzV4jrwCneBl/w5UhiDf10EZ/hnrjsp6r8Xqz2tuhUCQXZlcatLZyp3Ll7Q=="
            };

            var normalUser = new IdentityUser
            {
                Id = "kullanici-user",
                UserName = "kullanici@biart.test",
                NormalizedUserName = "KULLANICI@BIART.TEST",
                Email = "kullanici@biart.test",
                NormalizedEmail = "KULLANICI@BIART.TEST",
                EmailConfirmed = true,
                ConcurrencyStamp = "dddddddd-dddd-dddd-dddd-dddddddddddd",
                SecurityStamp = "22222222-2222-2222-2222-222222222222",
                PasswordHash = "AQAAAAIAAYagAAAAEGhZWD2dU1zlWtlsCI1Gf+rCDDu+ADcQ2vWC3kejIoW2IuXhh1EUipqaIFBC6ecIaQ=="
            };

            builder.Entity<IdentityUser>().HasData(adminUser, normalUser);

            // rol atama seed
            builder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string>
                {
                    UserId = "kullanici-admin",
                    RoleId = "rol-admin"
                },
                new IdentityUserRole<string>
                {
                    UserId = "kullanici-user",
                    RoleId = "rol-user"
                }
            );

            // kategoriler seed
            builder.Entity<Kategori>().HasData(
                new Kategori
                {
                    Id = 1,
                    Ad = "Finans Raporlari",
                    Aciklama = "Finansal analiz ve raporlar",
                    OlusturmaTarihi = new DateTime(2025, 1, 1)
                },
                new Kategori
                {
                    Id = 2,
                    Ad = "Satis Analitigi",
                    Aciklama = "Satis performans raporlari",
                    OlusturmaTarihi = new DateTime(2025, 1, 1)
                },
                new Kategori
                {
                    Id = 3,
                    Ad = "Musteri Istatistikleri",
                    Aciklama = "Musteri davranis analizi",
                    OlusturmaTarihi = new DateTime(2025, 1, 1)
                }
            );

            // raporlar seed
            builder.Entity<Rapor>().HasData(
                new Rapor
                {
                    Id = 1,
                    Baslik = "2025 Q1 Finans Ozeti",
                    Ozet = "Ilk ceyrek finansal sonuclari ve trend analizi",
                    Icerik = "Detayli finansal analiz icerigi. Gelir artis %15, maliyet optimizasyonu basarili. Kar marji hedeflenen seviyede.",
                    Yayinlandi = true,
                    YayinTarihi = new DateTime(2026, 1, 10),
                    OlusturmaTarihi = new DateTime(2026, 1, 5),
                    OlusturanKullaniciId = "kullanici-admin"
                },
                new Rapor
                {
                    Id = 2,
                    Baslik = "Bolgesel Satis Performansi",
                    Ozet = "Istanbul, Ankara, Izmir satis karsilastirmasi",
                    Icerik = "Bolgesel satis verileri. Istanbul %40, Ankara %35, Izmir %25 pazar payi. Yillik buyume orani %12.",
                    Yayinlandi = true,
                    YayinTarihi = new DateTime(2026, 1, 15),
                    OlusturmaTarihi = new DateTime(2026, 1, 12),
                    OlusturanKullaniciId = "kullanici-admin"
                },
                new Rapor
                {
                    Id = 3,
                    Baslik = "Musteri Davranis Analizi",
                    Ozet = "Alisveris aliskanliklari ve segmentasyon",
                    Icerik = "Musteri segmentasyon analizi. 3 ana segment: Premium (%20), Standart (%50), Ekonomik (%30). Tekrar alim orani %65.",
                    Yayinlandi = true,
                    YayinTarihi = new DateTime(2026, 1, 17),
                    OlusturmaTarihi = new DateTime(2026, 1, 14),
                    OlusturanKullaniciId = "kullanici-admin"
                },
                new Rapor
                {
                    Id = 4,
                    Baslik = "Yillik Gelir Projeksiyonu",
                    Ozet = "2026 gelir tahminleri - henuz onaylanmadi",
                    Icerik = "Gelir tahmin modeli. Konservatif senaryo %12, optimistik senaryo %20 buyume. Henuz yonetim onayi bekleniyor.",
                    Yayinlandi = false,
                    YayinTarihi = null,
                    OlusturmaTarihi = new DateTime(2026, 1, 16),
                    OlusturanKullaniciId = "kullanici-admin"
                }
            );

            // rapor kategori seed
            builder.Entity<RaporKategori>().HasData(
                new RaporKategori { RaporId = 1, KategoriId = 1 },
                new RaporKategori { RaporId = 2, KategoriId = 2 },
                new RaporKategori { RaporId = 3, KategoriId = 2 },
                new RaporKategori { RaporId = 3, KategoriId = 3 },
                new RaporKategori { RaporId = 4, KategoriId = 1 }
            );

            // sqlite text tipi
            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(string) && property.GetMaxLength() == null)
                    {
                        property.SetColumnType("TEXT");
                    }
                }
            }
        }
    }
}
