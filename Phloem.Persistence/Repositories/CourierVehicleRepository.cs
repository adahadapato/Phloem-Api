using Microsoft.EntityFrameworkCore;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Results;

namespace Phloem.Persistence.Repositories;

/// <summary><see cref="ICourierVehicleRepository"/> with EF Core.</summary>
internal sealed class CourierVehicleRepository(PhloemDbContext context)
    : Repository<CourierVehicle>(context), ICourierVehicleRepository
{
    /// <inheritdoc />
    public Task<CourierVehicle?> GetCurrentAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Set.Where(v => v.UserId == userId && v.Status != VehicleCheckStatus.Replaced)
           .OrderByDescending(v => v.SubmittedAtUtc)
           .FirstOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<Guid?> FindOtherUserWithPhotoAsync(IReadOnlyCollection<string> hashes, Guid exceptUserId,
                                                         CancellationToken cancellationToken = default)
    {
        if (hashes.Count == 0) return null;
        var list = hashes.Select(h => h.Trim().ToUpperInvariant()).ToList();   // stored in capitals (ImageFile)
        return await Set.AsNoTracking()
                        .Where(v => v.UserId != exceptUserId
                                 && ((v.FrontPhoto != null && list.Contains(v.FrontPhoto.Hash))
                                     || (v.SidePhoto != null && list.Contains(v.SidePhoto.Hash))))
                        .Select(v => (Guid?)v.UserId)
                        .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<Guid?> FindOtherUserWithRegistrationAsync(string registrationNumber, Guid exceptUserId,
                                                          CancellationToken cancellationToken = default) =>
        Set.AsNoTracking()
           .Where(v => v.UserId != exceptUserId
                    && v.RegistrationNumber == registrationNumber
                    && (v.Status == VehicleCheckStatus.WaitingForStaff || v.Status == VehicleCheckStatus.Approved))
           .Select(v => (Guid?)v.UserId)
           .FirstOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public Task<PagedResult<CourierVehicle>> GetForStaffAsync(VehicleCheckStatus? status,
                                                              IReadOnlyCollection<Country>? countries,
                                                              PageRequest page,
                                                              CancellationToken cancellationToken = default)
    {
        var wanted = status ?? VehicleCheckStatus.WaitingForStaff;
        var query = InCountries(countries).Where(v => v.Status == wanted);
        query = wanted == VehicleCheckStatus.WaitingForStaff
            ? query.OrderBy(v => v.SubmittedAtUtc)
            : query.OrderByDescending(v => v.DecidedAtUtc ?? v.SubmittedAtUtc);
        return ToPagedAsync(query, page, cancellationToken);
    }

    /// <inheritdoc />
    public Task<int> CountWaitingAsync(IReadOnlyCollection<Country>? countries,
                                       CancellationToken cancellationToken = default) =>
        InCountries(countries).CountAsync(v => v.Status == VehicleCheckStatus.WaitingForStaff, cancellationToken);

    private IQueryable<CourierVehicle> InCountries(IReadOnlyCollection<Country>? countries)
    {
        IQueryable<CourierVehicle> query = Set.AsNoTracking();
        if (countries is not null)
        {
            var covered = countries.ToList();
            query = query.Where(v => covered.Contains(v.Country));
        }
        return query;
    }
}
