using System;
using System.Collections.Generic;
using System.Linq;
using ProjectTracker.Models;

namespace ProjectTracker.Services;

public class TaskTracker
{
    public List<Project> Projects { get; set; } = new();
    public List<Participant> Participants { get; set; } = new();
    public List<TaskItem> Tasks { get; set; } = new();

    // ---------- Проекты и участники ----------
    public void AddProject(Project project)
    {
        CheckId(project.Id, Projects.Any(p => p.Id == project.Id));
        CheckText(project.Name);
        Projects.Add(project);
    }

    public void AddParticipant(Participant participant)
    {
        CheckId(participant.Id, Participants.Any(p => p.Id == participant.Id));
        CheckText(participant.FullName);
        Participants.Add(participant);
    }

    public void RenameParticipant(int id, string fullName)
    {
        CheckText(fullName);
        GetParticipant(id).FullName = fullName;
    }

    public void RemoveParticipant(int id)
    {
        Participant participant = GetParticipant(id);

        foreach (TaskItem task in Tasks)
        {
            if (task.AssigneeId == id)
                task.AssigneeId = null;
        }

        Participants.Remove(participant);
    }

    // ---------- Задачи ----------
    public void AddTask(TaskItem task)
    {
        CheckId(task.Id, Tasks.Any(t => t.Id == task.Id));
        CheckText(task.Title);
        CheckDeadline(task.Deadline);

        if (!Projects.Any(p => p.Id == task.ProjectId))
            throw new ArgumentException("Проект не найден.");

        if (task.AssigneeId != null)
            GetParticipant(task.AssigneeId.Value);

        Tasks.Add(task);
    }

    // Перегрузка: поиск по ID или по названию
    public TaskItem? FindTask(int id) => Tasks.Find(t => t.Id == id);

    public TaskItem? FindTask(string title) =>
        Tasks.Find(t => t.Title.Contains(title, StringComparison.OrdinalIgnoreCase));

    public bool RemoveTask(int id) => Tasks.RemoveAll(t => t.Id == id) > 0;

    // ---------- Редактирование ----------
    public void RenameTask(int id, string title)
    {
        CheckText(title);
        GetTask(id).Title = title;
    }

    public void SetDeadline(int id, DateTime deadline)
    {
        CheckDeadline(deadline);
        GetTask(id).Deadline = deadline;
    }

    public void AssignTask(int taskId, int participantId)
    {
        TaskItem task = GetTask(taskId);
        GetParticipant(participantId);
        task.AssigneeId = participantId;
    }

    public void ChangeStatus(int id, WorkStatus status)
    {
        if (!Enum.IsDefined(status))
            throw new ArgumentException("Неизвестный статус.");
        GetTask(id).Status = status;
    }

    public void ChangePriority(int id, TaskPriority priority)
    {
        if (!Enum.IsDefined(priority))
            throw new ArgumentException("Неизвестный приоритет.");
        GetTask(id).Priority = priority;
    }

    // ---------- Фильтры ----------
    public List<TaskItem> GetByPriority(TaskPriority priority) =>
        Tasks.Where(t => t.Priority == priority).ToList();

    public List<TaskItem> GetSortedByPriority() =>
        Tasks.OrderByDescending(t => t.Priority).ToList();

    public List<TaskItem> GetOverdue() =>
        Tasks.Where(t => t.IsOverdue()).ToList();

    // ---------- Вспомогательные методы ----------
    private TaskItem GetTask(int id) =>
        FindTask(id) ?? throw new ArgumentException("Задача не найдена.");

    private Participant GetParticipant(int id) =>
        Participants.Find(p => p.Id == id)
        ?? throw new ArgumentException("Участник не найден.");

    private static void CheckId(int id, bool exists)
    {
        if (id <= 0) throw new ArgumentException("ID должен быть больше нуля.");
        if (exists) throw new ArgumentException("Такой ID уже есть.");
    }

    private static void CheckText(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Поле не может быть пустым.");
    }

    private static void CheckDeadline(DateTime deadline)
    {
        if (deadline.Date < DateTime.Today)
            throw new ArgumentException("Дедлайн не может быть в прошлом.");
    }
}