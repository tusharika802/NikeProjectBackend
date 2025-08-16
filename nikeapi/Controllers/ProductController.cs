using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using nikeapi.Data;
using nikeapi.Models;
using nikeapi.Models.Dto;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace nikeapi.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class ProductsController : ControllerBase
  {
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;

    public ProductsController(ApplicationDbContext context, IWebHostEnvironment env)
    {
      _context = context;
      _env = env;
    }

    // Helper to build full image URL
    private string? GetFullImageUrl(string? relativePath)
    {
      if (string.IsNullOrEmpty(relativePath))
        return null;

      return $"{Request.Scheme}://{Request.Host}{relativePath}";
    }

    // GET: api/products
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
      var products = await _context.Products.ToListAsync();

      // Convert image URLs to full URLs
      foreach (var p in products)
      {
        p.ImageUrl = GetFullImageUrl(p.ImageUrl);
      }

      return products;
    }

    // GET: api/products/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetProduct(int id)
    {
      var product = await _context.Products.FindAsync(id);
      if (product == null)
        return NotFound();

      product.ImageUrl = GetFullImageUrl(product.ImageUrl);
      return product;
    }

    // POST: api/products
    [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct([FromForm] ProductCreateDto dto)
    {
      if (dto == null)
        return BadRequest();

      string? imageUrl = null;

      if (dto.ImageFile != null && dto.ImageFile.Length > 0)
      {
        var uploadsFolder = Path.Combine(_env.WebRootPath, "images");
        if (!Directory.Exists(uploadsFolder))
          Directory.CreateDirectory(uploadsFolder);

        var uniqueFileName = Guid.NewGuid() + Path.GetExtension(dto.ImageFile.FileName);
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
          await dto.ImageFile.CopyToAsync(stream);
        }

        imageUrl = $"/images/{uniqueFileName}";
      }
      else
      {
        // fallback placeholder
        imageUrl = "/images/placeholder.png";
      }

      var product = new Product
      {
        Name = dto.Name,
        Description = dto.Description,
        Price = dto.Price,
        ImageUrl = imageUrl,
        Sizes = string.IsNullOrWhiteSpace(dto.Sizes)
        ? new List<string>()
        : dto.Sizes.Split(',').Select(s => s.Trim()).ToList()
      };

      _context.Products.Add(product);
      await _context.SaveChangesAsync();

      product.ImageUrl = GetFullImageUrl(product.ImageUrl);

      return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    }

    // PUT: api/products/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, [FromForm] ProductCreateDto dto)
    {
      var product = await _context.Products.FindAsync(id);
      if (product == null)
        return NotFound();

      product.Name = dto.Name;
      product.Description = dto.Description;
      product.Price = dto.Price;
      // ✅ Update sizes
      product.Sizes = string.IsNullOrWhiteSpace(dto.Sizes)
    ? new List<string>()
    : dto.Sizes.Split(',').Select(s => s.Trim()).ToList();
      if (dto.ImageFile != null && dto.ImageFile.Length > 0)
      {
        // Delete old file
        if (!string.IsNullOrEmpty(product.ImageUrl))
        {
          var oldPath = Path.Combine(_env.WebRootPath, product.ImageUrl.Replace($"{Request.Scheme}://{Request.Host}", "").TrimStart('/'));
          if (System.IO.File.Exists(oldPath))
            System.IO.File.Delete(oldPath);
        }

        var uploadsFolder = Path.Combine(_env.WebRootPath, "images");
        if (!Directory.Exists(uploadsFolder))
          Directory.CreateDirectory(uploadsFolder);

        var uniqueFileName = Guid.NewGuid() + Path.GetExtension(dto.ImageFile.FileName);
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
          await dto.ImageFile.CopyToAsync(stream);
        }

        product.ImageUrl = $"/images/{uniqueFileName}";
      }

      await _context.SaveChangesAsync();
      return NoContent();
    }

    // DELETE: api/products/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
      var product = await _context.Products.FindAsync(id);
      if (product == null)
        return NotFound();

      // Delete image from wwwroot
      if (!string.IsNullOrEmpty(product.ImageUrl))
      {
        var imagePath = Path.Combine(_env.WebRootPath, product.ImageUrl.Replace($"{Request.Scheme}://{Request.Host}", "").TrimStart('/'));
        if (System.IO.File.Exists(imagePath))
          System.IO.File.Delete(imagePath);
      }

      _context.Products.Remove(product);
      await _context.SaveChangesAsync();

      return NoContent();
    }
  }
}
