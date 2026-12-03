using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2871PROJECT
{
    public class DuplicateItemException : Exception
    {
        public DuplicateItemException()
            : base("There is already an item with this ID/name") { }
    }

    public class ItemNotFoundException : Exception
    {
        public ItemNotFoundException()
            : base("This description does not match any of the items in the inventory.") { }
    }

    public class UnauthorizedActionException : Exception
    {
        public UnauthorizedActionException(string message) : base(message) { }
    }
}
