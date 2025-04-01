using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase
{
    public class WaitCursorClass : IDisposable
    {
        private Thread? _thread;
        private bool _running = true;
        public WaitCursorClass(/*bool appStarting = false, bool applicationCursor = false*/)
        {
            _thread = new Thread(executor);
            _thread.Start();
            //Thread.Sleep(5000);
            // Wait
            // Cursor.Current = appStarting ? Cursors.AppStarting : Cursors.WaitCursor;
            //if (applicationCursor)
            //{
            Application.UseWaitCursor = true;
            //}
            Application.DoEvents();
        }

        public void Dispose()
        {
            _running = false;
            if (_thread!.IsAlive)
            {
                _thread.Join();
                //_thread!.Abort();
            }

            // Reset
            //Cursor.Current = Cursors.Default;
            Application.UseWaitCursor = false;
        }
        private void executor()
        {            
            try
            {
                while (_running)
                {
                    Application.DoEvents();
                    Thread.Sleep(100);
                    Application.DoEvents();
                }
            }
            catch (ThreadAbortException ex)
            {
                Debug.WriteLine($"Waiting thread: {ex.Message}");
            }
        }
    }
}