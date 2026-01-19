using MenuRepository.Models;

namespace MenuRepository.interfaces;

public interface Dish_Repository_Inratface
{
    public Task<Dish_Repository?> GetDish(Guid dish_id);
    public Task<bool> UpdateDish(Dish_Repository dish);
    Task<bool> CreateDish(Dish_Repository dish);
    Task<bool> DeleteDish(Guid dish_id);
    
    Task<List<Dish_Repository>> GetMenu();
    

}