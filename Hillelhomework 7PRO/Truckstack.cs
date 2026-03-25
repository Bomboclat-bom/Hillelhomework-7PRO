using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillelhomework_7PRO
{
    public class TruckStack
    {
        private Stack<string> _stack = new Stack<string>();

        public void LoadProduct(string product)
        {
            _stack.Push(product);
            Console.WriteLine($"[Stack] Loaded: {product} (total: {_stack.Count})");
        }

        public void UnloadNext()
        {
            if (_stack.Count == 0) { Console.WriteLine("[Stack] Truck is empty."); return; }
            string product = _stack.Pop();
            Console.WriteLine($"[Stack] Unloaded: {product} (remaining: {_stack.Count})");
        }

        public void UnloadAll()
        {
            Console.WriteLine("\n[Stack] Unloading truck (LIFO):");
            while (_stack.Count > 0) UnloadNext();
        }

        public void PeekTop()
        {
            if (_stack.Count > 0)
                Console.WriteLine($"[Stack] Top item: {_stack.Peek()}");
        }
    }
}
