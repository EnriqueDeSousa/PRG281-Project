using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2871PROJECT

{

    //create class item
    public sealed class Item
    {
        public int ItemId { get; }
        public string Name { get; private set; }
        public int Quantity { get; private set; }
        public double Price { get; private set; }

        public Item(int itemId, string name, int quantity, double price)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.", nameof(name));
            if (quantity < 0) throw new ArgumentOutOfRangeException(nameof(quantity));
            if (price < 0) throw new ArgumentOutOfRangeException(nameof(price));

            ItemId = itemId;
            Name = name.Trim();
            Quantity = quantity;
            Price = price;
        }
    }
}
