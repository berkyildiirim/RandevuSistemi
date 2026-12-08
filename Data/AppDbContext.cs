using Microsoft.EntityFrameworkCore;
using RandevuSistemi.Models;

namespace RandevuSistemi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Klinik> Klinikler => Set<Klinik>();
    public DbSet<CalismaSaati> CalismaSaatleri => Set<CalismaSaati>();
    public DbSet<Hizmet> Hizmetler => Set<Hizmet>();
    public DbSet<Randevu> Randevular => Set<Randevu>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Klinik e-postası benzersiz olmalı (giriş için kullanılacak).
        modelBuilder.Entity<Klinik>()
            .HasIndex(k => k.Email)
            .IsUnique();

        // Aynı klinikte aynı gün/saat aralığında çakışan randevu sorgularını
        // hızlandırmak için birleşik indeks.
        modelBuilder.Entity<Randevu>()
            .HasIndex(r => new { r.KlinikId, r.Tarih });
    }
}
