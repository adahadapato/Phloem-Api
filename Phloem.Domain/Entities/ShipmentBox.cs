using Phloem.Domain.Enums;
using Phloem.Domain.Models;

namespace Phloem.Domain.Entities;

/// <summary>
/// One box line of a <see cref="Shipment"/>: as the sender DECLARED it when booking, or as staff MEASURED it at the
/// hub (<see cref="Kind"/>). Child of <see cref="Shipment"/>.
/// </summary>
public class ShipmentBox : Entity<Guid>
{
    /// <summary>Required by EF Core.</summary>
    protected ShipmentBox() { }

    internal ShipmentBox(Guid shipmentId, ParcelBoxKind kind, int position, ParcelBox box)
        : base(Guid.CreateVersion7())
    {
        box.EnsureValid();
        ShipmentId = shipmentId;
        Kind = kind;
        Position = position;
        WeightKg = decimal.Round(box.WeightKg, 2, MidpointRounding.AwayFromZero);
        LengthCm = Round(box.LengthCm);
        WidthCm = Round(box.WidthCm);
        HeightCm = Round(box.HeightCm);
        Quantity = box.Quantity;
    }

    /// <summary>The shipment.</summary>
    public Guid ShipmentId { get; private set; }

    /// <summary>Declared by the sender, or measured at the hub.</summary>
    public ParcelBoxKind Kind { get; private set; }

    /// <summary>1, 2, 3… in the order entered.</summary>
    public int Position { get; private set; }

    /// <summary>Real weight of one box (kg).</summary>
    public decimal WeightKg { get; private set; }

    /// <summary>Outside length of one box (cm), or null.</summary>
    public decimal? LengthCm { get; private set; }

    /// <summary>Outside width of one box (cm), or null.</summary>
    public decimal? WidthCm { get; private set; }

    /// <summary>Outside height of one box (cm), or null.</summary>
    public decimal? HeightCm { get; private set; }

    /// <summary>How many identical boxes.</summary>
    public int Quantity { get; private set; }

    /// <summary>The figures as a <see cref="ParcelBox"/>, for pricing.</summary>
    public ParcelBox ToParcelBox() => new(WeightKg, LengthCm, WidthCm, HeightCm, Quantity);

    private static decimal? Round(decimal? cm) =>
        cm is null ? null : decimal.Round(cm.Value, 1, MidpointRounding.AwayFromZero);
}
