using System;
using System.Collections.Generic;

namespace InheritanceMapping.Models2;

public partial class ProductsAboveAveragePrice
{
    public string ProductName { get; set; } = null!;

    public decimal? UnitPrice { get; set; }
}
