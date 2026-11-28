# Courier registration, part 2: documents + staff approval (28 Nov 2026)

Built on `main` at 3a49a2c (vehicle check). Goes with the website and app changes of the same day.

## Owners' decisions (28 Nov 2026)
- **Same checks for every courier**: independent couriers, a shop's riders, and sellers who deliver their own orders.
- **Documents:** everyone: passport photograph. Nigeria: NIN always. Motorbike / keke / car / van: driving licence
  (UK: UK driving licence). On foot / bicycle / e-bike: national ID instead (NIN, Ghana Card, passport or photo ID).
- **Who approves:** Admins and Country Managers (permission `couriers.manage`, their countries).
- 18 or over (date of birth on the profile).

## What changed
- **Domain:** `CourierRegistration` (one per person; Draft → WaitingForStaff → Approved / Rejected) with
  `CourierDocument` children (one per type: file, tidied number, status, rejection reason). `CourierRequirements`
  (the rules above, number formats: NIN 11 digits, Ghana Card GHA-123456789-0, others 5–20 letters/digits).
  `DocumentFile` now also allows `image/webp` (photographed documents). New `CourierErrors`, StaffActions 33–35,
  `AuthErrors.CourierThroughRegistration`.
- **Documents** in PRIVATE storage (`couriers/documents/{userId}/…`): photos go through the image pipeline (GPS and
  all metadata removed, WebP); PDFs kept as they are (real type read from the bytes).
- **Approve** (one transaction): registration + documents accepted, the waiting vehicle approved, **Courier role
  given**; audited; written on the vehicle's AI call; the person is emailed. **Reject**: a reason + which documents
  (and whether the vehicle) to give again; emailed.
- **Who can deliver now needs an approved registration:** `CourierDirectory` (all courier pickers: shops, parcel
  staff) and **"I'll deliver it myself"** (sellers must be approved couriers; otherwise
  `Courier.SellerNotApproved`). The shop's courier list only offers "Me" to approved sellers.
- **Admin → Users can't give the Courier role any more** (it can still be taken away).
- **Duplicates for staff:** the same ID / licence number given by someone else is flagged.

## Endpoints
| Method | Path | Who |
|---|---|---|
| GET | `/api/couriers/me/registration` | signed in |
| POST | `/api/couriers/me/documents` (multipart: `type`, `number`, `file`) | signed in |
| POST | `/api/couriers/me/registration/submit` | signed in |
| GET | `/api/admin/couriers/registrations?status=&page=&pageSize=` | `couriers.manage` |
| GET | `/api/admin/couriers/registrations/count` | `couriers.manage` |
| GET | `/api/admin/couriers/registrations/{id}` (audited) | `couriers.manage` |
| POST | `/api/admin/couriers/registrations/{id}/approve` `{ "note": null }` | `couriers.manage` |
| POST | `/api/admin/couriers/registrations/{id}/reject` `{ "note", "redoDocuments": ["NationalId"], "redoVehicle": false }` | `couriers.manage` |

## Steps on your PC
1. Copy the zip over the solution; `dotnet build`.
2. `dotnet ef migrations add AddCourierRegistrations -p Phloem.Persistence -s Phloem.Presentation`
   (new tables `CourierRegistrations`, `CourierDocuments`; nothing else should change).
3. `dotnet build`, then push.

## ⚠ Existing couriers
Anyone given the Courier role by hand before today **no longer appears in courier lists** until they register in the
app and are approved (owners' rule: same checks for everyone). The same goes for sellers choosing "I'll deliver it
myself". Ask existing couriers to register before deploying, or deploy when no deliveries are in progress.

## Checked here
All changed C# files parse (tree-sitter). Full build not possible in Claude's workspace (no .NET SDK / NuGet): build
on your PC first and send me any errors.
