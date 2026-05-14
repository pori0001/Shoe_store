using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ShoeStoreApi;

public partial class NameProduct
{
    public int IdNameProduct { get; set; }

    public string Name { get; set; } = null!;
    [JsonIgnore]

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
