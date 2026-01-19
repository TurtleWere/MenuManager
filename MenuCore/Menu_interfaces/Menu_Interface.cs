namespace MenuCore.Menu_interfaces;

public interface Menu_Interface
{
    public Task<Dish?> GetDish(Guid dishId);
    public Task<bool> UpdateDish(Dish dish);
    Task<bool> CreateDish(Dish dish);
    Task<bool> DeleteDish(Guid dishId);
    
    Task<List<Dish>> GetMenu();
}