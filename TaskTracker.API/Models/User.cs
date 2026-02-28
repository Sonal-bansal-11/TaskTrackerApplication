using System;
using System.Collections.Generic;

namespace TaskTracker.API.Models;

public partial class User
{
    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public int RoleId { get; set; }

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    public virtual Role Role { get; set; } = null!;

    public virtual ICollection<Task> TaskAssignedTos { get; set; } = new List<Task>();

    public virtual ICollection<Task> TaskCreatedBies { get; set; } = new List<Task>();
}
