using GYM_project.Entity;
using System.Linq.Expressions;

namespace GYM_project.Reposaterie.InterFaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);

        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default);
        Task<Member?> GetMemberWithCrruntOrUpcomingMembershipAsync(int MemberId, CancellationToken ct = default);
        Task<Member?> GetMemberWithCrruntOrUpcomingMembershipAsync(int MemberId , DateTime now, CancellationToken ct = default);



    }
}

        
    

