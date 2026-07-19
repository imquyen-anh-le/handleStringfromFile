using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace so_nguyen_to
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Stopwatch total = Stopwatch.StartNew();

            string folder = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            string[] files = Directory.GetFiles(folder);

            var tasks = new List<Task<Dictionary<string, int>>>();

            foreach (string file in files)
            {
                tasks.Add(GroupByCountString(file));
            }

            Stopwatch swMerge = Stopwatch.StartNew();

            Dictionary<string, int>[] results = await Task.WhenAll(tasks);

            var top10str = results
                .SelectMany(x => x)
                .GroupBy(x => x.Key)
                .ToDictionary(x => x.Key, x => x.Sum(y => y.Value))
                .OrderByDescending(x => x.Value)
                .Take(10);

            swMerge.Stop();

            total.Stop();
            Console.WriteLine("\n");
            Console.WriteLine("Top 10 chuoi xuat hien nhieu nhat la : " + String.Join(";", top10str.Select(x => x.Key)));

            Console.WriteLine("\n========== PERFORMANCE ==========");
            Console.WriteLine($"Total Time   : {total.Elapsed.TotalSeconds:F2} s");

            Process process = Process.GetCurrentProcess();

            Console.WriteLine("\n========== MEMORY ==========");
            Console.WriteLine($"RAM        : {process.WorkingSet64 / 1024.0 / 1024.0:F2} MB");
        }

        public static async Task<Dictionary<string, int>> GroupByCountString(string filepath)
        {
            Stopwatch sw = Stopwatch.StartNew();

            StreamReader reader = new StreamReader(filepath);

            Dictionary<string, int> keyValuePairs =
                new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            string line;

            while ((line = await reader.ReadLineAsync()) != null)
            {
                for (int i = 0; i + 10 <= line.Length; i += 11)
                {
                    string key = line.Substring(i, 10);

                    if (keyValuePairs.TryGetValue(key, out int count))
                        keyValuePairs[key] = count + 1;
                    else
                        keyValuePairs.Add(key, 1);
                }
            }

            sw.Stop();

            Console.WriteLine($"Thoi gian thuc thi file {Path.GetFileName(filepath),-15} : {sw.ElapsedMilliseconds} ms");

            return keyValuePairs;
        }
    }
}