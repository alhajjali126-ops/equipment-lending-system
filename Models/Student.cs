namespace LabEquipmentSystem.Models;

public class Student
{
    public string Name { get; set; }
    public string UniversityId { get; set; }
    public string PhoneNumber { get; set; }

    public Student(string name, string universityId, string phoneNumber)
    {
        Name = name;
        UniversityId = universityId;
        PhoneNumber = phoneNumber;
    }
}
