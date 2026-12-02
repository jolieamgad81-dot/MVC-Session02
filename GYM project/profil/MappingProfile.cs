using AutoMapper;
using AutoMapper.Execution;
using GYM_project.viewModels.Members;

namespace GYM_project.profil
{
    public class MappingProfile:Profile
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
    .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
    .ForMember(d => d.PlanName, o => o.MapFrom(s => s.MemberSubscription.Select(mp => mp.Plan.Name).FirstOrDefault()))
    .ForMember(d => d.MembershipStartDate,
        o => o.MapFrom(s => s.MemberSubscriptions.Any()
            ? s.MemberSubscriptions.First().StartDate.ToShortDateString() : null))
    .ForMember(d => d.MembershipEndDate,
        o => o.MapFrom(s => s.MemberSubscriptions.Any()
            ? s.MemberSubscriptions.First().EndDate.ToShortDateString() : null))
    .ForMember(d => d.MembershipStatus, o => o.Ignore());
        }
    }

}
        }

    }
    

