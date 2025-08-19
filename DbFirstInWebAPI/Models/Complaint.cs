using System;
using System.Collections.Generic;

namespace DbFirstInWebAPI.Models;

public partial class Complaint
{
    public string? CustomerId { get; set; }

    public int? ComplaintId { get; set; }
}
