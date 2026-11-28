# Door safety (28 Nov 2026)

Built on `main` at bbab9e9. Goes with the website and app changes of the same day.

## What it does
- **Door word + handover PIN** (`DoorCode`): made when a food order is sent out or a parcel goes out for delivery
  (kept if the courier changes). Word like "MANGO 47" (both apps show it); 4-digit PIN (only the customer / parcel
  sender sees it). Cryptographically random.
- **Customer's order page / sender's parcel page** (only while on its way): `doorCheck` with the courier's
  passport photo (10-minute link), first name, vehicle type/colour/make and number plate, the door word, the PIN and
  the country's emergency number (999 UK, 112 Nigeria and Ghana).
- **Courier's "My deliveries"**: `doorWord` + `hasHandoverPin` on each job.
- **Delivered**: new form fields `handoverPin`, `latitude`, `longitude`, `accuracy`.
  - Handed over **in person** → the PIN is required. Other ways (front door, neighbour…) can skip it.
  - Wrong PIN → counted; after 5 the PIN stops working (no guessing); the courier can still leave it with a photo.
  - The proof stores `PinConfirmed` and the phone's location. The timeline/emails say "(PIN confirmed)".
  - **Location is staff only**: admin order page and staff parcel page (`forStaff`), never customers or shops.
  - Orders/parcels sent out before this change have no code → no PIN asked.
- **"This isn't my courier"** (`POST /api/couriers/concerns` `{ kind: Order|Parcel, reference, note }`): only the
  customer's own delivery while on its way. Saves a `CourierConcern`, emails the team inbox "URGENT…" at once, and
  tells the customer not to open the door + the emergency number.
- **Admin → Couriers → Alerts** (`/api/admin/couriers/concerns`, list ?closed=, /count, /{id}/close `{ note }`,
  permission `couriers.manage`, the person's countries). StaffAction 36 `CourierConcernClosed`.

## Steps on your PC
1. Copy the zip over the solution; `dotnet build`.
2. `dotnet ef migrations add AddDoorSafety -p Phloem.Persistence -s Phloem.Presentation`
   Expected: new table `CourierConcerns`; on `Orders` and `Shipments`: `DoorCode_Word`, `DoorCode_Pin`,
   `DoorCode_WrongPins`, `DeliveryProof_PinConfirmed` (default false), `DeliveryProof_Latitude`,
   `DeliveryProof_Longitude`, `DeliveryProof_AccuracyMeters`. Nothing else.
3. `dotnet build`, push.

## App
Location permission added (Android `ACCESS_FINE_LOCATION` / `ACCESS_COARSE_LOCATION`, iOS + Mac
`NSLocationWhenInUseUsageDescription`). If the courier refuses, the delivery still goes through without a location.

## Privacy Policy (owners + lawyer)
Add: the courier's location at hand-over (staff only, for disputes), the customer sees the courier's photo, first
name and vehicle while a delivery is on its way, and "This isn't my courier" alerts are kept as a record.

## Checked here
All changed C# files parse (tree-sitter); full build on your PC. Website: tsc + lint + build pass; checked in Chrome
against a mocked API (order page door card, My deliveries + Delivered form with PIN, Admin → Couriers → Alerts) at
desktop and phone width.
