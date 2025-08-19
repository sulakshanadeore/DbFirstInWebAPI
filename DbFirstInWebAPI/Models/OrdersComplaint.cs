using System;
using System.Collections.Generic;

namespace DbFirstInWebAPI.Models;

public partial class OrdersComplaint
{
    public string? CustomerId { get; set; }

    public int OrderId { get; set; }
}
