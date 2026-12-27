using System.Globalization;
using LabEquipmentSystem.Models;
using LabEquipmentSystem.Validators;

namespace LabEquipmentSystem.Services;

// سطر واحد من تقرير الإعارات النشطة
public record ActiveLoanInfo(string StudentName, string EquipmentCode, DateTime ExpectedReturnDate, bool IsOverdue);

public class LabService
{
    // المفتاح: الرقم الجامعي / رمز التجهيز (بدون تمييز حالة الأحرف)
    private readonly Dictionary<string, Student> _students = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Equipment> _equipments = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<Loan> _loans = new();

    // للعرض فقط
    public IEnumerable<Student> Students => _students.Values;
    public IEnumerable<Equipment> Equipments => _equipments.Values;

    // 1) التسجيل
    public (bool Success, string Message) RegisterStudent(string name, string universityId, string phoneNumber)
    {
        name = Clean(name);
        universityId = Clean(universityId);
        phoneNumber = Clean(phoneNumber);

        if (name == "" || universityId == "")
            return (false, "خطأ: اسم الطالب والرقم الجامعي مطلوبان.");

        if (!InputValidator.IsValidPhoneNumber(phoneNumber))
            return (false, "خطأ: رقم الهاتف غير صالح (مثال: 0912345678 أو +963912345678).");

        if (!_students.TryAdd(universityId, new Student(name, universityId, phoneNumber)))
            return (false, $"خطأ: الرقم الجامعي {universityId} مسجل مسبقاً.");

        return (true, $"تم تسجيل الطالب {name}.");
    }

    public (bool Success, string Message) RegisterEquipment(string name, string code)
    {
        name = Clean(name);
        code = Clean(code).ToUpperInvariant();

        if (name == "")
            return (false, "خطأ: اسم التجهيز مطلوب.");

        if (!InputValidator.IsValidEquipmentCode(code))
            return (false, "خطأ: رمز التجهيز يجب أن يكون بالشكل EQ-001.");

        if (!_equipments.TryAdd(code, new Equipment(name, code)))
            return (false, $"خطأ: رمز التجهيز {code} مسجل مسبقاً.");

        return (true, $"تم تسجيل التجهيز {name} بالرمز {code}.");
    }

    // 2) الإعارة
    public (bool Success, string Message) LoanEquipment(string universityId, string code, DateTime? loanDate = null)
    {
        if (!_students.TryGetValue(Clean(universityId), out Student? student))
            return (false, "خطأ: لا يوجد طالب بهذا الرقم الجامعي.");

        if (!_equipments.TryGetValue(Clean(code), out Equipment? equipment))
            return (false, "خطأ: لا يوجد تجهيز بهذا الرمز.");

        Loan? activeLoan = FindActiveLoan(equipment);

        if (activeLoan?.Student == student)
            return (false, "خطأ: هذا الجهاز معار لهذا الطالب بالفعل.");

        Queue<Student> queue = equipment.WaitingQueue;

        // الجهاز معار، أو عاد لكنه محجوز لأول طالب في الطابور
        if (activeLoan != null || (queue.Count > 0 && queue.Peek() != student))
            return AddToWaitingQueue(student, equipment);

        if (queue.Count > 0)
            queue.Dequeue(); // جاء دور هذا الطالب

        Loan loan = new(student, equipment, loanDate);
        _loans.Add(loan);
        equipment.IsAvailable = false;

        return (true, $"تمت إعارة {equipment.Code} للطالب {student.Name}. موعد الإرجاع: {FormatDate(loan.ExpectedReturnDate)}.");
    }

    // 3) الانتظار (الأولوية حسب أسبقية الدور)
    private static (bool Success, string Message) AddToWaitingQueue(Student student, Equipment equipment)
    {
        if (equipment.WaitingQueue.Contains(student))
            return (false, $"خطأ: الطالب {student.Name} موجود مسبقاً في طابور الجهاز {equipment.Code}.");

        equipment.WaitingQueue.Enqueue(student);

        return (true, $"الجهاز {equipment.Code} غير متاح حالياً. أضيف {student.Name} إلى الانتظار، ترتيبه: {equipment.WaitingQueue.Count}.");
    }

    // 4) الإرجاع
    public (bool Success, string Message) ReturnEquipment(string code)
    {
        if (!_equipments.TryGetValue(Clean(code), out Equipment? equipment))
            return (false, "خطأ: لا يوجد تجهيز بهذا الرمز.");

        Loan? loan = FindActiveLoan(equipment);

        if (loan == null)
            return (false, $"خطأ: الجهاز {equipment.Code} غير معار حالياً.");

        DateTime returnDate = DateTime.Now;
        loan.ActualReturnDate = returnDate;
        equipment.IsAvailable = true;

        int lateDays = Math.Max(0, (returnDate.Date - loan.ExpectedReturnDate.Date).Days);

        string lateMessage = lateDays > 0 ? $"أيام التأخير: {lateDays}." : "لا يوجد تأخير.";

        string nextMessage = equipment.WaitingQueue.TryPeek(out Student? next)
            ? $"الطالب التالي للاستلام: {next.Name} ({next.UniversityId})."
            : "لا يوجد طلاب في الانتظار.";

        return (true, $"تم إرجاع {equipment.Code} بتاريخ {FormatDate(returnDate)}. {lateMessage} {nextMessage}");
    }

    // 5) التقرير
    public List<ActiveLoanInfo> GetActiveLoans()
    {
        return _loans
            .Where(loan => loan.ActualReturnDate == null)
            .OrderBy(loan => loan.ExpectedReturnDate)
            .Select(loan => new ActiveLoanInfo(
                loan.Student.Name,
                loan.Equipment.Code,
                loan.ExpectedReturnDate,
                loan.ExpectedReturnDate.Date < DateTime.Today))
            .ToList();
    }

    // دوال مساعدة
    private Loan? FindActiveLoan(Equipment equipment)
    {
        return _loans.FirstOrDefault(loan => loan.Equipment == equipment && loan.ActualReturnDate == null);
    }

    private static string Clean(string? text) => text?.Trim() ?? "";

    private static string FormatDate(DateTime date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
