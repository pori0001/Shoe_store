using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ShoeStoreApi;

public partial class Supplier
{
    public int IdSupplier { get; set; }

    public string NameSupplier { get; set; } = null!;
    [JsonIgnore]

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
