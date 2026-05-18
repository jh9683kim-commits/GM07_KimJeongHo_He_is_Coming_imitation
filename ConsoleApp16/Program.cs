using System;
using System.Numerics;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;


using System;
using static Character;
using static GameManager;



class Program
{
   

    static void Main()
    {
        Inventory inven = new Inventory();

        Weapon sword = new Weapon("낡은 검", 100, 5);

        //inven.AddItem(sword);


        Player player = new Warrior("용사");
        Monster monster = new Monster("슬라임", 50, 5, 30, 20);

        BattleSystem battle = new BattleSystem();
        //battle.StartBattle(player, monster);
         GameManager gameManager = new GameManager();
         gameManager.StartGame();

        //player.Inventory.AddItem(new Weapon("낡은 검",100, 50));
        // player.Inventory.AddItem(new Accessory("절대 반지", 200, 2,3));
        //player.Inventory.ShowItems();

       


    }
}