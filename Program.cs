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
            int nRobots = 3;
            int nDinos = 5;
            Robot[]? robots;
            Dinosaur[]? dinos;
            robots = new Robot[nRobots];

            for (int i = 0; i < nRobots; i++)
                robots[i] = new Robot($"robot{i}", buildingManager);
            
            dinos = new Dinosaur[nDinos];

            for (int i = 0; i < nDinos; i++)
                dinos[i] = new Dinosaur($"dino{i}", buildingManager);
            //tasks
            List<Task> WorkTask = new List<Task>();

            Console.WriteLine("Press ENTER to stop.");

            foreach (Robot r in robots)
                WorkTask.Add(r.AddComponent());

            foreach (Dinosaur d in dinos)
                WorkTask.Add(d.TakeComponent());

            Console.ReadLine();

            buildingManager.cts.Cancel();
            await Task.WhenAll(WorkTask);
            Console.WriteLine("Finished.");
        }
    }
}
