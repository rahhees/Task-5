using AutoMapper;
using Task_5.DTO;
using Task_5.Entity;

namespace Task_5.AutoMapper
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {
            // Map Department -> DepartmentDTO
            CreateMap<Department, DepartmentDTO>();

            // Map Employee -> EmployeeDTO
            CreateMap<Employee, EmployeeDTO>()
                .ForMember(dest => dest.DepartmentName,
                           opt => opt.MapFrom(src => src.Department.Name));
        }
    }
}
