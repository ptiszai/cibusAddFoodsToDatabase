using cibusAddFoodsToDatabase.core.db_mysql.models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;
namespace cibusAddFoodsToDatabase.core.db_mysql;

public class CibusContext : DbContext
{
    private readonly string connectionString;
    public CibusContext(string connectString)
    {
        connectionString = connectString;
    }
    static private string GetConnectionString(string mysql_IP)
    {
        // Server=localhost;Database={0};Uid=username;Pwd=password
        //var connString = ConfigurationManager.ConnectionStrings["titanEntities"].ConnectionString.ToString();
        string? connString = cOptions.MySQLConnectionString;
        return String.Format(connString!, mysql_IP);
    }
    public DbSet<cUser> cusers { get; set; }
    public DbSet<cEgyseg> cegysegek { get; set; }    
    public DbSet<cGyarto> cgyarto { get; set; }
    public DbSet<cForgalmazo> cforgalmazo { get; set; }
    public DbSet<cKategoria> ckategoria { get; set; }
   // public DbSet<cLogisztika> clogisztika { get; set; }
    public DbSet<cTermek> ctermek { get; set; }
    public DbSet<cOsszetevokLista> cosszetevokLista { get; set; }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseMySQL(connectionString);
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<cUser>(entity =>
        {
            entity.HasKey(u => u.uid);
            entity.Property(u => u.uname).IsRequired();
            entity.Property(u => u.ufullname);
            entity.Property(u => u.ulevel).IsRequired();
            entity.Property(u => u.ucomment);
        });       
        modelBuilder.Entity<cEgyseg>(entity =>
        {
            entity.HasKey(e => e.idegyseg);
            entity.Property(e => e.neve).IsRequired();                      
            entity.HasOne(e => e.cuser).WithMany(u => u.cEgyseg);
        });
        modelBuilder.Entity<cKategoria>(entity =>
        {
            entity.HasKey(k => k.idkategoria);
            entity.Property(k => k.neve).IsRequired();

        });
        modelBuilder.Entity<cGyarto>(entity =>
        {
            entity.HasKey(gy => gy.idgyarto);
            entity.Property(gy => gy.nev);
            entity.Property(gy => gy.cim);
            entity.Property(gy => gy.URL);
            entity.Property(gy => gy.adoszam);
            entity.Property(gy => gy.Engedelyszam);
            entity.Property(gy => gy.FELIR);
          //  entity.Property(gy => gy.cusers_uid);
            entity.HasOne(gy => gy.cuser).WithMany(u => u.cGyarto);
        });
        modelBuilder.Entity<cForgalmazo>(entity =>
        {
            entity.HasKey(f => f.idforgalmazo);
            entity.Property(f => f.nev);
            entity.Property(f => f.cim);
            entity.Property(f => f.URL);
            entity.Property(f => f.adoszam);
            entity.Property(f => f.cusers_uid);           
            entity.HasOne(f => f.cuser).WithMany(u => u.cForgalmazo);
            
        });
      /*  modelBuilder.Entity<cLogisztika>(entity =>
        {
            entity.HasKey(l => l.Idlogisztika);
            entity.Property(l => l.EAN);
            entity.Property(l => l.VTSZ);
            entity.Property(l => l.AFA);
            entity.Property(l => l.MinRendeles);
            entity.Property(l => l.RendelesIdoTimestamp);
            entity.Property(l => l.MinosegMegorziTimeStamp);
            entity.Property(l => l.TeljesIdotartamNap);
            entity.Property(l => l.AtadasGarantaltNapTimeStamp);
            entity.Property(l => l.CsomagolasElsodleges);
            entity.Property(l => l.CsomagolasElsodleges);
            entity.Property(l => l.TeljesIdotartamNap);
            entity.Property(l => l.CsomagolasElsodleges);            
            entity.Property(l => l.CsomagolasMasodlagos);
            entity.Property(l => l.CsomagolasHarmadlagos);
            entity.HasOne(l => l.cusers).WithMany(u => u.cLogisztika);
        });*/
/*HasOne(e => e.Header)
  .WithOne(e => e.Blog)
  .HasForeignKey<BlogHeader>(e => e.BlogId)
  .IsRequired();*/
  modelBuilder.Entity<cTermek>(entity =>
  {
      entity.HasKey(t => t.Idtermek);
      entity.Property(t => t.Neve).IsRequired();
      entity.Property(t => t.NeveShort);
      entity.Property(t => t.JogszabalyiNeve);     
      entity.Property(t => t.Image);
      entity.HasOne(t => t.cgyarto).WithMany(gy => gy.cTermek);
      entity.HasOne(t => t.cusers).WithMany(u => u.cTermek);
      entity.HasOne(t => t.ckategoria).WithMany(k => k.cTermek);
      entity.HasOne(t => t.cegysegek).WithMany(e => e.cTermek);
   //   entity.HasOne(t => t.clogisztika).WithMany(l => l.cTermek);
      entity.HasOne(t => t.cforgalmazo).WithMany(f => f.cTermek);
      entity.HasOne(t => t.cosszetevokLista).WithMany(o => o.cTermek);
      //entity.HasOne(t => t.cosszetevokLista).WithOne().HasForeignKey<cOsszetevokLista>(o => o.Idtermek).IsRequired(); ;
  });
   /*     modelBuilder.Entity<BlogHeader>()
    .HasOne(e => e.Blog)
    .WithOne(e => e.Header)
    .HasForeignKey<BlogHeader>(e => e.BlogId)
    .IsRequired();*/
     modelBuilder.Entity<cOsszetevokLista>(entity =>
    {
        entity.HasKey(o => o.Idosszetevok);
        entity.Property(o => o.Nev).IsRequired();
        entity.Property(o => o.Mennyiseg_egyseg).IsRequired();
        entity.Property(o => o.Osszetevokbazis).IsRequired();
       
    });
}
}


