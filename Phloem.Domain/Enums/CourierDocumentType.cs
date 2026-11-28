namespace Phloem.Domain.Enums;

/// <summary>Documents a courier gives when registering (which ones depend on the country and vehicle:
/// <see cref="Rules.CourierRequirements"/>).</summary>
public enum CourierDocumentType
{
    /// <summary>A passport-style photo of the courier's face (shown to customers at delivery later). Every courier.</summary>
    PassportPhoto = 1,

    /// <summary>National ID: NIN slip or card (Nigeria), Ghana Card (Ghana), passport or photo ID card (UK).</summary>
    NationalId = 2,

    /// <summary>Driving licence (motorbike, keke, car, van).</summary>
    DrivingLicence = 3
}
