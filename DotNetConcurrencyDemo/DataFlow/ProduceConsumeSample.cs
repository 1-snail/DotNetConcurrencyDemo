using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace DotNetConcurrencyDemo.DataFlow
{
    public class ProduceConsumeSample
    {
        public static async Task Execute()
        {
            var buffer = new BufferBlock<byte[]>();
            var cousumerTask = ConsumeAsync(buffer);
            Produce(buffer);

            var byteProcessed = await cousumerTask;

            Console.WriteLine($"byteProcessed: {byteProcessed} byte.");
        }

        private static void Produce(ITargetBlock<byte[]> target)
        {
            var rand = new Random();
            for (int i = 0; i < 100; i++)
            {
                var buffer = new byte[1024];

                rand.NextBytes(buffer);

                target.Post(buffer);
            }

            target.Complete();
        }

        private static async Task<int> ConsumeAsync(ISourceBlock<byte[]> source)
        {
            int byteProcessed = 0;
            /* OutputAvailableAsync() : 
             *  缓冲区中还有数据，--> true
             *  缓冲区中没有数据，或者任务完成，--> false
             */
            

            while (await source.OutputAvailableAsync()) 
            {
                //异步接受数据
                /*ReceiveAsync():
                 *  有数据 --> 立刻返回数据
                 *  没数据 --> 等待指导数据来，或者流完成
                 *  流完成 --> 抛出 InvalidOperationException
                 */
                byte[] data = await source.ReceiveAsync(); //等待数据

                byteProcessed += data.Length;
            }
            return byteProcessed;
        }
    }
}
