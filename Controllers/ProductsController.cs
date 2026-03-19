using CqrsDemo.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CqrsDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        // Validación
        if (string.IsNullOrEmpty(dto.Name))
            return BadRequest("El nombre es requerido");

        if (dto.Price <= 0)
            return BadRequest("El precio debe ser mayor a 0");

        // Lógica de negocio
        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            CreatedAt = DateTime.UtcNow
        };

        // Acceso a datos
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return Ok(product.Id);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _context.Products
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Price,
                p.CreatedAt
            })
            .ToListAsync();

        return Ok(products);
    }
}

public record CreateProductDto(string Name, decimal Price);