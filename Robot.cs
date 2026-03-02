using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace L_avventura_di_Robot_e_Dinosauri
{
    internal class Robot
    {
        string name;
        BuildingManager buildingManager;
        int s = 0;  
        public Robot(string name, BuildingManager bm) { this.name = name; buildingManager = bm; }
        public async Task AddComponent()
        {
            try
            {
                while (true)
                {

                    await Task.Delay(Random.Shared.Next(500, 650), buildingManager.cts.Token);

                    await buildingManager.mutex.WaitAsync(buildingManager.cts.Token);

                    try
                    {
                        string matieral = GenerateMaterials() + (++s);
                        buildingManager.queueComponents.Enqueue(matieral);
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"[ROBOT] {this.name} is generating {matieral}..");
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    finally
                    {
                        buildingManager.mutex.Release();
                    }
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"[DINO] {this.name} stopped.");
            }

        }

        private string GenerateMaterials()
        {
            int n = Random.Shared.Next(1, 5);

            switch (n)
            {
                case 1:
                    return "Iron";
                case 2:
                    return "Bridge";
                case 3:
                    return "Grass";
                case 4:
                    return "Rock";
                default:
                    return "";
            }
        }

    }
}
