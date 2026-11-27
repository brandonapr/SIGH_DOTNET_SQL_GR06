using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Ec.Edu.Monster.Models;

public partial class SIGHContext : DbContext
{
    public SIGHContext()
    {
    }

    public SIGHContext(DbContextOptions<SIGHContext> options)
        : base(options)
    {
    }

    public virtual DbSet<PecarCargo> PecarCargos { get; set; }

    public virtual DbSet<PedepDepar> PedepDepars { get; set; }

    public virtual DbSet<PeperPerson> PeperPeople { get; set; }

    public virtual DbSet<XeestEstad> XeestEstads { get; set; }

    public virtual DbSet<XeopcOpcio> XeopcOpcios { get; set; }

    public virtual DbSet<XeoxpOpcpe> XeoxpOpcpes { get; set; }

    public virtual DbSet<XeperPerfi> XeperPerfis { get; set; }

    public virtual DbSet<XerecRecpa> XerecRecpas { get; set; }

    public virtual DbSet<XesisSiste> XesisSistes { get; set; }

    public virtual DbSet<XeusuUsuar> XeusuUsuars { get; set; }

    public virtual DbSet<XeuxpUsupe> XeuxpUsupes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=SIGH_GR06;Integrated Security=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Modern_Spanish_CI_AS");

        modelBuilder.Entity<PecarCargo>(entity =>
        {
            entity.HasKey(e => new { e.PedepCodigo, e.PecarCodigo });

            entity.ToTable("PECAR_CARGO");

            entity.Property(e => e.PedepCodigo)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PEDEP_CODIGO");
            entity.Property(e => e.PecarCodigo)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PECAR_CODIGO");
            entity.Property(e => e.PecarDescri)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PECAR_DESCRI");

            entity.HasOne(d => d.PedepCodigoNavigation).WithMany(p => p.PecarCargos)
                .HasForeignKey(d => d.PedepCodigo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PECAR_PEDEP");
        });

        modelBuilder.Entity<PedepDepar>(entity =>
        {
            entity.HasKey(e => e.PedepCodigo);

            entity.ToTable("PEDEP_DEPAR");

            entity.Property(e => e.PedepCodigo)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PEDEP_CODIGO");
            entity.Property(e => e.PedepDescri)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PEDEP_DESCRI");
        });

        modelBuilder.Entity<PeperPerson>(entity =>
        {
            entity.HasKey(e => e.PeperCodigo);

            entity.ToTable("PEPER_PERSON");

            entity.HasIndex(e => e.PeperEmail, "UQ_PEPER_EMAIL").IsUnique();

            entity.Property(e => e.PeperCodigo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PEPER_CODIGO");
            entity.Property(e => e.PedepCodigo)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PEDEP_CODIGO");
            entity.Property(e => e.PeperApelli)
                .HasMaxLength(50)
                .HasColumnName("PEPER_APELLI");
            entity.Property(e => e.PeperEmail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PEPER_EMAIL");
            entity.Property(e => e.PeperNombre)
                .HasMaxLength(50)
                .HasColumnName("PEPER_NOMBRE");

            entity.HasOne(d => d.PedepCodigoNavigation).WithMany(p => p.PeperPeople)
                .HasForeignKey(d => d.PedepCodigo)
                .HasConstraintName("FK_PEPER_PEDEP");
        });

        modelBuilder.Entity<XeestEstad>(entity =>
        {
            entity.HasKey(e => e.XeestCodigo);

            entity.ToTable("XEEST_ESTAD");

            entity.Property(e => e.XeestCodigo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("XEEST_CODIGO");
            entity.Property(e => e.XeestDescri)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("XEEST_DESCRI");
        });

        modelBuilder.Entity<XeopcOpcio>(entity =>
        {
            entity.HasKey(e => e.XeopcCodigo);

            entity.ToTable("XEOPC_OPCIO");

            entity.Property(e => e.XeopcCodigo)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("XEOPC_CODIGO");
            entity.Property(e => e.XeopcDescri)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("XEOPC_DESCRI");
            entity.Property(e => e.XesisCodigo)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("XESIS_CODIGO");

            entity.HasOne(d => d.XesisCodigoNavigation).WithMany(p => p.XeopcOpcios)
                .HasForeignKey(d => d.XesisCodigo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_XEOPC_XESIS");
        });

        modelBuilder.Entity<XeoxpOpcpe>(entity =>
        {
            entity.HasKey(e => new { e.XeopcCodigo, e.XeperCodigo, e.XeoxpFecasi });

            entity.ToTable("XEOXP_OPCPE");

            entity.Property(e => e.XeopcCodigo)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("XEOPC_CODIGO");
            entity.Property(e => e.XeperCodigo)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("XEPER_CODIGO");
            entity.Property(e => e.XeoxpFecasi).HasColumnName("XEOXP_FECASI");
            entity.Property(e => e.XeoxpFecret).HasColumnName("XEOXP_FECRET");

            entity.HasOne(d => d.XeopcCodigoNavigation).WithMany(p => p.XeoxpOpcpes)
                .HasForeignKey(d => d.XeopcCodigo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_XEOXP_XEOPC");

            entity.HasOne(d => d.XeperCodigoNavigation).WithMany(p => p.XeoxpOpcpes)
                .HasForeignKey(d => d.XeperCodigo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_XEOXP_XEPER");
        });

        modelBuilder.Entity<XeperPerfi>(entity =>
        {
            entity.HasKey(e => e.XeperCodigo);

            entity.ToTable("XEPER_PERFI");

            entity.Property(e => e.XeperCodigo)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("XEPER_CODIGO");
            entity.Property(e => e.XeperDescri)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("XEPER_DESCRI");
            entity.Property(e => e.XeperObserv)
                .IsUnicode(false)
                .HasColumnName("XEPER_OBSERV");
        });

        modelBuilder.Entity<XerecRecpa>(entity =>
        {
            entity.HasKey(e => e.XerecCodigo);

            entity.ToTable("XEREC_RECPAS");

            entity.HasIndex(e => e.XerecToken, "UQ_XEREC_TOKEN").IsUnique();

            entity.Property(e => e.XerecCodigo).HasColumnName("XEREC_CODIGO");
            entity.Property(e => e.XerecFeccre)
                .HasColumnType("datetime")
                .HasColumnName("XEREC_FECCRE");
            entity.Property(e => e.XerecFecexp)
                .HasColumnType("datetime")
                .HasColumnName("XEREC_FECEXP");
            entity.Property(e => e.XerecToken)
                .HasMaxLength(64)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("XEREC_TOKEN");
            entity.Property(e => e.XerecUsado).HasColumnName("XEREC_USADO");
            entity.Property(e => e.XeusuCodigo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("XEUSU_CODIGO");

            entity.HasOne(d => d.XeusuCodigoNavigation).WithMany(p => p.XerecRecpas)
                .HasForeignKey(d => d.XeusuCodigo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_XEREC_XEUSU");
        });

        modelBuilder.Entity<XesisSiste>(entity =>
        {
            entity.HasKey(e => e.XesisCodigo);

            entity.ToTable("XESIS_SISTE");

            entity.Property(e => e.XesisCodigo)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("XESIS_CODIGO");
            entity.Property(e => e.XesisDescri)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("XESIS_DESCRI");
        });

        modelBuilder.Entity<XeusuUsuar>(entity =>
        {
            entity.HasKey(e => e.XeusuCodigo);

            entity.ToTable("XEUSU_USUAR");

            entity.Property(e => e.XeusuCodigo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("XEUSU_CODIGO");
            entity.Property(e => e.PeperCodigo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PEPER_CODIGO");
            entity.Property(e => e.XeestCodigo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("XEEST_CODIGO");
            entity.Property(e => e.XeusuFeccre)
                .HasColumnType("datetime")
                .HasColumnName("XEUSU_FECCRE");
            entity.Property(e => e.XeusuFecmod)
                .HasColumnType("datetime")
                .HasColumnName("XEUSU_FECMOD");
            entity.Property(e => e.XeusuIntfal)
                .HasColumnType("numeric(2, 0)")
                .HasColumnName("XEUSU_INTFAL");
            entity.Property(e => e.XeusuPasswo)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("XEUSU_PASSWO");

            entity.HasOne(d => d.PeperCodigoNavigation).WithMany(p => p.XeusuUsuars)
                .HasForeignKey(d => d.PeperCodigo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_XEUSU_PEPER");

            entity.HasOne(d => d.XeestCodigoNavigation).WithMany(p => p.XeusuUsuars)
                .HasForeignKey(d => d.XeestCodigo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_XEUSU_XEEST");
        });

        modelBuilder.Entity<XeuxpUsupe>(entity =>
        {
            entity.HasKey(e => new { e.XeusuCodigo, e.XeperCodigo, e.XeuxpFecasi });

            entity.ToTable("XEUXP_USUPE");

            entity.Property(e => e.XeusuCodigo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("XEUSU_CODIGO");
            entity.Property(e => e.XeperCodigo)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("XEPER_CODIGO");
            entity.Property(e => e.XeuxpFecasi).HasColumnName("XEUXP_FECASI");
            entity.Property(e => e.XeuxpFecret).HasColumnName("XEUXP_FECRET");

            entity.HasOne(d => d.XeperCodigoNavigation).WithMany(p => p.XeuxpUsupes)
                .HasForeignKey(d => d.XeperCodigo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_XEUXP_XEPER");

            entity.HasOne(d => d.XeusuCodigoNavigation).WithMany(p => p.XeuxpUsupes)
                .HasForeignKey(d => d.XeusuCodigo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_XEUXP_XEUSU");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
