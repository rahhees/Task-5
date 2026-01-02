using AutoMapper;
using Task_5.DTO;

namespace Task_5
{
    public class DepartmentService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public DepartmentService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public List<DepartmentDTO> GetAllDepartments()
        {
            // 1. Fetch Departments ONLY. 
            // Notice we do NOT use .Include(x => x.Employees)
            var departmentEntities = _context.Departments.ToList();

            // 2. Map to DTO
            // When AutoMapper tries to map 'Employees' to 'DepartmentDTO.Employees',
            // EF Core detects the access and executes a SQL query to fetch them.
            var departmentDTOs = _mapper.Map<List<DepartmentDTO>>(departmentEntities);

            return departmentDTOs;
        }
    }
}
