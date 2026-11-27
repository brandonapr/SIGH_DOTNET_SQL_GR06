using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using SIGH_DOTNET_SQL_GR06.Models.Entities;

namespace SIGH_DOTNET_SQL_GR06.Data
{
    public class SighDbContext : DbContext
    {
        public SighDbContext() : base("name=SighBD")
        {
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;
        }

        public DbSet<PedepDepar> Departamentos { get; set; }
        public DbSet<PecarCargo> Cargos { get; set; }
        public DbSet<PeperPerson> Personas { get; set; }
        public DbSet<XeestEstad> Estados { get; set; }
        public DbSet<XeusuUsuar> Usuarios { get; set; }
        public DbSet<XerecRecpa> Recuperaciones { get; set; }
        public DbSet<XesisSiste> Sistemas { get; set; }
        public DbSet<XeopcOpcio> Opciones { get; set; }
        public DbSet<XeperPerfi> Perfiles { get; set; }
        public DbSet<XeuxpUsupe> UsuarioPerfiles { get; set; }
        public DbSet<XeoxpOpcpe> OpcionPerfiles { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            var dep = modelBuilder.Entity<PedepDepar>();
            dep.ToTable("PEDEP_DEPAR", "dbo");
            dep.HasKey(x => x.PedepCodigo);
            dep.Property(x => x.PedepCodigo).HasColumnName("PEDEP_CODIGO").HasMaxLength(3).IsFixedLength().IsUnicode(false).IsRequired();
            dep.Property(x => x.PedepDescri).HasColumnName("PEDEP_DESCRI").HasMaxLength(50).IsUnicode(false).IsRequired();

            var cargo = modelBuilder.Entity<PecarCargo>();
            cargo.ToTable("PECAR_CARGO", "dbo");
            cargo.HasKey(x => new { x.PedepCodigo, x.PecarCodigo });
            cargo.Property(x => x.PedepCodigo).HasColumnName("PEDEP_CODIGO").HasMaxLength(3).IsFixedLength().IsUnicode(false).IsRequired();
            cargo.Property(x => x.PecarCodigo).HasColumnName("PECAR_CODIGO").HasMaxLength(3).IsFixedLength().IsUnicode(false).IsRequired();
            cargo.Property(x => x.PecarDescri).HasColumnName("PECAR_DESCRI").HasMaxLength(50).IsUnicode(false).IsRequired();
            cargo.HasRequired(x => x.PedepCodigoNavigation).WithMany(d => d.PecarCargos).HasForeignKey(x => x.PedepCodigo).WillCascadeOnDelete(false);

            var est = modelBuilder.Entity<XeestEstad>();
            est.ToTable("XEEST_ESTAD", "dbo");
            est.HasKey(x => x.XeestCodigo);
            est.Property(x => x.XeestCodigo).HasColumnName("XEEST_CODIGO").HasMaxLength(1).IsFixedLength().IsUnicode(false).IsRequired();
            est.Property(x => x.XeestDescri).HasColumnName("XEEST_DESCRI").HasMaxLength(50).IsUnicode(false).IsRequired();

            var per = modelBuilder.Entity<PeperPerson>();
            per.ToTable("PEPER_PERSON", "dbo");
            per.HasKey(x => x.PeperCodigo);
            per.Property(x => x.PeperCodigo).HasColumnName("PEPER_CODIGO").HasMaxLength(6).IsFixedLength().IsUnicode(false).IsRequired();
            per.Property(x => x.PedepCodigo).HasColumnName("PEDEP_CODIGO").HasMaxLength(3).IsFixedLength().IsUnicode(false).IsOptional();
            per.Property(x => x.PeperApelli).HasColumnName("PEPER_APELLI").HasMaxLength(50).IsUnicode(false).IsRequired();
            per.Property(x => x.PeperNombre).HasColumnName("PEPER_NOMBRE").HasMaxLength(50).IsUnicode(false).IsRequired();
            per.Property(x => x.PeperEmail).HasColumnName("PEPER_EMAIL").HasMaxLength(100).IsUnicode(false).IsRequired();
            per.HasOptional(x => x.PedepCodigoNavigation).WithMany(d => d.PeperPersonas).HasForeignKey(x => x.PedepCodigo).WillCascadeOnDelete(false);

            var usu = modelBuilder.Entity<XeusuUsuar>();
            usu.ToTable("XEUSU_USUAR", "dbo");
            usu.HasKey(x => x.XeusuCodigo);
            usu.Property(x => x.XeusuCodigo).HasColumnName("XEUSU_CODIGO").HasMaxLength(20).IsUnicode(false).IsRequired();
            usu.Property(x => x.XeestCodigo).HasColumnName("XEEST_CODIGO").HasMaxLength(1).IsFixedLength().IsUnicode(false).IsRequired();
            usu.Property(x => x.PeperCodigo).HasColumnName("PEPER_CODIGO").HasMaxLength(6).IsFixedLength().IsUnicode(false).IsRequired();
            usu.Property(x => x.XeusuPasswo).HasColumnName("XEUSU_PASSWO").HasMaxLength(256).IsUnicode(false).IsRequired();
            usu.Property(x => x.XeusuFeccre).HasColumnName("XEUSU_FECCRE").HasColumnType("datetime2").IsRequired();
            usu.Property(x => x.XeusuFecmod).HasColumnName("XEUSU_FECMOD").HasColumnType("datetime2").IsOptional();
            usu.Property(x => x.XeusuIntfal).HasColumnName("XEUSU_INTFAL").HasPrecision(2, 0).IsRequired();
            usu.HasRequired(x => x.XeestCodigoNavigation).WithMany(s => s.XeusuUsuarios).HasForeignKey(x => x.XeestCodigo).WillCascadeOnDelete(false);
            usu.HasRequired(x => x.PeperCodigoNavigation).WithMany(p => p.XeusuUsuarios).HasForeignKey(x => x.PeperCodigo).WillCascadeOnDelete(false);

            var rec = modelBuilder.Entity<XerecRecpa>();
            rec.ToTable("XEREC_RECPAS", "dbo");
            rec.HasKey(x => x.XerecCodigo);
            rec.Property(x => x.XerecCodigo).HasColumnName("XEREC_CODIGO").HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            rec.Property(x => x.XeusuCodigo).HasColumnName("XEUSU_CODIGO").HasMaxLength(20).IsUnicode(false).IsRequired();
            rec.Property(x => x.XerecToken).HasColumnName("XEREC_TOKEN").HasMaxLength(64).IsFixedLength().IsUnicode(false).IsRequired();
            rec.Property(x => x.XerecFecexp).HasColumnName("XEREC_FECEXP").HasColumnType("datetime2").IsRequired();
            rec.Property(x => x.XerecUsado).HasColumnName("XEREC_USADO").IsRequired();
            rec.Property(x => x.XerecFeccre).HasColumnName("XEREC_FECCRE").HasColumnType("datetime2").IsRequired();
            rec.HasRequired(x => x.XeusuCodigoNavigation).WithMany(u => u.XerecRecpas).HasForeignKey(x => x.XeusuCodigo).WillCascadeOnDelete(false);

            var sis = modelBuilder.Entity<XesisSiste>();
            sis.ToTable("XESIS_SISTE", "dbo");
            sis.HasKey(x => x.XesisCodigo);
            sis.Property(x => x.XesisCodigo).HasColumnName("XESIS_CODIGO").HasMaxLength(2).IsFixedLength().IsUnicode(false).IsRequired();
            sis.Property(x => x.XesisDescri).HasColumnName("XESIS_DESCRI").HasMaxLength(50).IsUnicode(false).IsRequired();

            var opc = modelBuilder.Entity<XeopcOpcio>();
            opc.ToTable("XEOPC_OPCIO", "dbo");
            opc.HasKey(x => x.XeopcCodigo);
            opc.Property(x => x.XeopcCodigo).HasColumnName("XEOPC_CODIGO").HasMaxLength(3).IsFixedLength().IsUnicode(false).IsRequired();
            opc.Property(x => x.XesisCodigo).HasColumnName("XESIS_CODIGO").HasMaxLength(2).IsFixedLength().IsUnicode(false).IsRequired();
            opc.Property(x => x.XeopcDescri).HasColumnName("XEOPC_DESCRI").HasMaxLength(100).IsUnicode(false).IsRequired();
            opc.HasRequired(x => x.XesisCodigoNavigation).WithMany(s => s.XeopcOpciones).HasForeignKey(x => x.XesisCodigo).WillCascadeOnDelete(false);

            var perf = modelBuilder.Entity<XeperPerfi>();
            perf.ToTable("XEPER_PERFI", "dbo");
            perf.HasKey(x => x.XeperCodigo);
            perf.Property(x => x.XeperCodigo).HasColumnName("XEPER_CODIGO").HasMaxLength(8).IsFixedLength().IsUnicode(false).IsRequired();
            perf.Property(x => x.XeperDescri).HasColumnName("XEPER_DESCRI").HasMaxLength(100).IsUnicode(false).IsRequired();
            perf.Property(x => x.XeperObserv).HasColumnName("XEPER_OBSERV").IsUnicode(false).IsOptional();

            var uxp = modelBuilder.Entity<XeuxpUsupe>();
            uxp.ToTable("XEUXP_USUPE", "dbo");
            uxp.HasKey(x => new { x.XeusuCodigo, x.XeperCodigo, x.XeuxpFecasi });
            uxp.Property(x => x.XeusuCodigo).HasColumnName("XEUSU_CODIGO").HasMaxLength(20).IsUnicode(false).IsRequired();
            uxp.Property(x => x.XeperCodigo).HasColumnName("XEPER_CODIGO").HasMaxLength(8).IsFixedLength().IsUnicode(false).IsRequired();
            uxp.Property(x => x.XeuxpFecasi).HasColumnName("XEUXP_FECASI").HasColumnType("date").IsRequired();
            uxp.Property(x => x.XeuxpFecret).HasColumnName("XEUXP_FECRET").HasColumnType("date").IsOptional();
            uxp.HasRequired(x => x.XeusuCodigoNavigation).WithMany(u => u.XeuxpUsupes).HasForeignKey(x => x.XeusuCodigo).WillCascadeOnDelete(false);
            uxp.HasRequired(x => x.XeperCodigoNavigation).WithMany(p => p.XeuxpUsupes).HasForeignKey(x => x.XeperCodigo).WillCascadeOnDelete(false);

            var oxp = modelBuilder.Entity<XeoxpOpcpe>();
            oxp.ToTable("XEOXP_OPCPE", "dbo");
            oxp.HasKey(x => new { x.XeopcCodigo, x.XeperCodigo, x.XeoxpFecasi });
            oxp.Property(x => x.XeopcCodigo).HasColumnName("XEOPC_CODIGO").HasMaxLength(3).IsFixedLength().IsUnicode(false).IsRequired();
            oxp.Property(x => x.XeperCodigo).HasColumnName("XEPER_CODIGO").HasMaxLength(8).IsFixedLength().IsUnicode(false).IsRequired();
            oxp.Property(x => x.XeoxpFecasi).HasColumnName("XEOXP_FECASI").HasColumnType("date").IsRequired();
            oxp.Property(x => x.XeoxpFecret).HasColumnName("XEOXP_FECRET").HasColumnType("date").IsOptional();
            oxp.HasRequired(x => x.XeopcCodigoNavigation).WithMany(o => o.XeoxpOpcpes).HasForeignKey(x => x.XeopcCodigo).WillCascadeOnDelete(false);
            oxp.HasRequired(x => x.XeperCodigoNavigation).WithMany(p => p.XeoxpOpcpes).HasForeignKey(x => x.XeperCodigo).WillCascadeOnDelete(false);
        }
    }
}
