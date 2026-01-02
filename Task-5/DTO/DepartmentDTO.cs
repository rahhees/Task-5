namespace Task_5.DTO
{
    public class DepartmentDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }

     
        public List<EmployeeDTO> Employees { get; set; }
    }

    public class EmployeeDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string DepartmentName { get; set; } 
    }
}
