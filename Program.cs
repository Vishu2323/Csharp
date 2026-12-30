using System.Linq.Expressions;

Console.WriteLine("Hello, World!");

//Employee emp1 = new Employee(101, "Rahul", 50000);

//Employee emp2 = new Employee(102, "Amit", 60000);

//emp1.Display();
//emp2.Display();

//emp1.Name = "Vishu";
//emp1.UpdateSalary(500000);
//emp1.Display();

//Console.WriteLine($"Bonus: {emp1.CalculateBonus(10)}");

//Console.WriteLine($"Total Employees: {Employee.TotalEmployees}");


//-----------------Encapsulation --------------------
BankAccount b1 = new BankAccount("Vishu", (decimal)230.22);
BankAccount b2 = new BankAccount("Vishu2", 230.22m);

//b1.getBalance();
//b2.getBalance();

b1.Deposit(100m);
b2.Withdraw(100m);


//b1.getBalance();
//b2.getBalance();



//-----------------Inheritance(base keyword) --------------------

//Developer dev = new Developer(101, "Vishu", 50000, "C#", "IT");

//dev.Display();

//Console.WriteLine(dev.ProgrammingLanguage);

//-----------------Virtual , Override , new --------------------

//dev.Display();



//--------------- Abstract Class --------------------


Employee dev = new Developer(101, "Vishu", 50000m, "C#","IT");

Employee mgr = new Manager(102, "Rahul", 60000m, "IT","Hogwarts");

//dev.Display();

//Console.WriteLine("----------------");
//mgr.Display();

//--------------- Interface --------------------
IReportGenerator pdfreport = new PdfReport();
IReportGenerator excelreport = new ExcelReport();

//pdfreport.GenerateReport("pdf");
//excelreport.GenerateReport("xlsx");


// With DI --> Constructor Injection.
ReportService service1 = new ReportService(new PdfReport());

service1.GenerateReport("Purchase Dashboard");


ReportService service2 = new ReportService(new ExcelReport());

service2.GenerateReport("Daily Tracking");