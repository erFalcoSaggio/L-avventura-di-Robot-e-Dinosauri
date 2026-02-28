using System;
using System.Collections.Generic;
using System.Text;

namespace L_avventura_di_Robot_e_Dinosauri
{
    internal class Dinosaur
    {
        string name;
        BuildingManager buildingManager;
        public Dinosaur(string name, BuildingManager buildingManager)
        {
            this.name = name;
            this.buildingManager = buildingManager;
        }
        public async Task TakeComponent()
        {
            await buildingManager.mutex.WaitAsync(buildingManager.cts.Token);
            try
            {
                if (buildingManager.queueComponents.Count == 0)
                {
                    Console.WriteLine($"{name} found no components in the queue.");
                    return;
                }
                if (buildingManager.queueComponents.Count > 0)
                {
                    string component = buildingManager.queueComponents.Dequeue();
                    Console.WriteLine($"{name} took component {component} from the queue.");
                    buildingManager.stackComponentsToBuild.Push(component);
                    Console.WriteLine($"{name} added component {component} to the stack of components to build.");
                    if (buildingManager.stackComponentsToBuild.Count > BuildingManager.buildingLimit)
                    {
                        Console.WriteLine($"{name} has reached the building limit. Cannot add more components to the stack.");
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"BUILT SUCCESSFULLY.");
                        Console.ForegroundColor = ConsoleColor.White;
                        buildingManager.cts.Cancel();
                    }
                }
                else
                {
                    Console.WriteLine($"{name} found no components in the queue.");
                }
            }
            finally
            {
                buildingManager.mutex.Release();
            }
        }
    }
}
