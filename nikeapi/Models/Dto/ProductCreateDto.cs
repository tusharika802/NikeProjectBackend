namespace nikeapi.Models.Dto
{
  public class ProductCreateDto
  {
    public string Name { get; set; }
    public string Description { get; set; }
    public int Price { get; set; }
    public IFormFile? ImageFile { get; set; } // for Swagger upload

    public string? Sizes { get; set; }

  }
}
