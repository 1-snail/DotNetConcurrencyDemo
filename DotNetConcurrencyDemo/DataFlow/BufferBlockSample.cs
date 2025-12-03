using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks.Dataflow;

namespace DotNetConcurrencyDemo.DataFlow
{
    public class BufferBlockSample
    {
        public static void Execute()
        {
             _ = AsynchronousReadWriteAsync();

        }

        /// <summary>
        /// 同步读取
        /// </summary>
        private static void SynchronousReadWrite()
        {
            // BufferBlock 是一种线程安全容器，先进先出
            var bufferBlock = new BufferBlock<int>();

            for (int i = 0; i < 3; i++)
            {
                bufferBlock.Post(i);  //写入到数据流块中 
            }


            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine(bufferBlock.Receive());  // 从块中读取
            }
        }

        /// <summary>
        /// 异步读取
        /// </summary>
        /// <returns></returns>
        private static async Task AsynchronousReadWriteAsync()
        {

            var bufferBlock = new BufferBlock<int>();
            for (int i = 0; i < 3; i++)
            {
               await bufferBlock.SendAsync(i);
            }

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine(await bufferBlock.ReceiveAsync());
            }
        }
    }
}
