using System;
using System.Collections.Generic;

namespace ShoeStoreApi;

public partial class Order
{
    public int IdOrder { get; set; }

    public DateOnly? OrderDate { get; set; }

    public DateOnly? DateDelivery { get; set; }

    public int? IdPickUpPointFk { get; set; }

    public int? IdUserFk { get; set; }

    public string? CodeReceipt { get; set; }

    public string? StatusOrder { get; set; }

    public virtual PickUpPoint? IdPickUpPointFkNavigation { get; set; }

    public virtual User? IdUserFkNavigation { get; set; }

    public virtual ICollection<OrderCount> OrderCounts { get; set; } = new List<OrderCount>();
}
