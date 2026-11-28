using Microsoft.EntityFrameworkCore;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Results;

namespace Phloem.Persistence.Repositories;

/// <summary><see cref="ICourierConcernRepository"/> with EF Core.</summary>
internal sealed class CourierConcernRepository(PhloemDbContext context)
    : Repository<CourierConcern>(context), ICourierConcernRepository
{
    /// <inheritdoc />
    public Task<PagedResult<CourierConcern>> GetForStaffAsync(bool open, IReadOnlyCollection<Country>? countries,
                                                              PageRequest page,
                                                              CancellationToken cancellationToken = default)
    {
        var query = InCountries(countries).Where(c => c.IsClosed != open);
        query = open ? query.OrderBy(c => c.RaisedAtUtc) : query.OrderByDescending(c => c.ClosedAtUtc);
        return ToPagedAsync(query, page, cancellationToken);
    }

    /// <inheritdoc />
    public Task<int> CountOpenAsync(IReadOnlyCollection<Country>? countries, CancellationToken cancellationToken = default) =>
        InCountries(countries).CountAsync(c => !c.IsClosed, cancellationToken);

    private IQueryable<CourierConcern> InCountries(IReadOnlyCollection<Country>? countries)
    {
        IQueryable<CourierConcern> query = Set.AsNoTracking();
        if (countries is not null)
        {
            var covered = countries.ToList();
            query = query.Where(c => covered.Contains(c.Country));
        }
        return query;
    }
}
