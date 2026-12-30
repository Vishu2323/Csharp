public class Developer : Employee
{
    public string ProgrammingLanguage { get; private set; }

    public Developer(int id, string name, decimal salary, string language , string department)
        : base(id, name, salary , department)
    {
        ProgrammingLanguage = language;

        Console.WriteLine("Developer constructor executed");
    }

    public override void Display()
    {
        base.Display();
        Console.WriteLine($"Programming Language: {this.ProgrammingLanguage}");
    }

    public override decimal CalculateBonus()
    {
        return Salary * 0.05m;
    }
}



