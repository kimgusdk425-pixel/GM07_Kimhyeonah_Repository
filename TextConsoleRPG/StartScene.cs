using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text;

namespace TextConsoleRPG
{
    internal class StartScene
    {
        public void Start()
        {
            while (true)
            {
                Thread.Sleep(500);
                Console.Clear();
                Console.WriteLine("게임에 들어왔습니다");
                Console.WriteLine("===================");
                Console.WriteLine();
                Console.WriteLine("게임 제목!!");
                Console.WriteLine();
                Console.WriteLine("===================");
                Console.WriteLine("번호를 입력해주세요!");
                Console.WriteLine("1. 시작 2. 종료");

                if (!int.TryParse(Console.ReadLine(), out int input))
                {
                    Console.WriteLine("숫자를 입력하세요!!");
                    continue;
                }
                if (input == 1)
                {
                    Console.WriteLine("게임을 시작합니다");
                    Console.Write("당신의 이름을 입력해주세요 : ");
                    string playerName = Console.ReadLine();
                    Console.WriteLine($"행운을 빕니다. {playerName}!");
                }
                else if (input == 2)
                {
                    Console.WriteLine("게임을 종료합니다. 안녕!!");
                    break; //나중에 종료하겠습니까?도 넣기
                }
                else if (input <= 0 || input > 2)
                {
                    Console.WriteLine("아무 일도 일어나지 않는다..");
                    continue;
                }
            }
        }
    }
}
