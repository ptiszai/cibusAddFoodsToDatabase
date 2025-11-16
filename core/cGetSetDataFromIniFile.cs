using Google.Protobuf.WellKnownTypes;
using IniParser;
using IniParser.Model;
using IniParser.Parser;

namespace cibusAddFoodsToDatabase.core
{
    public class cGetSetDataFromIni : IDisposable
    {
        #region private variables         
        private string ini_file = cOptions.Base_dir + "cibusAddFoodsToDatabase.ini";      
        private FileIniDataParser fileparserINI;      
        private IniData dataIni;
        #endregion
        #region public variables               
        public bool Ready = false;
        #endregion
        #region public functions
        //----------------------------------------
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        public cGetSetDataFromIni()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        {
            try
            {
                //  parent = parent_a;            
                fileparserINI = new FileIniDataParser();
                fileparserINI.Parser.Configuration.CommentString = "#";
                dataIni = fileparserINI.ReadFile(ini_file);
                return;
            }           
            catch (Exception ex)
            {
                // MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a táblákat listázni");
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "Adatbázis HIBA\nNem tudja a táblákat listázni");
                }
                else
                {
                    MessageBox.Show(ex.Message + "\n" + "\nini HIBA\ncibusAddFoodsToDatabase.ini perser error.");
                }               
            }
        } 

        //----------------------------------------
        public bool LoadFormIni()
        {
            if (!loadGeneralFromIni())
            {
                return false;
            }
            return true;
        }

        //-----------------------
        public void Dispose()
        {

        }
        #endregion
        #region private functions

        //-------------------------------------- 
        private bool timeConverting(string value, ref int sec) 
        {
            try
            {
                if ((value == "") || (value == null))
                 {
                    sec = 0;
                    return true;
                }
                 string[] _tokens = value.Trim(' ').Split(':');
                 int _hours = 0;
                 int _mins = 0;
                 int _secs = 0;

                 if (_tokens[0] != "")
                 {
                     _hours = int.Parse(_tokens[0]);
                 }
                 if (_tokens[1] != "")
                 {
                     _mins = int.Parse(_tokens[1]);
                 }
                 if (_tokens[2] != "")
                 {
                     _secs = int.Parse(_tokens[2]);
                 }                
                 sec = _secs + 60 * _mins + _hours * 60 * 60;
                }
            catch (Exception ex)
            {
                cCreateLogFiles.ErrorLog($"timeConverting(): {ex.Message}");               
                 sec = 0;
                 return false;
            }
            return true;
        }

        //-------------------------------------- 
        private bool loadGeneralFromIni()
        {
            try
            {
                dataIni = fileparserINI.ReadFile(ini_file);                
                string _value1;
               // int _secundum = 0;
                _value1 = dataIni["General"]["cultureInfo"];
                cOptions.CultureInfo = _value1;
                if (cOptions.CultureInfo == "en-US")
                {
                    cOptions.CulturinfoIndex = 1;
                }
                else if (cOptions.CultureInfo == "de-DE")
                {
                    cOptions.CulturinfoIndex = 2;
                }
                else
                {
                    cOptions.CulturinfoIndex = 0;
                }               
                //_value1 = dataIni["General"]["mysql_ip"];
                _value1 = dataIni["General"]["mysqlDB_ip"];
                cOptions.MySQLIPAddress = _value1;
                //_value1 = dataIni["General"]["mysql_version"];
                _value1 = dataIni["General"]["mysqlDB_version"];
                cOptions.MySQLVersion = _value1;
                _value1 = dataIni["General"]["images_domain"];
                cOptions.Domain = _value1;
                _value1 = dataIni["General"]["ftp_address"];
                cOptions.FTP_address = _value1;

                try
                {
                    _value1 = dataIni["General"]["ftpReadTimeout"];
                    cOptions.FtpReadTimeout = int.Parse(_value1) * 1000;
                    _value1 = dataIni["General"]["ftpDataConnectionConnectTimeout"];
                    cOptions.FtpDataConnectionConnectTimeout  = int.Parse(_value1) * 1000;
                    _value1 = dataIni["General"]["ftpDataConnectionReadTimeout"];
                    cOptions.FtpDataConnectionReadTimeout = int.Parse(_value1) * 1000;
                    _value1 = dataIni["General"]["trop"]; // Mysql port 3306 + trop integer.
                    cOptions.MysqlPortNumber = 3306 + int.Parse(_value1);
                }
                catch (FormatException)
                {
                    Console.WriteLine("{0}: Bad Format", _value1);
                    return false;
                }
                catch (OverflowException)
                {
                    Console.WriteLine("{0}: Overflow", _value1);
                    return false;
                }

               
                Ready = true;
                return true;
            }
            catch (Exception exp)
            {
                cCreateLogFiles.ErrorLog($"loadGeneralFromIni(): {exp.ToString()}");               
            }
            return false;
        }
        #endregion
    }
}
