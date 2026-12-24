namespace ProjectTracker.Models;

public class Developer : Participant
{
    public Developer() { }
    public Developer(int id, string fullName) : base(id, fullName) { }
    public override string GetRole() => "Разработчик";
}

public class Tester : Participant
{
    public Tester() { }
    public Tester(int id, string fullName) : base(id, fullName) { }
    public override string GetRole() => "Тестировщик";
}

public class ProjectManager : Participant
{
    public ProjectManager() { }
    public ProjectManager(int id, string fullName) : base(id, fullName) { }
    public override string GetRole() => "Менеджер проекта";
}