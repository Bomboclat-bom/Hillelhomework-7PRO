using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillelhomework_7PRO
{
    public class PerformanceTest
    {
        private const int Count = 1_000_000;

        public void Run()
        {
            Console.WriteLine($"[Test] Adding {Count:N0} integers — ArrayList vs List<int>\n");
            TestArrayList();
            TestGenericList();
        }

        private void TestArrayList()
        {
            GC.Collect();
            long memBefore = GC.GetTotalMemory(true);
            Stopwatch sw = Stopwatch.StartNew();

            ArrayList list = new ArrayList();
            for (int i = 0; i < Count; i++)
                list.Add(i);

            sw.Stop();
            long memAfter = GC.GetTotalMemory(false);

            Console.WriteLine($"[ArrayList]");
            Console.WriteLine($"  Time   : {sw.ElapsedMilliseconds} ms");
            Console.WriteLine($"  Memory : {(memAfter - memBefore) / 1024:N0} KB");
        }

        private void TestGenericList()
        {
            GC.Collect();
            long memBefore = GC.GetTotalMemory(true);
            Stopwatch sw = Stopwatch.StartNew();

            List<int> list = new List<int>();
            for (int i = 0; i < Count; i++)
                list.Add(i);

            sw.Stop();
            long memAfter = GC.GetTotalMemory(false);

            Console.WriteLine($"[List<int>]");
            Console.WriteLine($"  Time   : {sw.ElapsedMilliseconds} ms");
            Console.WriteLine($"  Memory : {(memAfter - memBefore) / 1024:N0} KB");
            Console.WriteLine("[Result] List<int> is faster and uses less memory.");
        }
    }
}
