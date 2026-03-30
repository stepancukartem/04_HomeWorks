namespace _04_HomeWorks
{
    class TextStats
    {
        public static int words = 0;
        public static int lines = 0;
        public static int punctuation = 0;
    }

    class FileProcessor
    {
        int localWords;
        int localLines;
        int localPunctuation;

        public int Words { get { return localWords; } }
        public int Lines { get { return localLines; } }
        public int Punctuation { get { return localPunctuation; } }

        public void AnalyzeFile(object? obj)
        {
            string path = (string)obj!;

            string text = File.ReadAllText(path);

            int lines = File.ReadAllLines(path).Length;

            int words = text
                .Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                .Length;

            char[] separators =
            { '.', ',', ':', ';', '-', '—', '!', '?', '"', '«', '»', '(', ')', '{', '}', '[', ']', '<', '>', '/' };

            int punctuation = text.Count(c => separators.Contains(c));

            lock (this)
            {
                localWords += words;
                localLines += lines;
                localPunctuation += punctuation;
            }

            Console.WriteLine($"{Path.GetFileName(path)} -> W:{words} L:{lines} P:{punctuation}");
        }
    }

    static class GlobalStats
    {
        static int words;
        static int lines;
        static int punctuation;

        public static int Words { get { return words; } }
        public static int Lines { get { return lines; } }
        public static int Punctuation { get { return punctuation; } }

        public static void Add(int w, int l, int p)
        {
            lock (typeof(GlobalStats))
            {
                words += w;
                lines += l;
                punctuation += p;
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            string root = @$"{Environment.GetFolderPath(Environment.SpecialFolder.Desktop)}\Test";

            string[] files = Directory.GetFiles(root, "*.txt");

            Thread[] threads = new Thread[files.Length];

            FileProcessor processor = new FileProcessor();

            for (int i = 0; i < threads.Length; i++)
            {
                threads[i] = new Thread(processor.AnalyzeFile);
                threads[i].Start(files[i]);
            }

            for (int i = 0; i < threads.Length; i++)
            {
                threads[i].Join();
            }

            Console.WriteLine("\n=== RESULT ===");
            Console.WriteLine($"Words: {processor.Words}");
            Console.WriteLine($"Lines: {processor.Lines}");
            Console.WriteLine($"Punctuation: {processor.Punctuation}");
        }
    }
}