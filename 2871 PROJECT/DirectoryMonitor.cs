using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2871PROJECT
{
    public sealed class DirectoryMonitor : IDisposable
    {
        private readonly FileSystemWatcher _watcher;

        public event DirectoryChangedHandler OnDirectoryChanged;

        public DirectoryMonitor(string directoryPath, string filter = "*.json")
        {
            Directory.CreateDirectory(directoryPath);
            _watcher = new FileSystemWatcher(directoryPath, filter)
            {
                EnableRaisingEvents = true,
                IncludeSubdirectories = false,
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size
            };

            _watcher.Created += (_, e) => Raise(e.FullPath, WatcherChangeTypes.Created);
            _watcher.Changed += (_, e) => Raise(e.FullPath, WatcherChangeTypes.Changed);
            _watcher.Deleted += (_, e) => Raise(e.FullPath, WatcherChangeTypes.Deleted);
            _watcher.Renamed += (_, e) => Raise(e.FullPath, WatcherChangeTypes.Renamed, e.OldFullPath);
        }

        private void Raise(string path, WatcherChangeTypes type, string oldPath = null)
        {
            OnDirectoryChanged?.Invoke(this, new DirectoryChangedEventArgs(path, type, oldPath));
        }

        public void Dispose() => _watcher.Dispose();
    }
}


