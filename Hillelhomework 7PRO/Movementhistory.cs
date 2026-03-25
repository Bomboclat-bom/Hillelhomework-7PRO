using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillelhomework_7PRO
{
    public class MovementHistory
    {
        private LinkedList<string> _history = new LinkedList<string>();

        public void AddMovement(string location)
        {
            _history.AddLast(location);
            Console.WriteLine($"[History] Added to end: {location}");
        }

        public void InsertAfter(string existingLocation, string newLocation)
        {
            LinkedListNode<string> node = _history.Find(existingLocation);
            if (node != null)
            {
                _history.AddAfter(node, newLocation);
                Console.WriteLine($"[History] Inserted '{newLocation}' after '{existingLocation}'");
            }
            else
            {
                Console.WriteLine($"[History] '{existingLocation}' not found.");
            }
        }

        public void AddToStart(string location)
        {
            _history.AddFirst(location);
            Console.WriteLine($"[History] Added to start: {location}");
        }

        public void PrintHistory(string itemName)
        {
            Console.WriteLine($"\n[History] Movement of '{itemName}':");
            int step = 1;
            foreach (string location in _history)
                Console.WriteLine($"  {step++}. {location}");
        }
    }
}
