using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Results;

namespace Phloem.Domain.Interfaces;

/// <summary>Couriers' vehicle details: the courier's own, duplicate checks and the staff list on Admin → Couriers.</summary>
public interface ICourierVehicleRepository : IRepository<CourierVehicle>
{
    /// <summary>A courier's current details (tracked, to replace them), or null.</summary>
    /// <param name="userId">The courier.</param>
    /// <param name="cancellationToken">Stops the query.</param>
    Task<CourierVehicle?> GetCurrentAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Another courier who sent a photo with one of these file hashes (any time), or null.</summary>
    /// <param name="hashes">The new photos' hashes.</param>
    /// <param name="exceptUserId">The courier sending them (their own older photos don't count).</param>
    /// <param name="cancellationToken">Stops the query.</param>
    Task<Guid?> FindOtherUserWithPhotoAsync(IReadOnlyCollection<string> hashes, Guid exceptUserId,
                                            CancellationToken cancellationToken = default);

    /// <summary>Another courier whose CURRENT, not-rejected vehicle has this registration number, or null.</summary>
    /// <param name="registrationNumber">Tidied plate (capitals and digits).</param>
    /// <param name="exceptUserId">The courier sending it.</param>
    /// <param name="cancellationToken">Stops the query.</param>
    Task<Guid?> FindOtherUserWithRegistrationAsync(string registrationNumber, Guid exceptUserId,
                                                   CancellationToken cancellationToken = default);

    /// <summary>Admin → Couriers: current details, waiting ones oldest first, others newest first (read-only).</summary>
    /// <param name="status">Only this status; null = waiting.</param>
    /// <param name="countries">Only these countries; null = all.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cancellationToken">Stops the query.</param>
    Task<PagedResult<CourierVehicle>> GetForStaffAsync(VehicleCheckStatus? status,
                                                       IReadOnlyCollection<Country>? countries,
                                                       PageRequest page,
                                                       CancellationToken cancellationToken = default);

    /// <summary>How many wait for staff (the number in the menu).</summary>
    /// <param name="countries">Only these countries; null = all.</param>
    /// <param name="cancellationToken">Stops the query.</param>
    Task<int> CountWaitingAsync(IReadOnlyCollection<Country>? countries, CancellationToken cancellationToken = default);
}
