namespace LabEquipmentSystem.Models;

public class Loan
{
    private const int LoanPeriodInDays = 7;

    public Student Student { get; }
    public Equipment Equipment { get; }
    public DateTime LoanDate { get; }
    public DateTime ExpectedReturnDate { get; }
    public DateTime? ActualReturnDate { get; set; }

    // loanDate اختياري: يستخدم للبيانات التجريبية ذات التاريخ القديم
    public Loan(Student student, Equipment equipment, DateTime? loanDate = null)
    {
        Student = student;
        Equipment = equipment;
        LoanDate = loanDate ?? DateTime.Now;
        ExpectedReturnDate = LoanDate.AddDays(LoanPeriodInDays);
    }
}
