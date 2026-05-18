using System;


// 모든 캐릭터의 기본스텟 
internal class Character
{
    public string Name { get; protected set; }
    public int MaxHp {  get; protected set; }
    public int Health { get; protected set; }
    public int AttackPower { get; protected set;}

    public Character(string name, int health, int attackPower)
    {
        Name = name;
        MaxHp = health;
        Health = health;
        AttackPower = attackPower;
    }
    public void Attack(Character target)
    {
        Console.WriteLine($"{Name}  공격! {target.Name}에게 {AttackPower}데미지! ");
        target.TakeDamage(AttackPower);
    }
    public  virtual void TakeDamage(int damage)
    {
        Health -= damage; 

        if(Health < 0)
        {
            Health = 0;
        }

        Console.WriteLine($"{Name}이(가) {damage} 데미지를 받았다! 남은 체력 : {Health}");
    }

    public void ShowStatus()
    {
        Console.WriteLine($"{Name}체력 : {Health}, 공격력 : {AttackPower} ");
    }

    public bool IsDead()
    {
        return Health <= 0;
    }
}

//플레이어 
class Player : Character
{ 
    public int Level {  get; protected set; }
    public int Exp {  get; protected set; }
    public int Gold {  get; protected set; }

    public Inventory Inventory { get; private set; }
    private Weapon equippedWeapon;
    private Armor equippedArmor;
    private Accessory equippedAccessory;

    public int Defense { get; protected set; }

    //악세 장착
    public Accessory EquippedAccessory
    {
        get
        {
            return equippedAccessory;
        }
    }
    //아이템 장착
    public void EquipItem(Item item)
    {
        if (item == null)
        {
            Console.WriteLine("장착할 아이템이 없습니다.");
            return;
        }

        if (item is Weapon weapon)
        {
            if (equippedWeapon != null)
            {
                AttackPower -= equippedWeapon.AttackBonus;
            }

            equippedWeapon = weapon;
            AttackPower += weapon.AttackBonus;

            Console.WriteLine($"{weapon.Name}을(를) 장착했습니다!");
            Console.WriteLine($"현재 공격력: {AttackPower}");
        }
        else if (item is Armor armor)
        {
            if (equippedArmor != null)
            {
                Defense -= equippedArmor.DefenseBonus;
            }

            equippedArmor = armor;
            Defense += armor.DefenseBonus;

            Console.WriteLine($"{armor.Name}을(를) 장착했습니다!");
            Console.WriteLine($"현재 방어력: {Defense}");
        }
        else if (item is Accessory accessory)
        {
            equippedAccessory = accessory;

            Console.WriteLine($"{accessory.Name}을(를) 장착했습니다!");
            Console.WriteLine($"보호막: {accessory.Barrier}, 2턴마다 회복: {accessory.SecondaryHeal}");
        }
        else if (item is Berries berry)
        {
            UseBerry(berry);
        }

    }

    public Player(string name, int health, int attackPower, int defense)
        : base(name, health, attackPower)
    {
        Level = 1;
        Exp = 0;
        Gold = 100;
        Defense = defense;
        Inventory = new Inventory();
    }
    public void Getreward(int exp, int gold)
    {
        Exp += exp;
        Gold += gold;
        Console.WriteLine($"{exp} 경험치와 {gold}G 를 획득!");
           if(Exp >= 100)
        {
            LevelUp();
        }
    }
    public void LevelUp()
    {
        Level++;
        Exp = 0;
        MaxHp += 15;
        Health = MaxHp;
        AttackPower += 5;

        Console.WriteLine($"레벨업! 현재 레벨 : {Level}");
    }
    //돈 쓰기
    public bool SpendGold(int amount)
    {
        if (Gold < amount)
        {
            return false;
        }

        Gold -= amount;
        return true;
    }
    public override void TakeDamage(int damage)
    {
        int reducedDamage = Math.Max(damage - Defense, 0);

        Health -= reducedDamage;

        if (Health < 0)
        {
            Health = 0;
        }

       Console.WriteLine($"{Name}이(가) {reducedDamage} 피해를 입었다! 남은 체력: {Health}");
    }
    private void UseBerry(Berries berry)
    {
        if (berry.EffectType == BerryEffectType.Heal)
        {
            Heal(berry.Benefit);
        }
        else if (berry.EffectType == BerryEffectType.AttackUp)
        {
            AttackPower += berry.Benefit;
            Console.WriteLine($"{berry.Name}을(를) 사용했습니다!");
            Console.WriteLine($"공격력이 {berry.Benefit} 증가! 현재 공격력: {AttackPower}");
        }
        else if (berry.EffectType == BerryEffectType.DefenseUp)
        {
            Defense += berry.Benefit;
            Console.WriteLine($"{berry.Name}을(를) 사용했습니다!");
            Console.WriteLine($"방어력이 {berry.Benefit} 증가! 현재 방어력: {Defense}");
        }
        else if (berry.EffectType == BerryEffectType.CureStatus)
        {
            Console.WriteLine($"{berry.Name}을(를) 사용했습니다!");
            Console.WriteLine("상태이상 회복!.");
        }
    }
    public void Heal(int amount)
    {
        Health += amount;

        if (Health > MaxHp)
        {
            Health = MaxHp;
        }

        Console.WriteLine($"{Name}이(가) 체력을 {amount} 회복했습니다. 현재 체력: {Health}/{MaxHp}");
    }

}


// 직업 1
class Warrior : Player
{
    public Warrior(string name) : base(name, 250, 10,8) 
    {
        
    }
}

//직업2
class Mage : Player
{
    public Mage(string name) : base(name, 150, 22,3) 
    {
      
    }
}

//직업3
class Archer : Player
{
   
    public Archer(string name) : base(name, 170, 14,5) 
    {
    
    }
}

//적
class Monster : Character
{
    public int RewardGold { get; private set; }
    public int RewardExp { get; private set; }

    public Monster(string name, int health, int attackPower, int rewardExp, int rewardGold )
        : base(name, health, attackPower)
    {
        RewardExp = rewardExp;
        RewardGold = rewardGold;
    }
}

//몬스터 1
class Dragon : Monster
{
    public Dragon( ) : base("드래곤", 300, 30, 40, 50)
    {

    }

}
//몬스터 2
class Ork : Monster
{
    public Ork() : base("오크", 100, 15, 30, 40)
    {

    }

}
//몬스터 3
class Hydra : Monster
{
    public Hydra() : base("히드라", 400, 15, 60, 70)
    {

    }

}


