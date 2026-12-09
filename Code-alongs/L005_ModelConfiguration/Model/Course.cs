namespace L005_ModelConfiguration.Model;

class Course
{
    public int Id { get; set; }
    public string Name { get; set; }

    public List<Student> Students { get; set; }
}

