using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Blazer_Prüfung.Models;

public partial class MyDbContext : DbContext
{
    public MyDbContext()
    {
    }

    public MyDbContext(DbContextOptions<MyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Klasse> Klasses { get; set; }

    public virtual DbSet<Lehrer> Lehrers { get; set; }

    public virtual DbSet<Schulzimmer> Schulzimmers { get; set; }

    public virtual DbSet<Stundenplaneintrag> Stundenplaneintrags { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=BZT_StundenplanDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Klasse>(entity =>
        {
            entity.ToTable("Klasse");

            entity.HasIndex(e => e.Bezeichnung, "UQ_Klasse_Bezeichnung").IsUnique();

            entity.Property(e => e.Bezeichnung).HasMaxLength(20);
        });

        modelBuilder.Entity<Lehrer>(entity =>
        {
            entity.ToTable("Lehrer");

            entity.Property(e => e.Nachname).HasMaxLength(50);
            entity.Property(e => e.Vorname).HasMaxLength(50);
        });

        modelBuilder.Entity<Schulzimmer>(entity =>
        {
            entity.ToTable("Schulzimmer");

            entity.HasIndex(e => e.Bezeichnung, "UQ_Schulzimmer_Bezeichnung").IsUnique();

            entity.Property(e => e.Bezeichnung).HasMaxLength(20);
        });

        modelBuilder.Entity<Stundenplaneintrag>(entity =>
        {
            entity.ToTable("Stundenplaneintrag");

            entity.HasIndex(e => new { e.Datum, e.Uhrzeit }, "IX_Stundenplaneintrag_DatumUhrzeit");

            entity.HasIndex(e => e.KlasseId, "IX_Stundenplaneintrag_KlasseId");

            entity.HasIndex(e => e.LehrerId, "IX_Stundenplaneintrag_LehrerId");

            entity.HasIndex(e => e.SchulzimmerId, "IX_Stundenplaneintrag_SchulzimmerId");

            entity.Property(e => e.Aufgabenstellung).HasMaxLength(500);
            entity.Property(e => e.Uhrzeit).HasPrecision(0);

            entity.HasOne(d => d.Klasse).WithMany(p => p.Stundenplaneintrags)
                .HasForeignKey(d => d.KlasseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Stundenplaneintrag_Klasse");

            entity.HasOne(d => d.Lehrer).WithMany(p => p.Stundenplaneintrags)
                .HasForeignKey(d => d.LehrerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Stundenplaneintrag_Lehrer");

            entity.HasOne(d => d.Schulzimmer).WithMany(p => p.Stundenplaneintrags)
                .HasForeignKey(d => d.SchulzimmerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Stundenplaneintrag_Schulzimmer");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
