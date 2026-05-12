using System;
using System.Collections.Generic;
namespace WebApplication1.Models;

public partial class Category
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Decription { get; set; }

    public string? Photo { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
