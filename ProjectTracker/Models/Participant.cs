using System.Text.Json.Serialization;

namespace ProjectTracker.Models;

[JsonDerivedType(typeof(Developer), "developer")]
[JsonDerivedType(typeof(Tester), "tester")]
[JsonDerivedType(typeof(ProjectManager), "manager")]

    public abstract class Participant
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";

    protected Participant() { }

    protected Participant(int id, string fullName)
    {
        Id = id;
        FullName = fullName;
    }

    public abstract string GetRole();
}