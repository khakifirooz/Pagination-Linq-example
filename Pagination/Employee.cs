namespace Pagination
{
    public class Employee
    {
        public int Id { get; set; }
        public string Nmae { get; set; }
        public string Family { get; set; }
        public int DepartmentId { get; set; }

        public Employee(int id, string name, string family, int departmentid)
        {
            Id = id;
            Nmae = name;
            Family = family;
            DepartmentId = departmentid;
        }
    }
}
