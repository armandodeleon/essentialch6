

namespace EssentialCh6;



public class Employee()
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public decimal Salary { get; } = 1000;
    public string? Title { get; set; }
    public Employee? Manager { get; set; }
    
    // Static list to hold all employees 
    private static readonly List<Employee> allEmployees = new();
    
    //Constructor chaining. It ensures that the salary is set to 1000.
    // It ensures any common initialization done in the parameterless constructor
    // (or primary constructor with no parameters) runs for this overload as well.

    public Employee(string firstName, string lastName, string title, Employee manager) : this()
    {
        FirstName = firstName;
        LastName = lastName;
        Title = title;
        Manager = manager;
        Salary = salary;
        allEmployees.Add(this);
    }

    // Name property
    public string FullName
    {
        get => $"{FirstName} {LastName}";
        set
        {
            // Split the assigned value into first and last name
            string[] parts = value.Split(' ');
            if (parts.Length != 2) throw new ArgumentException("Invalid name");
            FirstName = parts[0];
            LastName = parts[1];
        }
    }

    public string GetName()
    {
        return $"Employee: {FirstName}  {LastName}. Title: {Title} Salary: {Salary}";
    }

    public void SetName(string newFirstName, string newLastname)
    {
        FirstName = newFirstName;
        LastName = newLastname;
        
    }

    public void Save()
    {
        DataStorage.Store(this);
    }

    public void IncreaseSalary(int amount)
    {
        Salary += amount;
    }

    public static void PrintEmployees()
    {
        foreach (var empleados in allEmployees)
        {
            Console.WriteLine(empleados.GetName());
        }
    }
    
}