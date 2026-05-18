using System;
using System.Collections.Generic;
using System.ComponentModel.Design;



internal class GameManager
{

    private int playerStep = 0;
    private int maxStep = 25;
    private int day = 1;
    private Player player;   
    private BattleSystem battleSystem = new BattleSystem();
    private Random random = new Random();
    private Shop shop = new Shop();
    private List<Item> itemPool = new List<Item>();



    //캐릭터 선택창 만들기
    private Player SelectCharacter()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("======================================");
            Console.WriteLine("=========== 캐릭터 선택 =============");
            Console.WriteLine("======================================");
            Console.WriteLine("1. 전사  - 높은 체력을 보유 안정성 보장");
            Console.WriteLine("2. 마법사 - 높은 공격력을 보유 했지만 체력이 낮음");
            Console.WriteLine("3. 궁수  - 모든 스텟의 균형이 잘 잡혀있음");
            Console.WriteLine("======================================");
            Console.Write("직업을 선택하세요: ");

            string input = Console.ReadLine();

            Console.Write("캐릭터 이름을 입력하세요: ");
            string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                name = "용사";
            }

            if (input == "1")
            {
                Console.WriteLine($"{name} 전사를 선택했습니다!");
                Console.ReadKey();
                return new Warrior(name);
            }
            else if (input == "2")
            {
                Console.WriteLine($"{name} 마법사를 선택했습니다!");
                Console.ReadKey();
                return new Mage(name);
            }
            else if (input == "3")
            {
                Console.WriteLine($"{name} 궁수를 선택했습니다!");
                Console.ReadKey();
                return new Archer(name);
            }
            else
            {
                Console.WriteLine("잘못된 입력입니다. 다시 선택하세요.");
                Console.ReadKey();
            }
        }
    }




    public void StartGame()
    {
        //아이템 넣고
        ItemPool();
        //캐릭터 선택창 넣고
        player = SelectCharacter();

        while (!player.IsDead())
        {
            Console.Clear();
            Console.WriteLine($"========={day}일=========");

            //캐릭터 이동 로직 
            DayPhase();

            //MaxStep에 부합한 조건이 된다면?
            //NightBattle(); 실행
            NightBattle();

            //플레이어가 죽으면 끝
            if(player.IsDead())
            {
                Console.WriteLine();
                Console.WriteLine("플레이어 사망. 게임 오버");
                Console.WriteLine(" 아무 키나 누르면 종료됩니다.");
                Console.ReadKey();
                break;
            }

            if(day ==5)
            {
                Console.WriteLine("보스를 처치 했습니다! 게임 클리어");
                Console.ReadKey();
                break;
            }
            day++;
            Console.WriteLine();
            Console.WriteLine($"현재 날짜: {day}일차");
            Console.WriteLine("아무 키나 누르면 다음 날 진행.");
            Console.ReadKey();
        }
    }

    // 낮 동안 이동 처리
    private void DayPhase()
    {

        playerStep = 0;
        int width = 22;
        int height = 22;

        //랜덤 위치에 상점생성
        int shopX = random.Next(0, width);
        int shopY = random.Next(0, height);

        //랜덤 위치에 아이템생성
        int itemX = random.Next(0, width);
        int itemY = random.Next(0, height);

        int playerX = random.Next(0, width);
        int playerY = random.Next(0, height);

        //저장용 스택
        Stack<string> pathStack = new Stack<string>();

        //현재 플레이어 위치를 "0,0" 문자열로 넣음
        pathStack.Push($"{playerX},{playerY}");

        //아이템 존재여부 확인하기
        bool itemExists = true;

        while (true)
        {
            Console.Clear();

            DrawMap(width, height, playerX, playerY, shopX, shopY, itemX, itemY, itemExists);

            Console.WriteLine();

            Console.WriteLine("W A S D 로 이동/ E로 인벤토리 오픈 / B 는 뒤로/ Q는 바로 전투돌입");
            Console.WriteLine($"현재 위치 :{playerX},{playerY}");
            Console.WriteLine($"걸음 수 : {playerStep}/{maxStep}");

            Console.WriteLine();

            //키입력받기
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);

            char input = Char.ToUpper(keyInfo.KeyChar);

            int prevX = playerX;
            int prevY = playerY;

            if (input == 'W') playerY--;
            else if (input == 'S') playerY++;
            else if (input == 'A') playerX--;
            else if (input == 'D') playerX++;
            else if (input == 'B')
            {
                if (pathStack.Count > 1)
                {
                    //pop()  : top에서 데이터 제거
                    pathStack.Pop();

                    //peek() :  top데이터를 제거하지 않고 확인
                    string previous = pathStack.Peek();

                    //문자열 좌표 분리
                    //previous에는 "1,0"같은 문자열이 들어 있음
                    string[] pos = previous.Split(',');

                    //문자열을 정수로 변환
                    //pos[0] : x좌표 문자열
                    //pos[1] : y좌표 문자열
                    playerX = int.Parse(pos[0]); //문자열 x좌표를 int로 변환해서 playerX저장
                    playerY = int.Parse(pos[1]);//문자열 y좌표를 int로 변환해서 playerY저장

                }
                continue;
            }
            //Q 를눌러서 바로 밤으로 넘어가기
            else if (input == 'Q')
            {
                break;
            }
            //인벤토리 확인키 
            else if(input == 'E')
            {
                OpenInventory();
                continue;
            }
            else
            {
                continue;
            }
            //여기서 이제 맵 밖으로 나가지 못하게
            if (playerX < 0) playerX = 0;
            if (playerY < 0) playerY = 0;
            if (playerX >= width) playerX = width - 1;
            if (playerY >= height) playerY = height - 1;

            if (prevX != playerX || prevY != playerY)
            {
                pathStack.Push($"{playerX},{playerY}");
                //이동 했으면 걸음수 +1
                playerStep++;

                //아이템 먹으면 아이템 없애버리기
                if (CheckMapEvent(playerX, playerY, shopX, shopY, itemX, itemY, itemExists))
                {
                    itemExists = false;
                }

                if (CheckStep())
                {
                    break;
                }
               
            }
         
        }


    }
 


    //맵을 보여준다
    static void DrawMap(int width, int height, int playerX, int playerY, int shopX, int shopY,
        int itemX, int itemY, bool itemExists)
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                //현재 출력하려는 좌표가 플레이어 위치와 같다면
                if (x == playerX && y == playerY)
                {
                    Console.Write("P ");
                }
                else if (x == shopX && y == shopY)
                {
                    Console.Write("S ");
                }
                else if (itemExists && x == itemX && y == itemY)
                {
                    Console.Write("I ");
                }
                else
                {
                    Console.Write(". ");
                }
            }
            Console.WriteLine();
        }
    }

    //이동수 체크후 밤전투로 돌입
    private bool CheckStep()
    {
        return playerStep >= maxStep;
    }

    //밤전투 담당
    private void NightBattle()
    {
        Monster monster;

        if (day == 5)
            monster = new Hydra();
        else
            monster = RandomMonster();

        battleSystem.StartBattle(player, monster);
    }

    //몬스터 랜덤 소환
    private Monster RandomMonster()
    {
        int number = random.Next(0, 3);

        if (number == 0)
        {
            return new Ork();
        }
        else if (number == 1)
        {
            return new Monster("고블린", 100, 12, 25, 25);
        }
        else
        {
            return new Monster("슬라임", 80, 8, 20, 20);
        }
    }



    // 상점 or 아이템 획득 이용
    private bool CheckMapEvent(int playerX, int playerY, int shopX, int shopY,
        int itemX, int itemY, bool itemExists)
    {
        if (playerX == shopX && playerY == shopY)
        {
            shop.OpenShop(player);
            return false;
        }
        else if (itemExists && playerX == itemX && playerY == itemY)
        {
            Console.WriteLine("======================================");
            Console.WriteLine("=========아이템을 발견했습니다========");
            Console.WriteLine("======================================");

            Item randomItem = GetRandomItem();
            player.Inventory.AddItem(randomItem);

            Console.ReadKey();
            return true;
        }
        return false;
    }

    //아이템 종류
    private void ItemPool()
    {
        itemPool.Add(new Weapon("낡은 칼", 50, 5));
        itemPool.Add(new Weapon("녹슨 검", 80, 7));
        itemPool.Add(new Armor("낡은 갑옷", 70, 3));
        itemPool.Add(new Armor("가죽 갑옷", 100, 5));
        itemPool.Add(new Accessory("괜찮은 반지", 100, 2, 1));
        itemPool.Add(new Berries("오랭열매", 30, BerryEffectType.Heal, 20));
        itemPool.Add(new Berries("힘의열매", 50, BerryEffectType.AttackUp, 3));
        itemPool.Add(new Berries("단단열매", 50, BerryEffectType.DefenseUp, 3));
        itemPool.Add(new Berries("치료열매", 60, BerryEffectType.CureStatus, 0));
    }

    private Item GetRandomItem()
    {
        int ramItem = random.Next(0, itemPool.Count);
        return itemPool[ramItem];
    }

    //인벤토리 숫자로 받기
    private void OpenInventory()
    {
        Console.Clear();

        player.Inventory.ShowItems();

        Console.WriteLine();
        Console.Write("장착할 아이템 번호를 입력하세요: ");

        string input = Console.ReadLine();

        if (input == "0")
        {
            return;
        }

        int choice;

        if (!int.TryParse(input, out choice))
        {
            Console.WriteLine("잘못된 입력입니다.");
            Console.ReadKey();
            return;
        }

        Item selectedItem = player.Inventory.GetItemByNumber(choice);

        if (selectedItem == null)
        {
            Console.WriteLine("없는 번호입니다.");
            Console.ReadKey();
            return;
        }

        player.EquipItem(selectedItem);

        //열매를 사용했으면 제거하자
        if (selectedItem is Berries)
        {
            player.Inventory.RemoveItem(selectedItem.Name);
        }

        Console.ReadKey();
    }




}