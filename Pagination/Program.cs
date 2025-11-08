using Pagination;

List<Employee> employees = new()
{
    new Employee(1, "John", "Doe", 1),
    new Employee(2, "Jane", "Smith", 2),
    new Employee(3, "Michael", "Johnson", 1),
    new Employee(4, "Emily", "Davis", 3),
    new Employee(5, "Daniel", "Brown", 2),
    new Employee(6, "Olivia", "Wilson", 1),
    new Employee(7, "James", "Taylor", 3),
    new Employee(8, "Sophia", "Anderson", 2),
    new Employee(9, "David", "Thomas", 1),
    new Employee(10, "Isabella", "Jackson", 3)
};
// Collection.Skip( (pageNumber - 1) * pageSize).Take(pageSize)

int pageSize = 2;
int pageNumber = 0;
int totalPages = (int)Math.Ceiling(employees.Count / (double)pageSize);

do
{
    Console.WriteLine($"please enter page number 1 to {totalPages}");
    if (int.TryParse(Console.ReadLine(), out pageNumber)) // valid integer input
    {
        if (pageNumber >= 1 && pageNumber <= totalPages) // valid page number
        {
            var pagedEmployees = employees 
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize);
            Console.WriteLine($"Page {pageNumber}:");
            foreach (var emp in pagedEmployees)
            {
                Console.WriteLine($"Id: {emp.Id}, Name: {emp.Nmae} {emp.Family}, DepartmentId: {emp.DepartmentId}");
            }
        }
        else
        {
            Console.WriteLine("Invalid page number. Please try again.");
        }
    }
    else
    {
        Console.WriteLine($"Invalid input. Please enter a valid page number 1 to {totalPages}");
    }
}
while (true);
