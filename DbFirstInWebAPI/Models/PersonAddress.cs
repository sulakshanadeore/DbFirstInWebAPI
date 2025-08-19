using System;
using System.Collections.Generic;

namespace DbFirstInWebAPI.Models;

public partial class PersonAddress
{
    public int? Personid { get; set; }

    public string? City { get; set; }

    public string? Personstate { get; set; }

    public string? Country { get; set; }

    public virtual Persondatum? Person { get; set; }
}
