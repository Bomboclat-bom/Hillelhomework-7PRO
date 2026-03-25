using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillelhomework_7PRO
{
    public class ReceivingQueue
    {
        private Queue<string> _queue = new Queue<string>();

        public void AddProduct(string product)
        {
            _queue.Enqueue(product);
            Console.WriteLine($"[Queue] Received: {product} (total: {_queue.Count})");
        }

        public void ProcessNext()
        {
            if (_queue.Count == 0) { Console.WriteLine("[Queue] Queue is empty."); return; }
            string product = _queue.Dequeue();
            Console.WriteLine($"[Queue] Processing: {product} (remaining: {_queue.Count})");
        }

        public void ProcessAll()
        {
            Console.WriteLine("[Queue] Processing all items:");
            while (_queue.Count > 0) ProcessNext();
        }

        public void Peek()
        {
            if (_queue.Count > 0)
                Console.WriteLine($"[Queue] Next in line: {_queue.Peek()}");
        }
    }
}
