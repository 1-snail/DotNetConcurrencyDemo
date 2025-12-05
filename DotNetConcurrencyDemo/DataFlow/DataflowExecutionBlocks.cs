using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace DotNetConcurrencyDemo.DataFlow
{
    public class DataflowExecutionBlocks
    {
        public static async Task Execute()
        {
            string tempFile = Path.GetTempFileName();

            // 写入随机数据到文件中
            using(var fileStream = File.OpenWrite(tempFile))
            {
                Random random = new Random();
                byte[] data = new byte[1024];
                random.NextBytes(data);
                fileStream.Write(data,0,data.Length);
            }

            //创建 数据流块
            var printResult = new ActionBlock<int>(zeroBytesRead =>
            {
                Console.WriteLine($"{Path.GetFileName(tempFile)}: {zeroBytesRead} bytes");
            });
            // 创建转换块
            var countBytes = new TransformBlock<string, int>(CountBytes);

            // 连接数据流块
            countBytes.LinkTo(printResult);

            // 创建一个ActionBlock的后续任务
            countBytes.Completion.ContinueWith(_=> printResult.Complete());

            countBytes.Post(tempFile);
            // 等待 printResult 完成
            countBytes.Complete();  //对源头块设置完成

            await printResult.Completion;

            //删除临时文件
            File.Delete(tempFile);

        }

        static int CountBytes(string path)
        {
            byte[] buffer = new byte[1024];
            int totalZeroBytesRead = 0;
            using(var fileStream = File.OpenRead(path))
            {
                int bytesRead = 0;
                do
                {
                    bytesRead = fileStream.Read(buffer,0,buffer.Length);
                    totalZeroBytesRead += buffer.Count(b => b==0);
                }while(bytesRead>0);
            }
            return totalZeroBytesRead;
        }




    }
}
