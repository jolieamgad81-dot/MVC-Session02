using AutoMapper;
using GYM_project.Entity;
using GYM_project.viewModels.Members;

namespace GYM_project.profil
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<Member, MemberDetailViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToString("dd MMM yyyy")))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                    $"{src.Address.BuildingNmber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src =>
                    src.memberShips.Select(ms => ms.Plan.Name).FirstOrDefault()))
                .ForMember(dest => dest.MembershipStartDate, opt => opt.MapFrom(src =>
                    src.memberShips.Any() ? src.memberShips.First().StartDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipEndDate, opt => opt.MapFrom(src =>
                    src.memberShips.Any() ? src.memberShips.First().EndDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipStatus, opt => opt.Ignore());
        }
    }
}
