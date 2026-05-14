using System;
using System.Collections.Generic;

namespace ShoeStoreApp.Models;

public partial class Order
{
    public int IdOrder { get; set; }

    public DateOnly? OrderDate { get; set; }

    public DateOnly? DateDelivery { get; set; }

    public int IdPickUpPointFk { get; set; }

    public int IdUserFk { get; set; }

    public string CodeReceipt { get; set; } = null!;

    public string StatusOrder { get; set; } = null!;

    public virtual PickUpPoint IdPickUpPointFkNavigation { get; set; } = null!;

    public virtual User IdUserFkNavigation { get; set; } = null!;

    public virtual ICollection<OrderCount> OrderCounts { get; set; } = new List<OrderCount>();
}
