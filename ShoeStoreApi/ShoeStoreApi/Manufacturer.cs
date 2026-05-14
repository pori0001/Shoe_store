using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ShoeStoreApi;

public partial class Manufacturer
{
    public int IdManufacturer { get; set; }

    public string NameManufacturer { get; set; } = null!;
    [JsonIgnore]

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
