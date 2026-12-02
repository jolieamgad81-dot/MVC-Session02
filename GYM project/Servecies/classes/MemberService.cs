using AutoMapper;
using GYM_project.Reposaterie.InterFaces;
using GYM_project.Servecies.InterFace;
using GYM_project.viewModels.Members;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace GYM_project.Servecies.classes
{
    public class MemberService : IMemberService

    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository ,IMapper mapper)
        {
            _memberRepository = memberRepository;
           _mapper = mapper;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var membrs= await _memberRepository.GetAllAsync(ct);
            var ViewModel = _mapper.Map<IEnumerable<MemberViewModel>>(membrs);
            return ViewModel;
        }

        public async Task<MemberDetailViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;

            var member = await _memberRepository.GetMemberWithCrruntOrUpcomingMembershipAsync(memberId, now, ct);

            if (member is null) return null;

            var viewModel = _mapper.Map<MemberDetailViewModel>(member);

            var membership = member.MemberSubscriptions.FirstOrDefault();

            if (membership is not null)
                viewModel.MembershipStatus = membership.Status;

            return viewModel;
        }
    }
}
    
