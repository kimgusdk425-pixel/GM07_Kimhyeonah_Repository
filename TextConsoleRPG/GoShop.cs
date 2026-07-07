using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TextConsoleRPG
{
    internal class GoShop
    {
        public List<Item> shopItems = new List<Item>();
        public Shop()
        {
            shopItems.Add(new Potion() { Name = "포션", Price = 100 });
            shopItems.Add(new Weapon() { Name = "철검", Price = 1000 });
        }
        public void ShowShop(Player player)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("어서오세요!!");
                Console.WriteLine("명령하지마라 천천히 간다");
                Console.WriteLine();


                Console.WriteLine("===== 상점 =====");

                Console.WriteLine("뭘 원하시져 번호를 눌러주쇼");
                Console.WriteLine("1. [구매] 2. [판매] 3. [나가기]");
                Console.Write("선택 : ");

                if (!int.TryParse(Console.ReadLine(), out int input))
                {
                    Console.WriteLine("숫자를 입력하세요!");
                    Console.ReadLine();
                    continue;
                }

                if (input == 1)
                {
                    BuyMenu(player);
                }
                else if (input == 2)
                {
                    SellMenu(player);
                }
                else if (input == 3)
                {
                    Console.WriteLine("상점을 나갑니다.");
                    break;
                }
                else
                {
                    continue;
                }
            }
        }
        //구매 
        public void BuyMenu(Player player)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("뭘 살려고??");
                Console.WriteLine($"보유 골드: {player.Gold}G");
                Console.WriteLine("=== 구매 목록 ===");

                for (int i = 0; i < shopItems.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {shopItems[i].Name} - {shopItems[i].Price}G");
                }

                Console.Write("0. 뒤로가기 ");
                Console.WriteLine("====================");

                Console.WriteLine("번호 입력 : ");
                if (!int.TryParse(Console.ReadLine(), out int input))
                {
                    Console.WriteLine("숫자를 입력하세요!");
                    Console.ReadLine();
                    continue;
                }
                if (input == 0) return;
                if (input < 1 || input > shopItems.Count)
                {
                    return;
                }

                Item item = shopItems[input - 1];

                if (player.Gold < item.Price)
                {
                    Console.WriteLine("돈이 부족합니다!");
                    Console.ReadLine();
                    return;
                }

                player.Gold -= item.Price;
                player.inventory.AddItem(item);

                Console.WriteLine($"{item.Name} 구매 완료!");
                Console.WriteLine($"현재 골드: {player.Gold}G");

                Console.ReadLine();
            }

        }

        //판매
        public void SellMenu(Player player)
        {
            Console.Clear();
            Console.WriteLine("===== 판매 =====");


        }

    }
}
}
