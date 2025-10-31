using cibusAddFoodsToDatabase.core.db_mysql.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase.core.db_mysql
{
    public class cSystemServices : cSystemInterface
    {
        //-------------------------------------------------------
        public List<cSystem> GetSystemAllList()
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var systemList = context.csystem.ToList();              
                    return systemList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a System táblát listázni.");
                return new List<cSystem>();
            }
        }
        //-------------------------------------------------------
        public void PrintSystemData(string conn_info_a)
        {
            using (var context = new CibusContext(conn_info_a!))
            {
                var systems = context.csystem;                  

                foreach (var system in systems)
                {
                    var data = new StringBuilder();
                    data.AppendLine($"Program version: {system.prog_version}");
                    data.AppendLine($"Web version: {system.web_version}");
                    data.AppendLine($"Adatbázis neve: {system.cibus_db_server}");
                    data.AppendLine($"MariaDB version: {system.db_version}");
                    data.AppendLine($"Adatbázis IP címe: {system.db_server_ip}");                    
                    data.AppendLine($"Web Host name: {system.web_host}");
                    data.AppendLine($"Programozó neve: {system.programer_name}");
                    data.AppendLine($"Proagramozó email címe: {system.programer_email}");
                    Console.WriteLine(data.ToString());
                }
            }
        }

    }
}
