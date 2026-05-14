using System;
using System.Collections.Generic;

namespace ShoeStoreApi;

public partial class Product
{
    public int IdProduct { get; set; }

    public string Article { get; set; } = null!;

    public int IdNameProductFk { get; set; }

    public decimal Price { get; set; }

    public int IdSuppliersFk { get; set; }

    public int IdManufacturerFk { get; set; }

    public int IdCategoryFk { get; set; }

    public int Discount { get; set; }

    public int Count { get; set; }

    public string Description { get; set; } = null!;

    public string? Photo { get; set; }

    public virtual Category IdCategoryFkNavigation { get; set; } = null!;

    public virtual Manufacturer IdManufacturerFkNavigation { get; set; } = null!;

    public virtual NameProduct IdNameProductFkNavigation { get; set; } = null!;

    public virtual Supplier IdSuppliersFkNavigation { get; set; } = null!;

    public virtual ICollection<OrderCount> OrderCounts { get; set; } = new List<OrderCount>();
}
