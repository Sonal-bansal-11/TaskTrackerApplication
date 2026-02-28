namespace TaskTracker.API.DTOs
{
    public class TaskResponseDto
    {
        public int TaskId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string Priority { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime DueDate { get; set; }

        // Flattened data so Angular doesn't have to do extra work
        public string ProjectName { get; set; } = null!;
        public string AssignedToFullName { get; set; } = "Unassigned";
    }

    public class CreateTaskDto
    {
        public int ProjectId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string Priority { get; set; } = null!;
        public DateTime DueDate { get; set; }
        public int CreatedById { get; set; }
        public int? AssignedToId { get; set; }
    }
}