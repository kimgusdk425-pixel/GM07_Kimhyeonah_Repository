using System.Text;

namespace TextConsoleRPG
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            StartScene startScene = new StartScene();
            startScene.Start();
        }
    }
}
