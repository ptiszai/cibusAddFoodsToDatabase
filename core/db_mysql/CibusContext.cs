using cibusAddFoodsToDatabase.core.db_mysql.models;
using cibusAddFoodsToDatabase.core;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using Mysqlx.Crud;
using System.Reflection.Metadata.Ecma335;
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

    //public int temp = 0;
 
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
           // entity.HasMany(o => o.cEgyseg)
            //.WithOne(oi => oi.Useres)    // Each OrderItem has one Order
           // .HasForeignKey(oi => oi.cusers_uid);
        });
        /*modelBuilder.Entity<cEgyseg>()
               .HasMany(s => s.Useres) // Student can enroll in many Courses
               .WithMany(c => c.Egyseg) // Course can have many Students
               .UsingEntity(j => j.ToTable("egyseg_has_cusers"));  //Explicitly set the join table name
        */
        modelBuilder.Entity<cEgyseg>(entity =>
        {
            entity.HasKey(e => e.Idegyseg);
            entity.Property(e => e.Neve).IsRequired();
            entity.Property(e => e.Leiras);
          //  entity.HasMany(s => s.cUseres) // Student can enroll in many Courses
             //  .WithMany(c => c.cEgyseg) // Course can have many Students
             //  .UsingEntity(j => j.ToTable("cusers_has_cegysegek"));
          //   entity.HasKey(e => e.cusers_uid); //???????????????????
             entity.HasOne(e => e.cuser).WithMany(u => u.cEgysegek);
        });
        
    }
}

