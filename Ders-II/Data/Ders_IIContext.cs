using Microsoft.EntityFrameworkCore;
using Ders_II.Models;

namespace Ders_II.Data
{
    public class Ders_IIContext : DbContext
    {
        public Ders_IIContext(DbContextOptions<Ders_IIContext> options)
            : base(options)
        {
        }

        public DbSet<Kahve> Kahve { get; set; } = default!;
        public DbSet<Icecek> Icecek { get; set; } = default!;
        public DbSet<Tatli> Tatli { get; set; } = default!;
        public DbSet<KahveKategori> KahveKategori { get; set; } = default!;
        public DbSet<IcecekKategori> IcecekKategori { get; set; } = default!;
        public DbSet<TatliKategori> TatliKategori { get; set; } = default!;
        public DbSet<Ders_II.Models.Siparis> Siparis { get; set; } = default!;
        public DbSet<Ders_II.Models.SiparisDetay> SiparisDetay { get; set; } = default!;
        public DbSet<Ders_II.Models.Kullanici> Kullanici { get; set; } = default!;
        public DbSet<Ders_II.Models.Ayar> Ayar { get; set; } = default!;
    }
}
