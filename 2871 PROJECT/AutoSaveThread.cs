using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _2871PROJECT
{
   
    /// Simple background thread that periodically saves inventory.
    
    public sealed partial class AutoSaveThread : IDisposable
    {
        private readonly IInventoryOperations _inventory;
        private readonly IInventoryPersistence _persistence;
        private readonly string _filePath;
        private readonly TimeSpan _interval;
        private Thread _thread;
        private bool _running;

        public AutoSaveThread(IInventoryOperations inventory,
                              IInventoryPersistence persistence,
                              string filePath,
                              TimeSpan? interval = null)
        {
            _inventory = inventory;
            _persistence = persistence;
            _filePath = filePath;
            _interval = interval ?? TimeSpan.FromMinutes(5); // aligns with plan
        }

        public void Start()
        {
            if (_running) return;
            _running = true;
            _thread = new Thread(Loop) { IsBackground = true, Name = "AutoSaveThread" };
            _thread.Start();
        }

        private void Loop()
        {
            while (_running)
            {
                try
                {
                    var snapshot = _inventory.GetAll();
                    _persistence.Save(snapshot, _filePath);
                }
                catch
                {
                    // swallow exceptions to avoid crashing background thread; log in real app.
                }
                finally
                {
                    var slept = 0;
                    while (_running && slept < _interval.TotalMilliseconds)
                    {
                        Thread.Sleep(500);
                        slept += 500;
                    }
                }
            }
        }

        public void Stop()
        {
            _running = false;
            _thread?.Join();
        }

        public void Dispose() => Stop();
    }
}
