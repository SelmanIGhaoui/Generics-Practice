class Inventory<T> where T : Item 
{
    public Dictionary<T,int> itemDict;

    public void AddItem(T item)
    {
        if (itemDict.ContainsKey(item))
        {
            itemDict[item] =+ 1;
        }
        else
        {
            itemDict[item] = 1;
        }
    }
    public void RemoveItem(T item)
    {
         if (itemDict.ContainsKey(item))
        {
            itemDict[item] =- 1;
            if (itemDict[item] <= 0)
            {
                itemDict.Remove(item);
            }
        }
        else
        {
            Console.WriteLine("item doesnt exist!!!!!!!!");
        }

    }
    public void InspectItem(T item)
    {
        item.Inspect();
    }
}