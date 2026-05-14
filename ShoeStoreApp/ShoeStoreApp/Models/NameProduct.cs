using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ShoeStoreApp.Models;

public partial class NameProduct
{
    public int IdNameProduct { get; set; }
    public string Name { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
