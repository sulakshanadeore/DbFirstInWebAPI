using System;
using System.Collections.Generic;

namespace DbFirstInWebAPI.Models;

public partial class Dept
{
    public int Depnto { get; set; }

    public string? Dname { get; set; }

    public string? Loc { get; set; }

    public virtual ICollection<DeptEmp> DeptEmps { get; set; } = new List<DeptEmp>();
}
