using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ShoeStoreApi;

public partial class Category
{
    public int IdCategory { get; set; }

    public string NameCategory { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
