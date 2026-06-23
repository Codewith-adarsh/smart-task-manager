using System.Collections.Generic;

namespace TaskFlowPro.Domain.Entities
{
    public class Tag
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<TaskTag> TaskTags { get; set; } = new List<TaskTag>();
    }

    public class TaskTag
    {
        public int TaskId { get; set; }
        public TaskItem Task { get; set; } = null!;

        public int TagId { get; set; }
        public Tag Tag { get; set; } = null!;
    }
}
