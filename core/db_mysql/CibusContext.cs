using cibusAddFoodsToDatabase.core.db_mysql.models;
using Microsoft.EntityFrameworkCore;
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
            entity.HasKey(e => e.Idegyseg);
            entity.Property(e => e.Neve).IsRequired();                      
            entity.HasOne(e => e.cuser).WithMany(u => u.cEgysegek);
        });
        modelBuilder.Entity<cKategoria>(entity =>
        {
            entity.HasKey(k => k.Idkategoria);
            entity.Property(k => k.Neve).IsRequired();

        });
        modelBuilder.Entity<cGyarto>(entity =>
        {
            entity.HasKey(gy => gy.Idgyarto);
            entity.Property(gy => gy.nev);
            entity.Property(gy => gy.cim);
            entity.Property(gy => gy.URL);
            entity.Property(gy => gy.adoszam);
            entity.Property(gy => gy.Engedelyszam);
            entity.Property(gy => gy.FELIR);
            entity.HasOne(gy => gy.cuser).WithMany(u => u.cGyarto);
        });
        modelBuilder.Entity<cForgalmazo>(entity =>
        {
            entity.HasKey(f => f.Idforgalmazo);
            entity.Property(f => f.nev);
            entity.Property(f => f.cim);
            entity.Property(f => f.URL);
            entity.Property(f => f.adoszam);  
            entity.HasOne(f => f.cuser).WithMany(u => u.cForgalmazo);
        });
    }
}

