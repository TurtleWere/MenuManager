using MenuRepository.interfaces;
using MenuRepository.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
namespace MenuRepository;

public class RepositoryApplication : Dish_Repository_Inratface
{
    private readonly Menu_DbContext _context;
    private readonly ILogger<RepositoryApplication> _logger;
    
    // DI автоматически внедрит настроенный контекст
    public RepositoryApplication(Menu_DbContext context, ILogger<RepositoryApplication> logger)
    {
        _context = context; 
        _logger = logger;
    }


    public async Task<Dish_Repository?> GetDish(Guid dish_id)
    {
        try
        {
            var dish = await _context.Dishes.FindAsync(dish_id);
            if (dish == null)
            {
                _logger.LogInformation($"Блюдо с id {dish_id} не найдено");
                return null;
            }
            return dish;

        }
        catch (Exception e)
        {
            _logger.LogError(e, $"Не удалось найти блюдо с id {dish_id}");
            throw;
        }

    }

    public async Task<bool> UpdateDish(Dish_Repository dish)
    {
        try
        {
            var rep_dish = await _context.Dishes.FindAsync(dish.Id);
            if (rep_dish == null)
            {
                _logger.LogWarning($"Попытка обновить несуществующее блюдо с id {dish.Id}");
                return false;
            }
            _context.Dishes.Update(dish);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation($"Блюдо с id {dish.Id} успешно обновлено");
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, $"Не удалось обновить блюдо с id {dish.Id}");
            throw;
        }
    }

    public async Task<bool> CreateDish(Dish_Repository dish)
    {
        try
        {
            if (dish.Id == Guid.Empty)
            {
                dish.Id = Guid.NewGuid();
                _logger.LogDebug($"Сгенерирован новый ID для блюда: {dish.Id}");
            }
            var rep_dish = await _context.Dishes.FindAsync(dish.Id);
            if (rep_dish != null)
            {
                _logger.LogWarning($"Попытка создать блюдо с существующим id {dish.Id}");
                return false;
            }
            _context.Dishes.Add(dish);
            await _context.SaveChangesAsync();
            _logger.LogInformation($"Блюдо с id {dish.Id} успешно создано");
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, $"Не удалось добавить блюдо с id {dish.Id}");
            throw;
        }
        
    }

    public async Task<bool> DeleteDish(Guid dish_id)
    {
        try
        {
            // Находим объект
            var dish = await _context.Dishes.FindAsync(dish_id);

            if (dish == null)
            {
                _logger.LogWarning($"Попытка удалить несуществующее блюдо с id {dish_id}");
                return false;
            }
            _context.Dishes.Remove(dish);
            await _context.SaveChangesAsync();
        
            _logger.LogInformation($"Блюдо с id {dish_id} успешно удалено");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Не удалось удалить объект с id {dish_id}");
            throw;
        }
    }

    public async Task<List<Dish_Repository>> GetMenu()
    {
        try
        {
            var dishes = await _context.Dishes.ToListAsync();
            _logger.LogInformation($"Получено меню: {dishes.Count} блюд");
            return dishes;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Не удалось получить меню");
            throw;
        }
    }
}