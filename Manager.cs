public class Manager : Employee
{
    public string Team { get; private set; }
    public Manager(int id, string name, decimal salary, string department,string TeamName) 
        : base(id, name, salary, department)
    {
        Team = TeamName;
    }

    public override void Display()
    {
        base.Display();
        Console.WriteLine($"TeamName Is {Team}");

    }
    public override decimal CalculateBonus()
    {
        return Salary * 0.10m;
    }
}
