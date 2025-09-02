public class Item
{

    public Guid Id {get; set;} = Guid.NewGuid();
    public string Name {get; set;}
    public int Price {get; set;}
    // public datetime CreatedDate {get; set;} = datetime.now();
    
}