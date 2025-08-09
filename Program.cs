using Staj2;
using System.ComponentModel;

List<Employee> employees = new List<Employee>();

while (true)
{
    Console.WriteLine("1.Add Employee");
    Console.WriteLine("2.List Employees");
    Console.WriteLine("3.Exit");
    Console.Write("Select an option (1-3): ");
    string choice = Console.ReadLine();

    if (choice == "1")
        AddEmployee(employees);
    else if (choice == "2")
        ListEmployees(employees);
    else if (choice == "3")
        break;
    else
        Console.WriteLine("Invalid choice, please try again.");

}
void AddEmployee(List<Employee> employees)
{
    Console.WriteLine("1. Full Time Employee");
    Console.WriteLine("2. Part Time Employee");
    Console.Write("Select employee type (1-2): ");
    string type = Console.ReadLine();

    Console.Write("First Name: ");
    string firstName = Console.ReadLine();
    Console.Write("Last Name: ");
    string lastName = Console.ReadLine();
    Console.Write("Sell Count: ");
    int sellCount = int.Parse(Console.ReadLine());

    if (type == "1")
    {
        Console.Write("Monthly Salary");
        double salary = double.Parse(Console.ReadLine());


        FullTimeEmployee fte = new FullTimeEmployee()
        {
            FirstName = firstName,
            LastName = lastName,
            MonthlySalary = salary,
            SellCount = sellCount,
        };
        employees.Add(fte);
    }
    else if (type == "2")
    {
        Console.WriteLine("Hourly Salary: ");
        double hourly = double.Parse(Console.ReadLine());
        Console.WriteLine("Working Hour: ");
        double hours = double.Parse(Console.ReadLine());


        PartTimeEmployee pte = new PartTimeEmployee()
        {
            FirstName = firstName,
            LastName = lastName,
            HourlySalary = hourly,
            WorkingHour = hours,
            SellCount = sellCount,
        };
        employees.Add(pte);
    }
    else
    {
        Console.WriteLine("Invalid Value");
    }
    Console.WriteLine("Employee Added");
}
void ListEmployees(List<Employee> employees)
{
    foreach (var i in employees)
    {
        if (i is PartTimeEmployee pte)
            Console.WriteLine(pte.GetInfo());
        else if (i is FullTimeEmployee fte)
            Console.WriteLine(fte.GetInfo());
        else
            Console.WriteLine(i.GetInfo());
    }
    //foreach (var i in employees)
    //{
    //    Console.WriteLine(i.GetInfo());
    //}
}