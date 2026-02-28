using System;
using System.Collections.Generic;

namespace TaskTracker.API.Models;

public partial class Task
{
    public int TaskId { get; set; }

    public int ProjectId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string Priority { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime DueDate { get; set; }

    public int CreatedById { get; set; }

    public int? AssignedToId { get; set; }

    public virtual User? AssignedTo { get; set; }

    public virtual User CreatedBy { get; set; } = null!;

    public virtual Project Project { get; set; } = null!;
}
