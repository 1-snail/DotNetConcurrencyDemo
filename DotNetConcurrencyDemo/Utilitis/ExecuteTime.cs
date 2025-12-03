using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace DotNetConcurrencyDemo.Utilitis
{

    public class ExecuteTime : IDisposable
    {
        private readonly string _methodName;
        private readonly Stopwatch stopwatch;
        public ExecuteTime(string methodName)
        {
            _methodName = methodName;
            stopwatch = Stopwatch.StartNew();
        }

        public void Dispose()
        {
            stopwatch.Stop();
            System.Console.WriteLine($"{_methodName} 用时 {stopwatch.ElapsedMilliseconds} ms");
        }
    }
}
