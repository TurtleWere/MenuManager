using MenuRepository.Models;
using Microsoft.EntityFrameworkCore;

namespace MenuRepository;
using Microsoft.Extensions.Configuration;
using Npgsql;
public class Menu_DbContext : DbContext
{
    
        // DbSet представляют таблицы в БД
        public DbSet<Dish_Repository> Dishes { get; set; }
    
        public Menu_DbContext(DbContextOptions<Menu_DbContext> options) 
            : base(options)
        {
            // Конструктор получает настройки через DI
        }
}