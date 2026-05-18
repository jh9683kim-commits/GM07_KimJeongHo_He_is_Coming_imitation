using System;
using System.Threading;



internal class BattleSystem
{
    //플레이어 공격
    private void PlayerTurn(Player player, Monster monster)
    {
        Console.WriteLine();
        Console.WriteLine($"[{player.Name}의 차례]");
        monster.TakeDamage(player.AttackPower);
    }

    private void MonsterTurn(Player player, Monster monster)
    {
        Console.WriteLine();
        Console.WriteLine($"[{monster.Name}의 차례]");

        int damage = monster.AttackPower;

        if (player.EquippedAccessory != null)
        {
            damage -= player.EquippedAccessory.Barrier;

            if (damage < 0)
            {
                damage = 0;
            }

            Console.WriteLine($"악세서리 보호막이 {player.EquippedAccessory.Barrier} 데미지를 막았다!");
        }

        player.TakeDamage(damage);
    }


    //턴제 배틀 시작
    public void StartBattle(Player player, Monster monster)
    {
        int turnCount = 0;

        Console.WriteLine();
        Console.WriteLine("------------------------------------------");
        Console.WriteLine($"플레이어 : {player.Name} | 체력 : {player.Health} | 공격력 : {player.AttackPower}");
        Console.WriteLine($"몬스터 : {monster.Name} | 체력 : {monster.Health} | 공격력 : {monster.AttackPower}");
        Console.WriteLine("------------------------------------------");


        //플레이어 or 몬스터가 죽을 떄 까지 반복
        while(!player.IsDead() && !monster.IsDead())
        {
            turnCount++;
            PlayerTurn(player, monster);
            if(!monster.IsDead())
            {
                Thread.Sleep(1250);
                MonsterTurn(player, monster);
                if (player.EquippedAccessory != null &&
                    player.EquippedAccessory.SecondaryHeal > 0 &&   
                    turnCount % 2 == 0 &&!player.IsDead())
                {
                    Console.WriteLine();
                    Console.WriteLine("회복!");
                    player.Heal(player.EquippedAccessory.SecondaryHeal);
                }
            }
            Thread.Sleep(1250);
        }
        if(player.IsDead())
        {
            Console.WriteLine();
            Console.WriteLine("플레이어 사망!");
            Console.WriteLine("게임을 종료 합니다");
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine($"{monster.Name} 처치!");
            player.Getreward(monster.RewardExp, monster.RewardGold);
        }

    }

   

}

