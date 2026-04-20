internal class Program
{
    private static async Task Main(string[] args)
    {
        // Async - doing stuff at the same time
        // await - how work is scheduled
        // Thread - how work runs, amount of workers
        // runs code independently - concurrent work
        //
        //Thread t = new Thread(Increment);
        //t.Start();

        //Thread tt = new Thread(Increment);
        //tt.Start();

        //tt.Join(); //await

        //Console.WriteLine("Main thread is running...");

        Task task = Task.Run(() =>
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"Task:{i}");
                Task.Delay(500).Wait();
            }
        });

        await task;
        Console.WriteLine("done");
    }

    public static void Increment()
    {
        for (int i = 0; i < 1000000; i++)
        {
            
        }
    }
}