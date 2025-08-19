using System;
using System.Collections.Generic;

namespace DbFirstInWebAPI.Models;

public partial class Participant
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int? MentorId { get; set; }
}
