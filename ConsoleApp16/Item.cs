using System;
using System.Threading;




//기본 아이템 정보
class Item
{
    public string Name { get; protected set; }
    public int Price {  get; protected set; }

    public Item(string name,int price)
    {
        Name = name;
        Price = price;
    }

    public virtual void PrintInfo()
    {
        Console.WriteLine($"{Name} / 가격: {Price}G");
    }

}

//무기 아이템
class Weapon : Item
{
    public int AttackBonus {  get; protected set; }

    public Weapon(string name, int price,  int attackBonus) : base( name,  price)
    {
        AttackBonus = attackBonus;
    }

    public override void PrintInfo()
    {
        Console.WriteLine($"[무기] {Name} / 공격력 : {AttackBonus} / 가격: {Price}G");
    }

   
}

//방어구 아이템
class Armor : Item
{
    public int DefenseBonus { get; protected set; }

    public Armor(string name, int price, int defenseBonus) : base(name, price)
    {
        DefenseBonus = defenseBonus;
    }

    public override void PrintInfo()
    {
        Console.WriteLine($"[방어구] {Name} / 방어력 : {DefenseBonus} / 가격: {Price}G");
    }

}


//악세서리 아이템
class Accessory : Item
{
    public int Barrier { get; protected set;} //보호막 
    public int SecondaryHeal { get; protected set; } // 두턴에 한번 힐효과

    public Accessory(string name, int price, int barrier, int secondaryHeal) : base(name, price)
    {
        Barrier = barrier;
        SecondaryHeal = secondaryHeal;
    }

    public override void PrintInfo()
    {
        Console.WriteLine($"[악세서리] {Name} / 보호막 {Barrier} / 2턴마다 회복 {SecondaryHeal} / 가격: {Price}G");
    }

}


//열매 아이템(포켓몬 열매 모티브)
class Berries : Item
{
    public BerryEffectType EffectType { get; private set; }
    public int Benefit { get; private set; }

    public  Berries(string name, int price, BerryEffectType effectType, int benefit) : base(name, price)
    {
        EffectType = effectType;
        Benefit = benefit;
    }

    public override void PrintInfo()
    {
        Console.WriteLine($"[열매] {Name} / 효과: {EffectType} / 효과량: {Benefit} / 가격: {Price}G");
    }
}

//열매 효과들
enum BerryEffectType
{
    Heal,        
    AttackUp,   
    DefenseUp,  
    CureStatus  
}



