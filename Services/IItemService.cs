public interface IItemService
{
    List<Item> GetAll();
    Item GetById(Guid id);
    Item Add(ItemDTO item);
}