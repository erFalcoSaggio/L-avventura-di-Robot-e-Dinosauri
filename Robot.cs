using System;
using System.Collections.Generic;
using System.Text;

namespace L_avventura_di_Robot_e_Dinosauri
{
    internal class Robot
    {
        string name;
        BuildingManager buildingManager;
        public Robot(string name, BuildingManager bm) { this.name = name; buildingManager = bm; }
        public async Task AddComponent(string component)
        {
            try
            {
                await buildingManager.mutex.WaitAsync(buildingManager.cts.Token);
                await Task.Delay(Random.Shared.Next(500), buildingManager.cts.Token);
                buildingManager.queueComponents.Enqueue(component);
                Console.WriteLine($"{name} is adding component {component} to the queue.");
            }
            finally
            {
                buildingManager.mutex.Release();
            }
        }
    }
}
