using System;

namespace ConnectedDisconnected
{
    class Program
    {
        static void Main(string[] args)
        {
            // Show Connected Architecture
            Connected.Run();

            // Show Disconnected Architecture
            Disconnected.Run();
            Console.ReadLine();
        }
    }
}
