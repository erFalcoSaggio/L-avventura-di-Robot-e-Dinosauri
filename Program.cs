using QueueLibrary;
using StackLibrary;
using System.Reflection.PortableExecutable;
namespace L_avventura_di_Robot_e_Dinosauri
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("-- L'avventura dei Robot e dei Dinosauri --");
            Console.WriteLine("     ,     ,\r\n    (\\____/)\r\n     (_oo_)\r\n       (O)\r\n     __||__    \\)\r\n  []/______\\[] /\r\n  / \\______/ \\/\r\n /    /__\\\r\n(\\   /____\\\r\n");
            Console.Write("               __\r\n              / _)\r\n     _.----._/ /\r\n    /         /\r\n __/ (  | (  |\r\n/__.-'|_|--|_|\r\n");
            BuildingManager buildingManager = new BuildingManager();
            Robot robot = new Robot("Robo", buildingManager);
            Dinosaur dinosaur = new Dinosaur("Dino", buildingManager);
            Task robotTask = Task.Run(async () =>
            {
                int i = 0;

                try
                {
                    while (!buildingManager.cts.Token.IsCancellationRequested)
                    {
                        await robot.AddComponent("Component-" + (++i));
                        await Task.Delay(300, buildingManager.cts.Token);
                    }
                }
                catch (OperationCanceledException)
                {
                    Console.WriteLine("Robot stopped.");
                }
            });

            Task dinosaurTask = Task.Run(async () =>
            {
                try
                {
                    while (!buildingManager.cts.Token.IsCancellationRequested)
                    {
                        await dinosaur.TakeComponent();
                        await Task.Delay(300, buildingManager.cts.Token);
                    }
                }
                catch (OperationCanceledException)
                {
                    Console.WriteLine("Dinosaur stopped.");
                }
            });
            await Task.WhenAll(robotTask, dinosaurTask);
            Console.WriteLine("Finished.");
        }
    }
}
