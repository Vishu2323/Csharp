public class Employee
{
    private decimal _salary;

    public int Id { get; private set; }

    public string Name { get; set; }

    internal string Department { get; set; }

    public static int TotalEmployees { get; private set; }

    public const string CompanyName = "SpareCare";

    public Employee(int id, string name, decimal salary, string department)
    {

        Id = id;
        Name = name;
        Salary = salary;
        Department = department;

        Console.WriteLine("Employee constructor executed");

    }
    public decimal Salary
    {
        get => _salary;

        set
        {
            if (value < 0)
            {
                throw new ArgumentException("Invalid salary");
            }

            _salary = value;
        }
    }

    public decimal AnnualSalary => Salary * 12;

    public Employee(int id, string name, decimal salary)
    {
        Id = id;
        Name = name;
        Salary = salary;
        Department = "IT";

        TotalEmployees++;
    }

    public decimal CalculateBonus(decimal percentage)
    {
        return Salary * percentage / 100;
    }

    public virtual void Display()
    {
        Console.WriteLine($"ID: {Id}");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Department: {Department}");
        Console.WriteLine($"Salary: {Salary}");
        Console.WriteLine($"Annual Salary: {AnnualSalary}");
        Console.WriteLine($"Company: {CompanyName}");
        Console.WriteLine("--------------------------");
    }

    public void UpdateSalary(decimal Salary)
    {
        this.Salary = Salary;
    }
}