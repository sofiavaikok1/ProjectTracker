using System;
using System.Collections.Generic;
using ProjectTracker.Models;
using ProjectTracker.Services;
using static ProjectTracker.Services.InputHelper;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.Unicode;
FileStorage storage = new FileStorage();
TaskTracker tracker = storage.Load();
bool exit = false;

while (!exit)
{
    Console.WriteLine("\n--- Трекер задач ---");
    Console.WriteLine("1. Добавить проект        2. Показать проекты");
    Console.WriteLine("3. Добавить участника     4. Показать участников");
    Console.WriteLine("5. Переименовать участника 6. Удалить участника");
    Console.WriteLine("7. Добавить задачу        8. Показать задачи");
    Console.WriteLine("9. Найти задачу           10. Изменить название");
    Console.WriteLine("11. Назначить исполнителя 12. Изменить статус");
    Console.WriteLine("13. Изменить приоритет    14. Изменить дедлайн");
    Console.WriteLine("15. Удалить задачу        16. Фильтр по приоритету");
    Console.WriteLine("17. Сортировка по приоритету 18. Просроченные");
    Console.WriteLine("0. Выход");

    try
    {
        switch (ReadInt("Выбор: "))
        {
            case 1:
                tracker.AddProject(new Project(ReadInt("ID: "), ReadText("Название: ")));
                Console.WriteLine("Проект добавлен.");
                break;
            case 2:
                foreach (var p in tracker.Projects)
                    Console.WriteLine($"{p.Id}: {p.Name}");
                break;
            case 3:
                AddParticipant();
                break;
            case 4:
                foreach (var p in tracker.Participants)
                    Console.WriteLine($"{p.Id}: {p.FullName} - {p.GetRole()}");
                break;
            case 5:
                tracker.RenameParticipant(ReadInt("ID участника: "), ReadText("Новое ФИО: "));
                Console.WriteLine("Данные обновлены.");
                break;
            case 6:
                tracker.RemoveParticipant(ReadInt("ID участника: "));
                Console.WriteLine("Участник удалён.");
                break;
            case 7:
                tracker.AddTask(new TaskItem(ReadInt("ID задачи: "), ReadText("Название: "),
                    ReadInt("ID проекта: "), ReadDeadline()));
                Console.WriteLine("Задача добавлена.");
                break;
            case 8:
                ShowTasks(tracker.Tasks);
                break;
            case 9:
                FindTask();
                break;
            case 10:
                tracker.RenameTask(ReadInt("ID задачи: "), ReadText("Новое название: "));
                Console.WriteLine("Название изменено.");
                break;
            case 11:
                tracker.AssignTask(ReadInt("ID задачи: "), ReadInt("ID участника: "));
                Console.WriteLine("Исполнитель назначен.");
                break;
            case 12:
                tracker.ChangeStatus(ReadInt("ID задачи: "), ReadEnum<WorkStatus>("Статус:"));
                Console.WriteLine("Статус изменён.");
                break;
            case 13:
                tracker.ChangePriority(ReadInt("ID задачи: "), ReadEnum<TaskPriority>("Приоритет:"));
                Console.WriteLine("Приоритет изменён.");
                break;
            case 14:
                tracker.SetDeadline(ReadInt("ID задачи: "), ReadDeadline());
                Console.WriteLine("Дедлайн изменён.");
                break;
            case 15:
                bool removed = tracker.RemoveTask(ReadInt("ID задачи: "));
                Console.WriteLine(removed ? "Задача удалена." : "Задача не найдена.");
                break;
            case 16:
                ShowTasks(tracker.GetByPriority(ReadEnum<TaskPriority>("Приоритет:")));
                break;
            case 17:
                ShowTasks(tracker.GetSortedByPriority());
                break;
            case 18:
                ShowTasks(tracker.GetOverdue());
                break;
            case 0:
                exit = true;
                break;
            default:
                Console.WriteLine("Неверный выбор.");
                break;
        }
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
    storage.Save(tracker);
}

void AddParticipant()
{
    int id = ReadInt("ID: ");
    string name = ReadText("ФИО: ");
    int role = ReadInt("Роль (1 - разработчик, 2 - тестировщик, 3 - менеджер): ");

    Participant participant = role switch
    {
        1 => new Developer(id, name),
        2 => new Tester(id, name),
        3 => new ProjectManager(id, name),
        _ => throw new ArgumentException("Неизвестная роль.")
    };

    tracker.AddParticipant(participant);
    Console.WriteLine("Участник добавлен.");
}

void FindTask()
{
    string query = ReadText("ID или название: ");
    TaskItem? task = int.TryParse(query, out int id)
        ? tracker.FindTask(id)
        : tracker.FindTask(query);

    if (task == null) Console.WriteLine("Задача не найдена.");
    else ShowTasks(new List<TaskItem> { task });
}

void ShowTasks(List<TaskItem> tasks)
{
    if (tasks.Count == 0) Console.WriteLine("Задач нет.");

    foreach (TaskItem task in tasks)
    {
        task.ShowInfo();
        Participant? person = tracker.Participants.Find(p => p.Id == task.AssigneeId);
        Console.WriteLine($"   Исполнитель: {person?.FullName ?? "не назначен"}");
    }
}