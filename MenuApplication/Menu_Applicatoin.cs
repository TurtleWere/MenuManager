
using MenuCore;
using MenuCore.Menu_interfaces;
using MenuRepository;
using MenuRepository.Models;
using Microsoft.Extensions.Logging;

namespace MenuApplication;

public class Menu_Applicatoin : Menu_Interface
{
    private readonly RepositoryApplication _repository;
    private readonly ILogger<Menu_Applicatoin> _logger;
    public Menu_Applicatoin(RepositoryApplication repository, ILogger<Menu_Applicatoin> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<Dish?> GetDish(Guid dishId)
    {
        try
        {
            var rep_dish = await _repository.GetDish(dishId);
            if (rep_dish == null)
            {
                _logger.LogInformation($"Блюдо с id {dishId} не найдено");
                return null;
            }
            var dish = new Dish(rep_dish.Id, rep_dish.Name);
            return dish;
        }
        catch (Exception e)
        {
            _logger.LogError(e, $"Не удалось найти блюдо с id {dishId}(бл)");
            throw;
        }
        
    }

    public async Task<bool> UpdateDish(Dish dish)
    {
        if (dish == null)
        {
            _logger.LogWarning("Попытка обновить null блюдо");
            return false;
        }
        try
        {
            var repo_dish = new Dish_Repository(dish.id, dish.name);
            return await _repository.UpdateDish(repo_dish);
        }
        catch (Exception e)
        {
            _logger.LogError(e, $"Не удалось обновить блюдо с id {dish.id}(бл)");
            throw;
        }
    }

    public async Task<bool> CreateDish(Dish dish)
    {
        if (dish == null)
        {
            _logger.LogWarning("Попытка создать null блюдо");
            return false;
        }   
        try
        {
            var repo_dish = new Dish_Repository(dish.id, dish.name);
            return await _repository.CreateDish(repo_dish);
        }
        catch (Exception e)
        {
            _logger.LogError(e, $"Не удалось создать блюдо с id {dish.id}(бл)");
            throw;
        }
    }

    public async Task<bool> DeleteDish(Guid dishId)
    {
        try
        {
            return await _repository.DeleteDish(dishId);
        }
        catch (Exception e)
        {
            _logger.LogError(e, $"Не удалось удалить блюдо с id {dishId}(бл)");
            throw;
        }
    }

    public async Task<List<Dish>> GetMenu()
    {
        try
        {
            var rep_menu = await _repository.GetMenu();
            if (rep_menu == null || !rep_menu.Any())
            {
                _logger.LogInformation("Меню пустое");
                return new List<Dish>();
            }

            var menu = rep_menu.Select(rep_dish => new Dish(rep_dish.Id, rep_dish.Name)).ToList();
            _logger.LogDebug($"Получено {menu.Count} блюд");
            return menu;

        }
        
        catch (Exception e)
        {
            _logger.LogError(e, $"Не удалось найти меню(бл)");
            throw;
        }
    }
}