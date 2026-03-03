public class Item 
{
    public string name;
    public int selprice;
    public string description;
    
    public void Inspect()
    {
        System.Console.WriteLine("This is "+ name);
        System.Console.WriteLine(description);
    }
}