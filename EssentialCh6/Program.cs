namespace EssentialCh6;

class Program
{
    static void Main(string[] args)
    {
        // Create manager
        Employee manager = new("Armando", "De Leon", "CEO", null);
        
        
        // Create employee
        Employee employee = new("Jane", "Doe", "Developer", manager);
        employee.IncreaseSalary(1000);
        
       // Print employee and manager
        Console.WriteLine(employee.GetName());
        Console.WriteLine(manager.GetName());
        
        List<Employee> employees = new();
        {
            new Employee("Kevin", "Perez", "Sr Developer", manager);
            new Employee("Pepe", "Mujica", "President", manager);
            
        }
        
        // Call static method withouth instance
        Employee.PrintEmployees();
        
        // employee.Save();
        // employee2   = DataStorage.Load("John", "Doe");
        
      
    }
}