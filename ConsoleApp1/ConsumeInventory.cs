class ConsumeInventory : Inventory<Consumable>
{
    public void ConsumeItem(Consumable consumable)
    {
        if (itemDict.ContainsKey(consumable))
        {
            consumable.Consume();
            RemoveItem(consumable);
        }
    }
}