# Reviews after delivery

Customers rate a delivered food order or parcel with 1–5 stars and an optional comment, once, within 60 days.

## The rules
- **Stars count at once.** A food order's stars go straight into the shop's rating (`Vendor.AddRating`).
- **Comments:**
  - The AI checks each comment (prompt `reviews.check`, editable in Admin → AI Prompts).
  - If the AI rates it clean, it goes on the site at once.
  - If the AI flags it or can't check it, it waits in Admin → Moderation → Reviews.
  - If "Hold everything for a person" is on, every comment waits.
- **Public reviews:** a review shows on the site only if it is published, has a comment, and the customer ticked "Show my comment on Phloem".
  - It shows as the first name and initial ("Chioma A.") with the place ("Order from Mama's Kitchen" or "Manchester → Lagos").
  - Home and Send a parcel show nothing until there are 3 public reviews. A shop page shows any it has.
- **Admin → Reviews** (needs the Shops.Manage permission, filtered to your countries): lists every review. Staff can:
  - **Hide** a published comment. A note is required and the stars still count.
  - **Put back** a hidden or rejected comment.
  - Both actions are recorded in the audit log.
- **Invitation emails:** every 30 minutes, orders and parcels delivered between 3 hours and 14 days ago get one "How did we do?" email, linking to `/orders/{n}?review=1` or `/shipments/{t}?review=1`.
  - Respects the "Order updates" notification setting.
  - Each order or parcel is invited only once.
  - Nothing is sent if it has already been reviewed.

## Endpoints
| | |
|---|---|
| `GET/POST /api/orders/{orderNumber}/review` | Rate card for an order (signed in, own order) |
| `GET/POST /api/shipments/{trackingNumber}/review` | Rate card for a parcel |
| `GET /api/reviews?kind=&vendorId=&take=` | Public reviews (anyone; cached 10 min) |
| `GET /api/admin/reviews?status=&page=&pageSize=` | Admin list |
| `POST /api/admin/reviews/{id}/hide` `{ note }` / `POST …/show` | Hide / put back |

## Database
New table `Reviews`, plus `ReviewInvitedAtUtc` columns (and an index) on `Orders` and `Shipments`.

```
dotnet ef migrations add AddReviews -p Phloem.Persistence -s Phloem.Presentation
dotnet ef database update -p Phloem.Persistence -s Phloem.Presentation
```

Orders and parcels delivered more than 14 days before you deploy are never invited, so nobody gets a flood of old emails.
