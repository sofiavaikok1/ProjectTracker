using System;

namespace ProjectTracker.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int ProjectId { get; set; }
    public int? AssigneeId { get; set; }   // ? означает «может быть пусто»
    public WorkStatus Status { get; set; } = WorkStatus.New;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime Deadline { get; set; }

    public TaskItem() { }

    public TaskItem(int id, string title, int projectId, DateTime deadline)
    {
        Id = id;
        Title = title;
        ProjectId = projectId;
        Deadline = deadline;
    }

    public bool IsOverdue() =>
        Deadline.Date < DateTime.Today && Status != WorkStatus.Done;

    public void ShowInfo()
    {
        Console.WriteLine($"{Id}: {Title} | проект {ProjectId} | " +
            $"статус {Status} | приоритет {Priority} | до {Deadline:dd.MM.yyyy}");
    }
}