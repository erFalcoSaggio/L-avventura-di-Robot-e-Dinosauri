using System;
using System.Collections;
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
            await Task.Delay(Random.Shared.Next(200, 600), buildingManager.cts.Token);
            while (true)
            {
                try
                {
                    await buildingManager.mutex.WaitAsync(buildingManager.cts.Token);
                    try
                    {
                        if (buildingManager.queueComponents.Count == 0)
                        {
                            await Task.Delay(100, buildingManager.cts.Token);
                            continue;
                        }
                        string item = buildingManager.queueComponents.Dequeue();
                        Console.WriteLine($"[DINO] {this.name} take {item}");

                        await Task.Delay(500, buildingManager.cts.Token);

                        await buildingManager.mutexStack.WaitAsync(buildingManager.cts.Token);
                        try
                        {
                            buildingManager.stackComponentsToBuild.Push(item);
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine($"[DINO] {this.name} is building with {item}..");
                            Console.ForegroundColor = ConsoleColor.White;

                            if (buildingManager.stackComponentsToBuild.Count == 5)
                            {
                                buildingManager.stackComponentsToBuild.Clear();
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("PORTALE BUILT!!");
                                Console.ForegroundColor = ConsoleColor.White;
                            }
                        }
                        finally
                        {
                            buildingManager.mutexStack.Release();
                        }
                    }
                    finally
                    {
                        buildingManager.mutex.Release(); 
                    }
                }
                catch (OperationCanceledException)
                {
                    Console.WriteLine("Dinosaur stopped.");
                    break;
                }
            } 
        }
    }
}
