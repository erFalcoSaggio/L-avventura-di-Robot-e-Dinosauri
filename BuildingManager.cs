using System;
using System.Collections.Generic;
using System.Text;

namespace L_avventura_di_Robot_e_Dinosauri
{
    internal class BuildingManager
    {
        public SemaphoreSlim mutex = new SemaphoreSlim(1);
        public SemaphoreSlim mutexStack = new SemaphoreSlim(1);
        public const int buildingLimit = 3;
        public Queue<string> queueComponents;
        public Stack<string> stackComponentsToBuild;
        public CancellationTokenSource cts = new CancellationTokenSource();
        CancellationToken token;
        public BuildingManager()
        {
            queueComponents = new Queue<string>();
            stackComponentsToBuild = new Stack<string>();
            token = cts.Token;
        }
    }
}
