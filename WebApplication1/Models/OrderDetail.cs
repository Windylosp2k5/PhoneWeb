using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class OrderDetail
{
    public int Id { get; set; }

    public int? OrderId { get; set; }

    public int? ProductId { get; set; }

    public int? Quantity { get; set; }

    public decimal? Price { get; set; }

    public decimal? PriceOriginal { get; set; }

    public virtual Order? Order { get; set; }

    public virtual Product? OrderNavigation { get; set; }

    public virtual Product? Product { get; set; }
}
