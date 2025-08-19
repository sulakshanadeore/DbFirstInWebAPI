using System;
using System.Collections.Generic;

namespace DbFirstInWebAPI.Models;

public partial class DeptEmp
{
    public int Empno { get; set; }

    public string? Ename { get; set; }

    public int? Deptno { get; set; }

    public virtual Dept? DeptnoNavigation { get; set; }
}
