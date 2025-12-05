using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace DotNetConcurrencyDemo.DataFlow
{
    public  class DataflowReversedWords
    {
        public static void Execute()
        {
            _ = CreatePipleLine();
        }

        public static async Task CreatePipleLine()
        {
            // 创建数据流块（从 Web 下载该书的文本）
            var downloadString = new TransformBlock<string, string>(async url =>
            {
                Console.WriteLine($"Downloading {url}");

                return await new HttpClient(new HttpClientHandler { AutomaticDecompression = System.Net.DecompressionMethods.GZip })
                .GetStringAsync(url);
            });
            // 文字处理块（将该书的文本分成单词的数组）
            var createWordList = new TransformBlock<string, string[]>(text =>
            {
                char[] toekns = text.Select(c => char.IsLetter(c) ? c : ' ').ToArray();

                text = new string(toekns);

                return text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); 
            });
            // 过滤块（删除短词和单词数组中的重复项）
            var filterWordList = new TransformBlock<string[], string[]>(words =>
            {
                Console.WriteLine("Filter word list...");
                return words.Where(words => words.Length > 3)
                .Distinct()
                .ToArray();
            });
            // 查找经过筛选的单词数组集合中所有将字母反转后仍在单词数组中出现的单词。
            var findReverseWords = new TransformManyBlock<string[], string>(words =>
            {
                Console.WriteLine("Finding reversed words...");
                var wordSet = new HashSet<string>(words);
                return words.AsParallel()
                .Select(word => new { Word = word, Reverse = new string(word.Reverse().ToArray()) })
                .Where(x => x.Word != x.Reverse && wordSet.Contains(x.Reverse))
                .Select(x => x.Word);

            });
            // 向控制台显示单词及对应的倒序词
            var printReversedWords = new ActionBlock<string>(reversedWord =>
            {
                Console.WriteLine($"Found reversed words {reversedWord}/{new string(reversedWord.Reverse().ToArray())}"); ;
            });


            //形成管道
            // PropagateCompletion = true,管道中成功或者失败的块都会通知下一个管道完成（上一个块成功或失败，都会让下一个块也变成完成状态（当前块空闲））
            var linkOptions = new DataflowLinkOptions { PropagateCompletion = true };
            downloadString.LinkTo(createWordList, linkOptions);
            createWordList.LinkTo(filterWordList, linkOptions);
            filterWordList.LinkTo(findReverseWords, linkOptions);
            findReverseWords.LinkTo(printReversedWords, linkOptions);


            //添加数据到管道中
            downloadString.Post("http://www.gutenberg.org/cache/epub/16452/pg16452.txt");

            //将管道头标志为完成
            downloadString.Complete();

            //等待管道最后一个块完成
            printReversedWords.Completion.Wait();

            Console.WriteLine("execute done");

        }
    }
}
