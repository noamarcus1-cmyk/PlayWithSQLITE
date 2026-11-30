using SQLite;
using SQLiteNetExtensions.Attributes;

namespace PlayWithSQLITE.Models;

[Table("Enrollments")]
public class Enrollment
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [ForeignKey(typeof(Student))]
    public int StudentId { get; set; }

    [ForeignKey(typeof(Course))]
    public int CourseId { get; set; }

    public DateTime EnrollmentDate { get; set; } = DateTime.Now;

    public double? Grade { get; set; }

    public bool IsPaid { get; set; } = true;

    [ManyToOne]
    public Student? Student { get; set; }

    [ManyToOne]
    public Course? Course { get; set; }
}