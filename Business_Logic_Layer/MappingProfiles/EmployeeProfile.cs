namespace Business_Logic_Layer.MappingProfiles;

public class EmployeeProfile : Profile
{
    public EmployeeProfile()
    {
        CreateMap<EmployeeRequest, Employee>();
        CreateMap<EmployeeUpdateRequest, Employee>();
        CreateMap<Employee, EmployeeDetailsResponse>();
        CreateMap<EmployeeDetailsResponse, EmployeeUpdateRequest>();
        CreateMap<EmployeeUpdateRequest, EmployeeRequest>();

        CreateMap<Employee, EmployeeResponse>()
            .ForMember(dest => dest.EmployeeType, opt => opt.MapFrom(src => src.EmployeeType.ToString()))
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));
    }
}
