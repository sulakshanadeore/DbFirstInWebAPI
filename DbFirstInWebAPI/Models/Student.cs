using System;
using System.Collections.Generic;

namespace DbFirstInWebAPI.Models;

public partial class Student
{
    public int Rollno { get; set; }

    public string? Name { get; set; }

    public string? Gender { get; set; }

    public string? Class { get; set; }
}
