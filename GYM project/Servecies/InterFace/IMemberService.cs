using GYM_project.viewModels.Members;

namespace GYM_project.Servecies.InterFace
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

        Task<MemberDetailViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default);
    }
}
