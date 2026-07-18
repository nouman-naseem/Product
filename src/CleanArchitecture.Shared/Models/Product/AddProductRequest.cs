using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Shared.Models.Product;

public class ProductDTO
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string Colour { get; set; } = string.Empty;
}

public class AddProductRequest
{
    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string Colour { get; set; } = string.Empty;
}

public class UpdateProductRequest
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string Colour { get; set; } = string.Empty;
}

