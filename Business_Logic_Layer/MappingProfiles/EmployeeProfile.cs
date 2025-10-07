namespace Business_Logic_Layer.MappingProfiles;

public class EmployeeProfile : Profile
{
    public EmployeeProfile()
    {
        CreateMap<EmployeeRequest, Employee>();
        CreateMap<EmployeeUpdateRequest, Employee>();
        CreateMap<Employee, EmployeeDetailsResponse>()
            .ForMember(dest => dest.Department, opt => opt.MapFrom(src => src.Department.Name));
        CreateMap<EmployeeDetailsResponse, EmployeeUpdateRequest>();
        CreateMap<EmployeeUpdateRequest, EmployeeRequest>();

        CreateMap<Employee, EmployeeResponse>()
            .ForMember(dest => dest.EmployeeType, opt => opt.MapFrom(src => src.EmployeeType.ToString()))
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
            .ForMember(dest => dest.Department, opt => opt.MapFrom(src => src.Department!.Name));

        ///// only for testing
        CreateMap<Department, DepartmentSelection>();
    }
}
