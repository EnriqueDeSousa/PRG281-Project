using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2871PROJECT
{
    /// <summary>
    /// Contract for inventory operations (IDisposable aligns with your plan).
    /// </summary>
    public interface IInventoryOperations : IDisposable
    {
        event InventoryUpdateHandler OnInventoryUpdated;

        void AddItem();
        void RemoveItem();
        void ViewItems();
        void SearchItem();
        IEnumerable<Item> GetAll();
    }

    /// <summary>
    /// Persistence boundary for saving/loading inventory to storage.
    /// </summary>
    public interface IInventoryPersistence
    {
        void Save(IEnumerable<Item> items, string filePath);
        List<Item> Load(string filePath);
    }

    /// <summary>
    /// Simple auth boundary for login and role-based checks.
    /// </summary>
    //public interface IAuthorizationService
    //{
    //    AuthResult Authenticate(string username, string password);
    //    bool Authorize(UserRole role, InventoryPermission permission);
    //}

    //public interface ICredentialProvider
    //{
    //    /// <summary>Load credentials (e.g., from a secure config file).</summary>
    //    List<UserCredential> Load();
    //}

    /// <summary>
    /// Handler signature for inventory updates (add/remove/update).
    /// </summary>
    public delegate void InventoryUpdateHandler(object sender, InventoryUpdatedEventArgs e);

    /// <summary>
    /// Directory monitor event handler (for Milestone 2: Directory Monitoring).
    /// </summary>
    public delegate void DirectoryChangedHandler(object sender, DirectoryChangedEventArgs e);
}
