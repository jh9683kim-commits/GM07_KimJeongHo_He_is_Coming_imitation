using System;
using System.Collections.Generic;



class Inventory
{
    private List<Item> items = new List<Item>();

    public void AddItem(Item item)
    {

        if (item == null)
        {
            Console.WriteLine("없다");
            return;
        }

        //item리스트에 추가
        items.Add(item);
        Console.WriteLine($"{item.Name}을(를) 획득했다! ");
    }

    public void RemoveItem(string itemName)
    {
        Item foundItem = null;
        //인벤토리 안의 아이템을 하나씩 검사
        foreach (Item item in items)
        {
            //현재 아이템의 이름이 삭제 하려는 이름과 같다면
            if (item.Name == itemName)
            {
                //찾은 아이템을 foundItem에 저장
                foundItem = item;
                break;
            }
        }
        //foundItem이 null이면 찾지 못했다.
        if (foundItem == null)
        {
            Console.WriteLine($"{itemName}이 없다");
            return;
        }
        //찾은 아이템 리스트에서 제거
        items.Remove(foundItem);
        Console.WriteLine($"{itemName}을 제거 했다");
    }

    public void ShowItems()
    {
        if (items.Count == 0)
        {
            Console.WriteLine("인벤토리가 비어 있다");
            return;
        }

        for (int i = 0; i < items.Count; i++)
        {
            Console.Write($"{i + 1}. ");
            items[i].PrintInfo();
        }
        Console.WriteLine("0. 뒤로");
    }
    public Item GetItemByNumber(int index)
    {
        int realIndex = index - 1;

        if (realIndex < 0 || realIndex >= items.Count)
        {
            return null;
        }

        return items[realIndex];
    }
}


