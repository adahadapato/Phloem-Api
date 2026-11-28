# Courier registration, part 1: vehicle details + AI vehicle check (28 Nov 2026)

Built on `main` at e9f991c ("Api: Dish cards say how the dish name is said").

## What it does

1. A signed-in person (this is how someone becomes a courier) sends their vehicle details:
   how they get around (`OnFoot`, `Bicycle`, `EBike`, `Motorbike`, `Keke`, `Car`, `Van`), the registration number
   (required for motorbike, keke, car and van), make, colour, and two **live-camera** photos: the front (with the
   number plate) and the side. No photos on foot.
2. The photos are processed like proof-of-delivery photos (upright, ALL metadata incl. GPS removed, max ~1600 px,
   WebP) and saved in **private** storage (`couriers/vehicles/{userId}/yyyy/MM/front-….webp`).
3. **Duplicate check:** the same photo (file hash) sent by another courier, or the same number plate on another
   courier's current vehicle → flagged for staff (the courier is not told).
4. **AI check at once** (new prompt `courier.vehicle`, editable on Admin → AI Prompts). The AI gets ONLY the country
   and the two photos, NOT what the courier chose or typed. It answers `vehicleType`, `plateText`, `plateVisible`,
   `realPhoto`, `reason`. The Domain (`CourierVehicle.RecordAiReading`) compares:
   - right kind of vehicle (bicycle and e-bike count as each other),
   - plate read = plate typed (letters/digits only, allowing O/0, I/1, S/5, B/8, Z/2 mix-ups),
   - a real photo (not a screen, printout or downloaded picture),
   - no duplicates.
   All fit → **"Looks right"** (green tick). Otherwise **"Needs a close look"**. AI off / over the monthly cap / bad
   answer → **"Not checked by the AI"**. The request never fails because of the AI.
5. The courier gets hints they can fix straight away (wrong type chosen, plate not readable, not a real photo) and can
   send again (max 6 times per hour per person). Each sending is kept; the newest replaces the older one.
6. **A person always decides** on Admin → Couriers (permission `couriers.manage`, the person's countries): list with
   the finding, one vehicle with photos (opening it is audited), approve or reject with a reason the courier sees.
   The decision is written against the AI call (training data, like moderation).

## Endpoints

| Method | Path | Who |
|---|---|---|
| GET | `/api/couriers/me/vehicle` | signed in (204 when none sent) |
| POST | `/api/couriers/me/vehicle` (multipart: `mobility`, `registrationNumber`, `make`, `colour`, `frontPhoto`, `sidePhoto`) | signed in, rate-limited 6/hour |
| GET | `/api/admin/couriers/vehicles?status=WaitingForStaff\|Approved\|Rejected&page=&pageSize=` | `couriers.manage` |
| GET | `/api/admin/couriers/vehicles/count` | `couriers.manage` |
| GET | `/api/admin/couriers/vehicles/{id}` (audited) | `couriers.manage` |
| POST | `/api/admin/couriers/vehicles/{id}/approve` body `{ "note": "…" }` (optional) | `couriers.manage` |
| POST | `/api/admin/couriers/vehicles/{id}/reject` body `{ "note": "why" }` | `couriers.manage` |

## AI core change (affects every AI job, safely)

`AiJsonRequest` has a new optional `Images` list (`AiImage`: label, bytes, media type; max 4 per call; WebP / JPEG /
PNG). Photos go into the same user message after the JSON as `DataContent` (the Anthropic SDK sends them as image
blocks). Text-only jobs are sent exactly as before. The AI log records "[+ 2 photo(s): front (image/webp, 180 KB); …]",
never the photo itself.

## Steps on your PC

1. Copy the files from the zip over the solution (paths are the same).
2. `dotnet build`
3. `dotnet ef migrations add AddCourierVehicles -p Phloem.Persistence -s Phloem.Presentation`
   (new table `CourierVehicles` with the two photos as owned columns `FrontPhoto_…` / `SidePhoto_…`).
4. Run, then try it in Swagger. **Test mode (`Ai:Provider = Fake`)**: the fake AI always says "motorbike, plate
   LND123AB". So send `Motorbike` + `LND 123 AB` to see the green tick, and e.g. `Car` or another number to see the
   hints.
5. Push; the migration runs as usual.

## For the owners

- **Admins** can use Admin → Couriers at once (they hold every permission).
- **Country Managers:** `couriers.manage` is in their preset, but presets are only applied to job roles that have no
  permissions yet. On an existing database, tick **couriers.manage** for Country Manager on Staff → Job roles.
- **Privacy Policy:** add courier vehicle details and photos (private, kept as a record), and that the photos are sent
  to Anthropic (the AI provider) for the vehicle check. Lawyer to review with the other courier changes.

## Not in this step (next)

- Website: Admin → Couriers page and menu count; labels for the new permission and audit actions (30–32).
- App (MAUI): "My vehicle" page with the live camera (front + side), no gallery.
- The rest of registration: ID documents (NIN / licence), passport photo, liveness check, face match, approval of the
  courier as a whole (giving the Courier role), phone binding + fingerprint. See `claude/phloem-couriers.md`.
- Parked: vehicle ownership documents (V5C / vehicle licence).

## Checked here

All 33 changed/new C# files parse (tree-sitter C#). A full build wasn't possible in Claude's workspace (no .NET SDK /
NuGet access), so please build on your PC first. Confirmed in the Anthropic C# SDK source that `DataContent` images
become base64 image blocks.
