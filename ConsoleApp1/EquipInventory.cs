class EquipInventory : Inventory<Equipment>
{
    bool isEquiped = false;
    public void EquipItem(Equipment item)
    {
        if (isEquiped)
        {
            Console.WriteLine("you can only equip 1 item bucko");
        }
        else
        {
            item.Equip();
            isEquiped = true;
              
        }
    }
}