namespace MenuCore;

public class Dish
{
    
    public Guid id { get; set; }
    public string name { get; set; }
    
    public Dish(Guid id, string name)
    {
        this.name = name;
        this.id = id;
    }

}