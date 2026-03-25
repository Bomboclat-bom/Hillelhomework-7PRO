using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillelhomework_7PRO
{
    public class ProductCatalog
    {
        private Dictionary<int, string> _products = new Dictionary<int, string>();
        private SortedList<int, string> _vipClients = new SortedList<int, string>();

        public void AddProduct(int barcode, string name)
        {
            if (_products.TryAdd(barcode, name))
                Console.WriteLine($"[Catalog] Added: {barcode} → {name}");
            else
                Console.WriteLine($"[Catalog] Barcode {barcode} already exists.");
        }

        public void FindProduct(int barcode)
        {
            if (_products.TryGetValue(barcode, out string name))
                Console.WriteLine($"[Catalog] Found: {barcode} → {name}");
            else
                Console.WriteLine($"[Catalog] Barcode {barcode} not found.");
        }

        public void PrintAllProducts()
        {
            Console.WriteLine("[Catalog] All products:");
            foreach (KeyValuePair<int, string> entry in _products)
                Console.WriteLine($"  {entry.Key} → {entry.Value}");
        }

        public void AddVipClient(int clientId, string name)
        {
            if (!_vipClients.ContainsKey(clientId))
            {
                _vipClients.Add(clientId, name);
                Console.WriteLine($"[VIP] Added: ID={clientId} → {name}");
            }
            else
            {
                Console.WriteLine($"[VIP] Client ID={clientId} already exists.");
            }
        }

        public void PrintVipReport()
        {
            Console.WriteLine("\n[VIP] Client report (sorted by ID):");
            foreach (KeyValuePair<int, string> entry in _vipClients)
                Console.WriteLine($"  ID={entry.Key} → {entry.Value}");
        }
    }
}
