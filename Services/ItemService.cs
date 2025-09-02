public class ItemService : IItemService
{

    private readonly ItemDBContext _DBcontext;

    public ItemService(ItemDBContext DBcontext)
    {
        _DBcontext=DBcontext;
    }

    public List<Item> GetAll()
    {
        return _DBcontext.Items.ToList();
    }
    public Item GetById(Guid id)
    {
        var item = _DBcontext.Items.FirstOrDefault(s => s.Id == id);
        return item;
    }
    public Item Add(ItemDTO item)
    {
        Item newItem = new Item{Name=item.Name,Price=item.Price};
        _DBcontext.Items.Add(newItem);
        _DBcontext.SaveChanges();
        return newItem;
    }
}