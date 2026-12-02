using GYM_project.context;
using GYM_project.Entity;
using GYM_project.Reposaterie.InterFaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GYM_project.Reposaterie.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Member> query= tracking?_dbContext.Members :_dbContext.Members.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate, ct);
                
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public Task<Member?> GetMemberWithCrruntOrUpcomingMembershipAsync(int MemberId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<Member?> GetMemberWithCrruntOrUpcomingMembershipAsync(int MemberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().Include(m => m.MemberSubscriptions.Where(mp => mp.EndDate > now).OrderBy(mp => mp.StartDate).Take(1)).ThenInclude(mp => mp.Plan).FirstOrDefaultAsync(m => m.Id == Member, ct);
        }
        
           
    }
    }
 

