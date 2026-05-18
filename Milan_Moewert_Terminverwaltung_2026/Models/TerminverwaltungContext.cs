using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace Milan_Moewert_Terminverwaltung_2026.Models;

public partial class TerminverwaltungContext : DbContext
{
    public TerminverwaltungContext()
    {
    }

    public TerminverwaltungContext(DbContextOptions<TerminverwaltungContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Abteilung> Abteilungs { get; set; }

    public virtual DbSet<Besprechung> Besprechungs { get; set; }

    public virtual DbSet<Mitarbeiter> Mitarbeiters { get; set; }

    public virtual DbSet<Standort> Standorts { get; set; }

    public virtual DbSet<Termine> Termines { get; set; }

    public virtual DbSet<Unternehman> Unternehmen { get; set; }

    public virtual DbSet<Urlaub> Urlaubs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;port=3306;database=terminverwaltung;user=root", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.4.3-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Abteilung>(entity =>
        {
            entity.HasKey(e => e.AbteilungId).HasName("PRIMARY");

            entity.ToTable("abteilung");

            entity.HasIndex(e => e.UnternehmenId, "fk_abteilung_unternehmen");

            entity.Property(e => e.AbteilungId).HasColumnName("abteilung_id");
            entity.Property(e => e.NameAbteilung)
                .HasMaxLength(150)
                .HasColumnName("name_abteilung");
            entity.Property(e => e.UnternehmenId).HasColumnName("unternehmen_id");

            entity.HasOne(d => d.Unternehmen).WithMany(p => p.Abteilungs)
                .HasForeignKey(d => d.UnternehmenId)
                .HasConstraintName("fk_abteilung_unternehmen");
        });

        modelBuilder.Entity<Besprechung>(entity =>
        {
            entity.HasKey(e => e.BesprechungId).HasName("PRIMARY");

            entity.ToTable("besprechung");

            entity.HasIndex(e => e.AbteilungId, "fk_besprechung_abteilung");

            entity.HasIndex(e => e.MitarbeiterId, "fk_besprechung_mitarbeiter");

            entity.Property(e => e.BesprechungId).HasColumnName("besprechung_id");
            entity.Property(e => e.AbteilungId).HasColumnName("abteilung_id");
            entity.Property(e => e.MitarbeiterId).HasColumnName("mitarbeiter_id");
            entity.Property(e => e.Thema)
                .HasMaxLength(255)
                .HasColumnName("thema");
            entity.Property(e => e.ZeitraumBis)
                .HasColumnType("datetime")
                .HasColumnName("zeitraum_bis");
            entity.Property(e => e.ZeitraumVon)
                .HasColumnType("datetime")
                .HasColumnName("zeitraum_von");

            entity.HasOne(d => d.Abteilung).WithMany(p => p.Besprechungs)
                .HasForeignKey(d => d.AbteilungId)
                .HasConstraintName("fk_besprechung_abteilung");

            entity.HasOne(d => d.Mitarbeiter).WithMany(p => p.Besprechungs)
                .HasForeignKey(d => d.MitarbeiterId)
                .HasConstraintName("fk_besprechung_mitarbeiter");
        });

        modelBuilder.Entity<Mitarbeiter>(entity =>
        {
            entity.HasKey(e => e.MitarbeiterId).HasName("PRIMARY");

            entity.ToTable("mitarbeiter");

            entity.HasIndex(e => e.AbteilungId, "fk_mitarbeiter_abteilung");

            entity.Property(e => e.MitarbeiterId).HasColumnName("mitarbeiter_id");
            entity.Property(e => e.AbteilungId).HasColumnName("abteilung_id");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.Nachname)
                .HasMaxLength(100)
                .HasColumnName("nachname");
            entity.Property(e => e.Telefonnummer)
                .HasMaxLength(30)
                .HasColumnName("telefonnummer");
            entity.Property(e => e.Vorname)
                .HasMaxLength(100)
                .HasColumnName("vorname");

            entity.HasOne(d => d.Abteilung).WithMany(p => p.Mitarbeiters)
                .HasForeignKey(d => d.AbteilungId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_mitarbeiter_abteilung");
        });

        modelBuilder.Entity<Standort>(entity =>
        {
            entity.HasKey(e => e.StandortId).HasName("PRIMARY");

            entity.ToTable("standort");

            entity.Property(e => e.StandortId).HasColumnName("standort_id");
            entity.Property(e => e.Ort)
                .HasMaxLength(100)
                .HasColumnName("ort");
            entity.Property(e => e.Plz)
                .HasMaxLength(10)
                .HasColumnName("plz");
        });

        modelBuilder.Entity<Termine>(entity =>
        {
            entity.HasKey(e => e.TerminId).HasName("PRIMARY");

            entity.ToTable("termine");

            entity.HasIndex(e => e.MitarbeiterId, "fk_termine_mitarbeiter");

            entity.Property(e => e.TerminId).HasColumnName("termin_id");
            entity.Property(e => e.Beschreibung)
                .HasMaxLength(255)
                .HasColumnName("beschreibung");
            entity.Property(e => e.MitarbeiterId).HasColumnName("mitarbeiter_id");
            entity.Property(e => e.ZeitraumBis)
                .HasColumnType("datetime")
                .HasColumnName("zeitraum_bis");
            entity.Property(e => e.ZeitraumVon)
                .HasColumnType("datetime")
                .HasColumnName("zeitraum_von");

            entity.HasOne(d => d.Mitarbeiter).WithMany(p => p.Termines)
                .HasForeignKey(d => d.MitarbeiterId)
                .HasConstraintName("fk_termine_mitarbeiter");
        });

        modelBuilder.Entity<Unternehman>(entity =>
        {
            entity.HasKey(e => e.UnternehmenId).HasName("PRIMARY");

            entity.ToTable("unternehmen");

            entity.HasIndex(e => e.StandortId, "fk_unternehmen_standort");

            entity.Property(e => e.UnternehmenId).HasColumnName("unternehmen_id");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
            entity.Property(e => e.Plz)
                .HasMaxLength(10)
                .HasColumnName("plz");
            entity.Property(e => e.StandortId).HasColumnName("standort_id");
            entity.Property(e => e.Strasse)
                .HasMaxLength(150)
                .HasColumnName("strasse");

            entity.HasOne(d => d.Standort).WithMany(p => p.Unternehmen)
                .HasForeignKey(d => d.StandortId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_unternehmen_standort");
        });

        modelBuilder.Entity<Urlaub>(entity =>
        {
            entity.HasKey(e => e.UrlaubId).HasName("PRIMARY");

            entity.ToTable("urlaub");

            entity.HasIndex(e => e.MitarbeiterId, "fk_urlaub_mitarbeiter");

            entity.Property(e => e.UrlaubId).HasColumnName("urlaub_id");
            entity.Property(e => e.MitarbeiterId).HasColumnName("mitarbeiter_id");
            entity.Property(e => e.Tage).HasColumnName("tage");
            entity.Property(e => e.ZeitraumBis).HasColumnName("zeitraum_bis");
            entity.Property(e => e.ZeitraumVon).HasColumnName("zeitraum_von");

            entity.HasOne(d => d.Mitarbeiter).WithMany(p => p.Urlaubs)
                .HasForeignKey(d => d.MitarbeiterId)
                .HasConstraintName("fk_urlaub_mitarbeiter");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
