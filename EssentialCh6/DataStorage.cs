namespace EssentialCh6;

public class DataStorage
{
    public static void Store(Employee employee)
    {
        FileStream stream = new(employee.FirstName + employee.LastName + ".dat", FileMode.Create);
        
        StreamWriter writer = new(stream);
        
        writer.WriteLine(employee.FirstName);
        writer.WriteLine(employee.LastName);
        writer.WriteLine(employee.Salary);
        
        writer.Dispose();
    }

    public static Employee Load(string firstName, string lastName)
    {
        Employee employee = new();
        
        FileStream stream = new(firstName + lastName + ".dat", FileMode.Open);
        
        StreamReader reader = new(stream); 
        
        employee.FirstName = reader.ReadLine()?? throw new InvalidOperationException("First Name cannot be null");
        employee.LastName = reader.ReadLine()?? throw new InvalidOperationException("Last Name cannot be null");
        
        reader.Dispose();

        return employee;

    }
    
}