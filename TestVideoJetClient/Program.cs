using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestVideoJetClient
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var client = new VideoJetClient("192.168.226.36", 2300);

            if (await client.ConnectAsync())
            {
                var jobs = await client.GetJobListAsync();
                Console.WriteLine("Jobs: " + string.Join(", ", jobs));

                var fields = await client.GetJobFieldsAsync("ApplesJob");
                Console.WriteLine("Fields: " + string.Join(", ", fields));

                await client.SelectJobAssignAsync("ApplesJob", new Dictionary<string, string>
                {
                    {"Line 1", "First Line"},
                    {"Line 2", "Second Line"}
                });

                var state = await client.GetStateAsync();
                Console.WriteLine($"State={state.state}, Error={state.error}, Job={state.job}");
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
