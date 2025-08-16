namespace nikeapi.Models
{
  public class Product
  {
    public int Id { get; set; }
    public string Name { get; set; } 
    public string Description { get; set; } 
    public int Price { get; set; }
    public string? ImageUrl { get; set; } // now stores path to image
    public List<string> Sizes { get; set; } = new List<string>();


  }
}
