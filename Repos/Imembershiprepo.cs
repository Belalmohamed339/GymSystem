using GymSystem.Entities;
using System.Linq.Expressions;

namespace GymSystem.Repos
{
    public interface Imembershiprepo
    {
       public Task<bool>anyasync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
    }
}
