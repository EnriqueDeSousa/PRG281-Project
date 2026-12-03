//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace _2871PROJECT
//{
//    public sealed class JsonInventoryPersistence : IInventoryPersistence
//    {
//        private readonly JsonSerializerOptions _options = new()
//        {
//            WriteIndented = true,
//            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
//        };

//        public void Save(IEnumerable<Item> items, string filePath)
//        {
//            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
//            var json = JsonSerializer.Serialize(items, _options);
//            File.WriteAllText(filePath, json);
//        }

//        public List<Item> Load(string filePath)
//        {
//            if (!File.Exists(filePath)) return new List<Item>();
//            var json = File.ReadAllText(filePath);
//            try
//            {
//                var items = JsonSerializer.Deserialize<List<Item>>(json, _options);
//                return items ?? new List<Item>();
//            }
//            catch (JsonException ex)
//            {
//                throw new FormatException("Inventory file is not in a valid JSON format.", ex);
//            }
//        }
//    }

//}
