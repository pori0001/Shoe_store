using System;
using System.Collections.Generic;

namespace ShoeStoreApp.Models;

public partial class PickUpPoint
{
    public int IdPickUpPoints { get; set; }

    public string Index { get; set; } = null!;

    public string City { get; set; } = null!;

    public string Street { get; set; } = null!;

    public string? NumberHouse { get; set; }
    public string FullAddress => $"{Index}, {City}, {Street}, {NumberHouse}";

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
