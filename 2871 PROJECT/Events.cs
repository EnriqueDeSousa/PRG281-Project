using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2871PROJECT
{

    //create enum
    public enum InventoryAction
    {
        Added,
        Removed,
        Updated,
        Loaded,
        Saved
    }

    public sealed class InventoryUpdatedEventArgs : EventArgs
    {
        public InventoryAction Action { get; }
        public Item Item { get; }
        public IReadOnlyCollection<Item> Snapshot { get; }
        public string Note { get; }

        public InventoryUpdatedEventArgs(InventoryAction action, Item item = null, IReadOnlyCollection<Item> snapshot = null, string note = null)
        {
            Action = action;
            Item = item;
            Snapshot = snapshot;
            Note = note;
        }
    }

    public sealed class DirectoryChangedEventArgs : EventArgs
    {
        public string FullPath { get; }
        public string OldFullPath { get; }
        public WatcherChangeTypes ChangeType { get; }

        public DirectoryChangedEventArgs(string fullPath, WatcherChangeTypes changeType, string oldFullPath = null)
        {
            FullPath = fullPath;
            ChangeType = changeType;
            OldFullPath = oldFullPath;
        }
    }

    [Flags]
    public enum WatcherChangeTypes
    {
        Created = 1,
        Changed = 2,
        Deleted = 4,
        Renamed = 8
    }
}
