using System;
using System.Collections.Generic;

namespace ShoeStoreApi;

public partial class OrderCount
{
    public int IdOrderCount { get; set; }

    public int IdOrderFk { get; set; }

    public int IdProductFk { get; set; }

    public int Count { get; set; }

    public virtual Order IdOrderFkNavigation { get; set; } = null!;

    public virtual Product IdProductFkNavigation { get; set; } = null!;
}
