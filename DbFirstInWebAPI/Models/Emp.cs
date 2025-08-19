using System;
using System.Collections.Generic;

namespace DbFirstInWebAPI.Models;

public partial class Emp
{
    public string Firstname { get; set; } = null!;

    public string Lastname { get; set; } = null!;

    public string? Middlename { get; set; }
}
