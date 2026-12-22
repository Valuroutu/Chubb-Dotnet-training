using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    public class Engine
    {
        public void Start()
        {
            Console.WriteLine("Engine started");
        }

        public void Stop()
        {
            Console.WriteLine("Engine stopped");
        }
    }


    public class  Car
        {
            private Engine engine = new Engine();

        public void Start()
        {
            engine.Start();
            Console.WriteLine("Car started");
        }

        public void Stop()
        {
            engine.Stop();
            Console.WriteLine("Car stopped");
        }
    }
}
