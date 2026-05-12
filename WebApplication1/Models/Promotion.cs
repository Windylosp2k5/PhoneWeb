using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Promotion
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int? DiscountPercent { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public int? Type { get; set; }

    public string? Code { get; set; }

    public string? Description { get; set; }
}
