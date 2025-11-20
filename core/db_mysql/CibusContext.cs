using cibusAddFoodsToDatabase.core.db_mysql.models;
using EntityFramework.Exceptions.MySQL;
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
    public DbSet<cTermek> ctermek { get; set; }
    public DbSet<cOsszetevok> cosszetevok { get; set; }
    public DbSet<cKepek> ckepek { get; set; }
    public DbSet<cVitaminasvany> cvitaminasvany { get; set; }
    public DbSet<cAllergia> callergiak { get; set; }
    public DbSet<cSystem> csystem { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseMySQL(connectionString)
            .EnableSensitiveDataLogging()
            .UseExceptionProcessor();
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
            entity.HasMany(u => u.cForgalmazo) // Order has many OrderItems
                  .WithOne(f => f.cuser)    // Each OrderItem has one Order
                  .HasForeignKey(f => f.cusers_uid); // OrderId is the FK in OrderItem
            entity.HasMany(u => u.cGyarto) 
                  .WithOne(gy => gy.cuser)    
                  .HasForeignKey(gy => gy.cusers_uid); 
            entity.HasMany(u => u.cTermek) 
                  .WithOne(t => t.cuser)    
                  .HasForeignKey(t => t.cusers_uid);
            entity.HasMany(u => u.cEgyseg)
                  .WithOne(e => e.cuser)
                  .HasForeignKey(e => e.cusers_uid);

        });       
        modelBuilder.Entity<cEgyseg>(entity =>
        {
            entity.HasKey(e => e.id);
            entity.Property(e => e.egyneve).IsRequired();
            entity.Property(f => f.cusers_uid).IsRequired();
            //  entity.HasOne(e => e.cuser).WithMany(u => u.cEgyseg);
        });
        modelBuilder.Entity<cKategoria>(entity =>
        {
            entity.HasKey(k => k.id);
            entity.Property(k => k.katneve).IsRequired();

        });
        modelBuilder.Entity<cGyarto>(entity =>
        {
            entity.HasKey(gy => gy.id);
            entity.Property(gy => gy.gyarnev);
            entity.Property(gy => gy.gyarcim);
            entity.Property(gy => gy.gyarURL);
            entity.Property(gy => gy.gyaradoszam);
            entity.Property(gy => gy.gyarEngedelyszam);
            entity.Property(gy => gy.gyarFELIR);

            entity.Property(gy => gy.cusers_uid).IsRequired();
           // entity.HasOne(gy => gy.cuser).WithMany(u => u.cGyarto);
            
            
        });
        modelBuilder.Entity<cForgalmazo>(entity =>
        {
            entity.HasKey(f => f.id);
            entity.Property(f => f.fornev);
            entity.Property(f => f.forshortname);
            entity.Property(f => f.forcim);
            entity.Property(f => f.forURL);
            entity.Property(f => f.foradoszam);
            entity.Property(f => f.cusers_uid).IsRequired();           
          //  entity.HasOne(f => f.cuser).WithMany(u => u.cForgalmazo);
            
        });

  modelBuilder.Entity<cTermek>(entity =>
  {
      entity.HasKey(t => t.Id);
      entity.Property(t => t.Neve).IsRequired();
      entity.Property(t => t.Mennyiseg);
      entity.Property(t => t.NeveShort);
      entity.Property(t => t.cIsImage);
      //entity.Property(p => p.cSmallImage).HasColumnType("varbinary").HasMaxLength(64 * 1024); ;
      entity.Property(t => t.Forraslink);
      entity.Property(t => t.JogszabalyiNev);                        
          
     // entity.Property(t => t.cosszetevoklistaid);                                                  
     // entity.HasOne(t => t.cosszetevokLista).WithMany(o => o.cTermek);

      entity.Property(t => t.cusers_uid);
      entity.HasOne(t => t.cuser).WithMany(u => u.cTermek);

      entity.Property(t => t.cgyartoid);
      entity.HasOne(t => t.cgyarto).WithMany(u => u.cTermek);

      entity.Property(t => t.cforgalmazoid);
      entity.HasOne(t => t.cforgalmazo).WithMany(u => u.cTermek);

      entity.Property(t => t.cegysegekid);
      entity.HasOne(t => t.cegysegek).WithMany(e => e.cTermek);

      entity.Property(t => t.ckategoriaid);
      entity.HasOne(t => t.ckategoria).WithMany(k => k.cTermek);

      entity.HasOne(t => t.cosszetevok).WithOne(o => o.cTermek).HasForeignKey<cOsszetevok>(o => o.ctermekid).IsRequired();

      //entity.HasOne(t => t.ckepek).WithOne(o => o.cTermek).HasForeignKey<cKepek>(o => o.ctermekid).IsRequired();

      entity.Property(t => t.callergiaid);
      entity.HasOne(t => t.callergiak).WithMany(a => a.cTermek);

      //entity.HasOne(t => t.cosszetevokLista).WithOne().HasForeignKey<cOsszetevokLista>(o => o.Idtermek).IsRequired(); ;
  });
   /*     modelBuilder.Entity<BlogHeader>()
    .HasOne(e => e.Blog)
    .WithOne(e => e.Header)
    .HasForeignKey<BlogHeader>(e => e.BlogId)
    .IsRequired();*/
    modelBuilder.Entity<cOsszetevok>(entity =>
    {
        entity.HasKey(o => o.Id);
        entity.Property(o => o.osszNev).IsRequired();
        entity.Property(o => o.Osszetevokbazis).IsRequired();
        entity.Property(o => o.Energia_kJ).IsRequired();
        entity.Property(o => o.Energia_kcal).IsRequired();
        entity.Property(o => o.Zsir_g).IsRequired();
        entity.Property(o => o.Telitett_zsirsav_g).IsRequired();
        entity.Property(o => o.Egyszeresen_telitetlen_zsirsav_g);
        entity.Property(o => o.Tobbszorosen_telitetlen_zsirsav_g);
        entity.Property(o => o.Szenhidrat_g).IsRequired();
        entity.Property(o => o.Cukrok_g).IsRequired();
        entity.Property(o => o.Poliolok_g);
        entity.Property(o => o.Kemenyíto_g);
        entity.Property(o => o.Rost_g);
        entity.Property(o => o.Feherje_g).IsRequired();
        entity.Property(o => o.So_g).IsRequired();  
        entity.Property(o => o.Osszetevoktext);
        entity.Property(o => o.Allergia);
        entity.Property(o => o.Mennyiseg_egyseg14);
        entity.Property(o => o.Mennyiseg_egyseg15);


        // One-to-one relationships
        // https://learn.microsoft.com/en-us/ef/core/modeling/relationships/one-to-one 
        entity.HasOne(o => o.cTermek).WithOne(c => c.cosszetevok).HasForeignKey<cOsszetevok>(o => o.ctermekid).IsRequired();
    });

    modelBuilder.Entity<cKepek>(entity =>
    {
        entity.HasKey(k => k.Id);
        entity.Property(k => k.kepNev);
        entity.Property(k => k.Format).IsRequired();
        entity.Property(p => p.SmallImage).HasColumnType("varbinary").HasMaxLength(64 * 1024);
        entity.Property(k => k.Image_large).IsRequired();
        entity.Property(k => k.Image_small).IsRequired();
      //  entity.HasOne(k => k.cTermek).WithOne(c => c.ckepek).HasForeignKey<cKepek>(k => k.ctermekid).IsRequired();
    });

    modelBuilder.Entity<cVitaminasvany>(entity =>
    {
        entity.HasKey(v => v.Id);
        entity.Property(v => v.ctermekid).IsRequired();
        entity.Property(v => v.A_vitamin_μg);
        entity.Property(v => v.D_vitamin_μg);
        entity.Property(v => v.E_vitamin_mg);
        entity.Property(v => v.K_vitamin_μg);
        entity.Property(v => v.C_vitamin_mg);
        entity.Property(v => v.Tiamin_mg);
        entity.Property(v => v.Riboflavin_mg);
        entity.Property(v => v.Niacin_mg);
        entity.Property(v => v.B6_vitamin_mg);
        entity.Property(v => v.Folsav_μg);
        entity.Property(v => v.B12_vitamin_μg);
        entity.Property(v => v.Biotin_μg);
        entity.Property(v => v.Pantotensav_mg);
        entity.Property(v => v.Kalium_mg);
        entity.Property(v => v.Klorid_mg);
        entity.Property(v => v.Kalcium_mg);
        entity.Property(v => v.Foszfor_mg);
        entity.Property(v => v.Magnezium_mg);
        entity.Property(v => v.Vas_mg);
        entity.Property(v => v.Cink_mg);
        entity.Property(v => v.Rez_mg);
        entity.Property(v => v.Mangan_mg);
        entity.Property(v => v.Fluor_mg);
        entity.Property(v => v.Szelen_μg);
        entity.Property(v => v.Krom_μg);
        entity.Property(v => v.Molibden_μg);
        entity.Property(v => v.Jod_μg);
        //  entity.HasOne(v => v.cTermek).WithOne(t => t.cvitaminasvany).HasForeignKey<cVitaminasvany>(v => v.ctermekid).IsRequired();
    });
    modelBuilder.Entity<cAllergia>(entity =>
    {
        entity.HasKey(a => a.id);
        entity.Property(a => a.allergianev).IsRequired();
        entity.Property(a => a.allergialeiras);           
    });
    modelBuilder.Entity<cSystem>(entity =>
    {
        entity.HasKey(s => s.id);
        entity.Property(s => s.prog_version).IsRequired();
        entity.Property(s => s.web_version).IsRequired();
        entity.Property(s => s.cibus_db_server).IsRequired();
        entity.Property(s => s.db_version).IsRequired();
        entity.Property(s => s.db_server_ip).IsRequired();
        entity.Property(s => s.server).IsRequired();
        entity.Property(s => s.web_host).IsRequired();
        entity.Property(s => s.programer_name).IsRequired();
        entity.Property(s => s.programer_email).IsRequired();
    });
    }
}


