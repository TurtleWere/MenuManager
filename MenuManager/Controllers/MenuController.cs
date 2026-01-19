using System.Diagnostics;
using MenuApplication;
using Microsoft.AspNetCore.Mvc;
using MenuManager.Models;
using MenuCore;

namespace MenuManager.Controllers;
[ApiController]
[Route("api/[controller]")]
public class MenuController : ControllerBase
{
    private readonly Menu_Applicatoin _menuApplication;
    private readonly ILogger<MenuController> _logger;
    
    public MenuController(Menu_Applicatoin menuApplication, ILogger<MenuController> logger)
    {
        _menuApplication = menuApplication;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Dish>>> GetMenu()
    {
            var menu = await _menuApplication.GetMenu();
            return Ok(menu);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<Dish>> GetDishById(Guid id)
    {
        if (id == Guid.Empty)
        {
            return BadRequest("Нет id");
        }
        

        var dish = await _menuApplication.GetDish(id);
            
        if (dish == null)
        {
            return NotFound($"Блюдо с id {id} не найдено");
        }
            
        return Ok(dish);
        

    }
    
    [HttpPut]
    public async Task<ActionResult<bool>> UpdateDish([FromBody] Dish dish)
    {
        if (dish == null)
        {
            return BadRequest("блюдо null");
        }
        
        var result = await _menuApplication.UpdateDish(dish);
            
        if (!result)
        {
            return NotFound($"Блюдо с id {dish.id} не найдено для обновления");
        }
            
        return Ok(result);

    }
        
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateDish([FromBody] Dish dish)
    {
        if (dish == null)
        {
            return BadRequest("блюдо null");
        }
        
        var result = await _menuApplication.CreateDish(dish);
            
        if (!result)
        {
            return Conflict($"Блюдо с id {dish.id} уже существует");
        }
            
        return Ok(result);
        

    }
    
    [HttpDelete("{id}")]
    public async Task<ActionResult<bool>> DeleteDishById(Guid id)
    {
        if (id == Guid.Empty)
        {
            return BadRequest("Нет id");
        }

        var result = await _menuApplication.DeleteDish(id);
            
        if (!result)
        {
            return NotFound($"Блюдо с id {id} не найдено для удаления");
        }
            
        return Ok(result);

    }
}