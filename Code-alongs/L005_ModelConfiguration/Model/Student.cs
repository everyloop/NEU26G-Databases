using System.ComponentModel.DataAnnotations.Schema;

namespace L005_ModelConfiguration.Model;

[Table("Elever", Schema = "Skola")]
class Student
{
    public int Id { get; set; }

    [Column("Förnamn")]
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly? BirthDate { get; set; }
    public string Email { get; set; } = string.Empty;
    
    [NotMapped]
    public string PhoneNumber { get; set; } = string.Empty;

    public List<Course> Courses { get; set; }
}

