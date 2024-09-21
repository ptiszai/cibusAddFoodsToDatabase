using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace cibusAddFoodsToDatabase.core
{
	static public class cCreateLogFiles
	{
        #region private variables
        static private string? sLogFormat;
        static private string? logFile;
        static private  Mutex? mutex;
        static private int? consol;
        #endregion
        #region private functions  
        static private void logformat()
        {
            sLogFormat = DateTime.Now.ToShortDateString().ToString() + " " + DateTime.Now.ToLongTimeString().ToString() + " ::: ";
            string sYear = DateTime.Now.Year.ToString();
            string sMonth = DateTime.Now.Month.ToString();
            string sDay = DateTime.Now.Day.ToString();
            mutex = new Mutex(true);
        }

        //---------------------------------------------------
        static long GetFileSize(string FilePath)
        {
            //if you don't have permission to the folder, Directory.Exists will return False
            if (!Directory.Exists(Path.GetDirectoryName(FilePath)))
            {
                if (consol == 1)
                {
                    Console.WriteLine("Permission denied");
                }
                return -1;
            }
            else 
            if (File.Exists(FilePath))
            {
                return new FileInfo(FilePath).Length;
            }
            return 0;
        }
        #endregion
        #region public functions        
        //---------------------------------------------------
        static public void Init(string sPathName, int console = 0)
		{
            logformat();
            logFile = sPathName;
            consol = console;
            mutex = new Mutex();
            //sErrorTime = sYear+sMonth+sDay;
        }

        //---------------------------------------------------
        static public void ErrorLog(string sErrMsg_a, bool Log_info_tofile_a = true)
        {
           /* if (consol == 1)
            {
                Console.WriteLine(sErrMsg_a);
            }
            else
            {   */         
                try
                {
                    if (Log_info_tofile_a)
                    {
                        if (mutex!.WaitOne(2000)) // 2 sec
                        {
                            logformat();
                            StreamWriter sw = new StreamWriter(logFile!, true);
                            sw.WriteLine("ERROR: " + sLogFormat + sErrMsg_a);
                            sw.Flush();
                            sw.Close();
                            mutex.ReleaseMutex();
                        }                        
                    }
                Debug.WriteLine(sErrMsg_a);
                /* else
                 {
                     throw new Exception("mutex time out in the CreateLogFiles.ErrorLog!");
                 }*/
            }
                catch (Exception exp)
                {
                    Debug.WriteLine($"ERROR: {0}", exp.Message);
                }
           // }            
		}

        //---------------------------------------------------
        static public void InfoLog(string sInfoMsg_a, bool Log_info_tofile_a = true)
        {
            /* if (consol == 1)
             {
                 Debug.WriteLine(sInfoMsg);
             }
             else
             {*/
            try
            {
                    if (Log_info_tofile_a)
                    {
                        if (mutex!.WaitOne(2000)) // 2 sec
                        {
                            logformat();
                            StreamWriter? sw = new StreamWriter(logFile!, true);
                            sw.WriteLine("INFO : " + sLogFormat + sInfoMsg_a);
                            sw.Flush();
                            sw.Close();
                            mutex!.ReleaseMutex();
                        }
                    }
                Debug.WriteLine(sInfoMsg_a);
                /*  else
                  {
                      throw new Exception("mutex time out in the CreateLogFiles.InfoLog!");
                  }*/
            }
            catch (Exception exp)
            {
                Debug.WriteLine("ERROR: {0}", exp.Message);
            }
            //}
        }

        //---------------------------------------------------
        static public void ArchiveLogFile(int fileSize, string newArchFilename, string directory)
        {
            try
            {
                long _fsize = GetFileSize(logFile!);
                if (_fsize < 0)
                {
                    return;
                }
                else
                if (_fsize < fileSize)
                {
                    return;
                }
                if (mutex!.WaitOne(2000)) // 2 sec
                {
                    string[] _flist = Directory.GetFiles(directory);
                    string? _ext;
                    int? _ext_number = -1;
                    int? _ext_number_end = -1; ;
                    foreach (string _file in _flist)
                    {
                        if ((_file != null) && (_file != ""))
                        {
                            _ext = Path.GetExtension(directory + "//" + _file);
                            _ext = _ext.Substring(1, _ext.Length - 1);
                            try
                            {
                                _ext_number = Int32.Parse(_ext);                               
                            }
                            catch (FormatException)
                            {
                                continue;
                            }
                            catch (OverflowException)
                            {
                                continue;
                            }
                            if (_ext_number_end < _ext_number)
                            {
                                _ext_number_end = _ext_number;
                            }
                        }
                    }
                    if (_ext_number_end < 0)
                    {
                        _ext_number_end = 1;
                    }
                    else
                    if (_ext_number_end > 255)
                    {
                        _ext_number_end = 1;
                    }
                    else
                    {
                        _ext_number_end++;
                    }
                    string? _archiveFile = directory + "\\" + newArchFilename + "." + _ext_number_end.ToString();
                    File.Move(logFile, _archiveFile);
                   // File.Delete(logFile);
                    InfoLog("Archive log file to " + _archiveFile);
                    mutex.ReleaseMutex();
                }
            }
            catch (Exception e)
            {
                if (consol == 1)
                {
                    Debug.WriteLine("The process failed: {0}", e.ToString());
                }
            }
        }
        #endregion
    }
}
