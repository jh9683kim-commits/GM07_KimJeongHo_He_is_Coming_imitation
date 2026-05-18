


internal class Shop
{

    private Dictionary<int, Item> shopItems = new Dictionary<int, Item>();

    public Shop()
    {
        shopItems.Add(1, new Weapon("낡은 칼", 50, 5));
        shopItems.Add(2,new Weapon("녹슨 검", 80, 7));
        shopItems.Add(3, new Armor("낡은 갑옷", 70, 3));
        shopItems.Add(4,new Armor("가죽 갑옷", 100, 5));
        shopItems.Add(5, new Accessory("괜찮은 반지", 100, 2, 1));
        shopItems.Add(6,new Berries("오랭열매", 30, BerryEffectType.Heal, 20));
        shopItems.Add(7,new Berries("힘의열매", 50, BerryEffectType.AttackUp, 3));
        shopItems.Add(8,new Berries("단단열매", 50, BerryEffectType.DefenseUp, 3));
        shopItems.Add(9,new Berries("치료열매", 60, BerryEffectType.CureStatus, 0));
    }

    public void OpenShop(Player player)
    {
        Console.Clear();

        Console.WriteLine("======================================");
        Console.WriteLine("=========상점에 도착했습니다==========");
        Console.WriteLine("======================================");
        Console.WriteLine($"현재 골드: {player.Gold}G");
        Console.WriteLine();

        foreach (var item in shopItems)
        {
            Console.Write($"{item.Key}. ");
            item.Value.PrintInfo();
        }

        Console.WriteLine("0. 뒤로");
        Console.WriteLine();
        Console.Write("구매할 아이템 번호를 입력하세요: ");

        string input = Console.ReadLine();

        if (input == "0")
        {
            Console.WriteLine("상점을 나갑니다.");
            Console.ReadKey();
            return;
        }

        int choice;

        if (!int.TryParse(input, out choice))
        {
            Console.WriteLine("잘못된 입력.");
            Console.ReadKey();
            return;
        }

        if (!shopItems.ContainsKey(choice))
        {
            Console.WriteLine("없는  번호입니다.");
            Console.ReadKey();
            return;
        }

        Item selectedItem = shopItems[choice];

        if (player.SpendGold(selectedItem.Price))
        {
            player.Inventory.AddItem(selectedItem);
            Console.WriteLine($"{selectedItem.Name}을(를) 구매했습니다!");
        }
        else
        {
            Console.WriteLine("골드가 부족합니다.");
        }

        Console.ReadKey();
    }



}

