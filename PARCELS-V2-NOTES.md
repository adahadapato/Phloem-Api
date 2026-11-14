# Parcels v2: box sizes, several boxes, fragile, home pickup / hub collection, Nigerian states, LGAs and towns

Only the changed and new files are in this zip, in the repo's folder layout. Copy them over the repo, then:

## 1. Build
Domain was built and tested here (pricing, booking, hub weighing, the seed file). Application was type-checked
against stand-ins for MediatR / FluentValidation. Persistence and Presentation could NOT be built here (NuGet is
blocked in Claude's workspace), so please build the solution on your PC first.

## 2. Migration (on your PC)
    dotnet ef migrations add AddParcelBoxesAndLocations -p Phloem.Persistence -s Phloem.Presentation

New tables: Regions, Districts, Towns, DeliveryZones, ShipmentZoneCharges, ShipmentBoxes.
New columns: ShipmentRoutes (VolumeDivisor default 5000, FragileCharge default 0, HomePickupCharge,
CollectionHubAddress, CollectionHubHours) and Shipments (boxes, choices, location, charges; defaults keep older
parcels as "hub drop-off, to the door, not fragile").

Before running it, add this at the END of the migration's Up() so older parcels show a correct price breakdown:

    migrationBuilder.Sql(@"
        UPDATE Shipments SET
            FreightCharge = COALESCE(FinalPrice, EstimatedPrice),
            EstimatedChargeableWeightKg = CEILING(EstimatedWeightKg * 2) / 2.0,
            ChargeableWeightKg = CASE WHEN WeighedWeightKg IS NULL THEN NULL ELSE CEILING(WeighedWeightKg * 2) / 2.0 END;");

## 3. Seed data
`Seeding/Data/locations/nigeria.json` (copied with the app) is seeded at start-up when Nigeria has no regions yet:
36 states + FCT, 774 LGAs (names checked against Wikidata), 7 starter zones (Lagos, South-West, South-South,
South-East, North-Central and FCT, North-West, North-East) and 122 well-known towns/areas. Ghana later = add
`locations/ghana.json` in the same shape.

## 4. After deploying (Admin → Shipping)
- Routes & prices → each route → Parcel options: fragile charge, home pickup (on + charge), collection hub.
- Routes & prices → Door delivery by zone: a charge per zone (no charge set = door delivery costs nothing extra).
- Zones & towns: move states between zones; check towns customers added.

## 5. Older apps keep working
The MAUI app still sends one weight (estimatedWeightKg / weighedWeightKg) and the state as text: the API treats that
as one box without a size and finds the zone from the state's name. The app's form gets the new fields next.
