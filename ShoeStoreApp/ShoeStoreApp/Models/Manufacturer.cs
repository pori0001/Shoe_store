using System;
using System.Collections.Generic;

namespace ShoeStoreApp.Models;

public partial class Manufacturer
{
    public int? IdManufacturer { get; set; }

    public string NameManufacturer { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
