namespace LabEquipmentSystem.Models;

public class Equipment
{
    public string Name { get; set; }
    public string Code { get; set; }
    public bool IsAvailable { get; set; } = true;
    public Queue<Student> WaitingQueue { get; } = new();

    public Equipment(string name, string code)
    {
        Name = name;
        Code = code;
    }
}
