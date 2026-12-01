
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using CommunityEventScheduler.Models;
using CommunityEventScheduler.Data;

namespace CommunityEventScheduler.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Everyone can explore community events.
        [AllowAnonymous]
        public async Task<IActionResult> Index(
            string? city,
            int? categoryId,
            DateTime? eventDate)
        {
            var events = _context.Events
                .Include(e => e.Location)
                .Include(e => e.EventCategory)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(city))
            {
                events = events.Where(e =>
                    e.Location != null &&
                    e.Location.City == city);
            }

            if (categoryId.HasValue)
            {
                events = events.Where(e =>
                    e.EventCategoryId == categoryId.Value);
            }

            if (eventDate.HasValue)
            {
                DateTime selectedDate = eventDate.Value.Date;

                events = events.Where(e =>
                    e.EventDate.Date == selectedDate);
            }

            ViewBag.Cities = await _context.Locations
                .Select(l => l.City)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            ViewBag.Categories = await _context.EventCategories
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.SelectedCity = city;
            ViewBag.SelectedCategoryId = categoryId;
            ViewBag.SelectedEventDate = eventDate;

            var result = await events
                .OrderBy(e => e.EventDate)
                .ToListAsync();

            return View(result);
        }

        // Only admins can see all bookings.
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Bookings()
        {
            // Get all bookings with location and category.
            var bookings = await _context.Events
                .Include(e => e.Location)
                .Include(e => e.EventCategory)
                .OrderByDescending(e => e.BookingCreatedAt)
                .ToListAsync();

            // Send the bookings to the view.
            return View(bookings);
        }

        // Admin can approve a pending booking.
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveBooking(int? id)
        {
            if (id == null)
                return NotFound();

            var eventItem = await _context.Events.FindAsync(id);

            if (eventItem == null)
                return NotFound();

            // Only pending bookings can be approved.
            if (eventItem.BookingStatus != "Pending")
                return BadRequest("Only pending bookings can be approved.");

            eventItem.BookingStatus = "Approved";
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Bookings));
        }

        // Admin can reject a pending booking.
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectBooking(int? id)
        {
            if (id == null)
                return NotFound();

            var eventItem = await _context.Events.FindAsync(id);

            if (eventItem == null)
                return NotFound();

            // Only pending bookings can be rejected.
            if (eventItem.BookingStatus != "Pending")
                return BadRequest("Only pending bookings can be rejected.");

            eventItem.BookingStatus = "Rejected";
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Bookings));
        }

        // Admin can cancel an approved booking.
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelBooking(int? id)
        {
            if (id == null)
                return NotFound();

            var eventItem = await _context.Events.FindAsync(id);

            if (eventItem == null)
                return NotFound();

            // Only approved bookings can be cancelled.
            if (eventItem.BookingStatus != "Approved")
                return BadRequest("Only approved bookings can be cancelled.");

            eventItem.BookingStatus = "Cancelled";
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Bookings));
        }

        // Everyone can see event details.
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var eventItem = await _context.Events
                .Include(e => e.Location)
                .Include(e => e.EventCategory)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (eventItem == null)
                return NotFound();

            return View(eventItem);
        }

        // Only logged-in users can create events.
        [Authorize]
        public async Task<IActionResult> Create()
        {
            PopulateDropdowns();

            // NEW: Load active payment plans for the booking form.
            await PopulatePaymentPlansAsync();

            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            // NEW: Accept the selected plan ID, but not the price.
            [Bind("Title,EventDate,StartTime,EndTime,Description,Organizer,LocationId,EventCategoryId,PaymentPlanId")]
            Event eventItem)
        {
            ModelState.Remove(nameof(Event.Location));
            ModelState.Remove(nameof(Event.EventCategory));

            if (ModelState.IsValid)
            {
                // NEW: Find the selected active payment plan.
                var paymentPlan = await _context.PaymentPlans
                    .FirstOrDefaultAsync(p =>
                        p.Id == eventItem.PaymentPlanId &&
                        p.IsActive);

                // NEW: Reject missing or inactive payment plans.
                if (paymentPlan == null)
                {
                    ModelState.AddModelError(
                        nameof(Event.PaymentPlanId),
                        "Please select a valid payment plan.");
                }

                // Check if the selected location exists.
                var location = await _context.Locations
                    .FindAsync(eventItem.LocationId);

                if (location == null)
                {
                    ModelState.AddModelError(
                        nameof(Event.LocationId),
                        "Please select a valid location.");
                }
                else
                {
                    // Check if this date is already booked in the city.
                    bool hasConflict = await HasBookingConflict(
                        eventItem.EventDate,
                        eventItem.LocationId);

                    if (hasConflict)
                    {
                        ModelState.AddModelError(
                            nameof(Event.EventDate),
                            "This date is already booked in this city. Please choose another date or location.");
                    }
                }

                if (ModelState.IsValid && paymentPlan != null)
                {
                    string? userId = User.FindFirstValue(
                        ClaimTypes.NameIdentifier);

                    if (string.IsNullOrEmpty(userId))
                        return Challenge();

                    // The server assigns the event owner.
                    eventItem.CreatedByUserId = userId;

                    // A new booking starts as Pending.
                    eventItem.BookingStatus = "Pending";

                    // Payment starts as Unpaid.
                    eventItem.PaymentStatus = "Unpaid";

                    // NEW: Save the selected payment plan.
                    eventItem.PaymentPlanId = paymentPlan.Id;

                    // NEW: Save the original price from the database.
                    eventItem.BookingAmount = paymentPlan.Price;

                    // Save when the booking was created.
                    eventItem.BookingCreatedAt = DateTime.UtcNow;

                    _context.Events.Add(eventItem);
                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Index));
                }
            }

            // Return to the form if there is an error.
            PopulateDropdowns(eventItem);

            // NEW: Reload the plans when the form has an error.
            await PopulatePaymentPlansAsync(eventItem.PaymentPlanId);

            return View(eventItem);
        }

        // Only the owner or an authorized admin can edit.
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var eventItem = await _context.Events.FindAsync(id);

            if (eventItem == null)
                return NotFound();

            if (!CanManageEvent(eventItem))
                return Forbid();

            PopulateDropdowns(eventItem);
            return View(eventItem);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int? id,
            [Bind("Id,Title,EventDate,StartTime,EndTime,Description,Organizer,LocationId,EventCategoryId")]
            Event eventItem)
        {
            if (id == null || id != eventItem.Id)
                return NotFound();

            // Load the real event from the database.
            var existingEvent = await _context.Events.FindAsync(id);

            if (existingEvent == null)
                return NotFound();

            // Check ownership before making changes.
            if (!CanManageEvent(existingEvent))
                return Forbid();

            ModelState.Remove(nameof(Event.Location));
            ModelState.Remove(nameof(Event.EventCategory));

            if (ModelState.IsValid)
            {
                // Update only allowed fields.
                existingEvent.Title = eventItem.Title;
                existingEvent.EventDate = eventItem.EventDate;
                existingEvent.StartTime = eventItem.StartTime;
                existingEvent.EndTime = eventItem.EndTime;
                existingEvent.Description = eventItem.Description;
                existingEvent.Organizer = eventItem.Organizer;
                existingEvent.LocationId = eventItem.LocationId;
                existingEvent.EventCategoryId = eventItem.EventCategoryId;

                // CreatedByUserId is never changed here.
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            PopulateDropdowns(eventItem);
            return View(eventItem);
        }

        // Only the owner or an authorized admin can delete.
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var eventItem = await _context.Events
                .Include(e => e.Location)
                .Include(e => e.EventCategory)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (eventItem == null)
                return NotFound();

            if (!CanManageEvent(eventItem))
                return Forbid();

            return View(eventItem);
        }

        [Authorize]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            if (id == null)
                return NotFound();

            var eventItem = await _context.Events.FindAsync(id);

            if (eventItem == null)
                return NotFound();

            if (!CanManageEvent(eventItem))
                return Forbid();

            _context.Events.Remove(eventItem);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Check for another event on the same date
        /// </summary>
        /// <param name="eventDate"></param>
        /// <param name="locationId"></param>
        /// <param name="excludeEventId"></param>
        /// <returns></returns>
        /// <remarks>Checks for events in the same city and state.</remarks>
        private async Task<bool> HasBookingConflict(
            DateTime eventDate,
            int locationId,
            int? excludeEventId = null)
        {
            // Find the selected location.
            var location = await _context.Locations
                .FindAsync(locationId);

            if (location == null)
                return false;

            /// <summary>
            ///    Check if another event is already booked.
            /// </summary>
            return await _context.Events.AnyAsync(e =>
                e.EventDate.Date == eventDate.Date &&
                e.Location != null &&
                e.Location.City == location.City &&
                e.Location.State == location.State &&
                (!excludeEventId.HasValue ||
                 e.Id != excludeEventId.Value));
        }

        /// <summary>
        ///    Check if the logged-in user owns this event.
        /// </summary>
        /// <param name="eventItem"></param>
        /// <returns></returns>
        /// <remarks>Admin access works when the Admin role is configured.</remarks>
        private bool CanManageEvent(Event eventItem)
        {
            string? userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return false;

            if (User.IsInRole("Admin"))
                return true;

            return eventItem.CreatedByUserId == userId;
        }

        // NEW: Fill the payment plan dropdown with active plans.
        private async Task PopulatePaymentPlansAsync(
            int? selectedPlanId = null)
        {
            var plans = await _context.PaymentPlans
                .Where(p => p.IsActive)
                .OrderBy(p => p.DisplayOrder)
                .ThenBy(p => p.Id)
                .ToListAsync();

            // NEW: Show the plan name and price together.
            var planOptions = plans.Select(p => new
            {
                p.Id,
                Name = $"{p.Name} - ${p.Price:0.00}"
            }).ToList();

            ViewData["PaymentPlanId"] = new SelectList(
                planOptions,
                "Id",
                "Name",
                selectedPlanId
            );
        }

        // Fill Location and Category dropdowns.
        private void PopulateDropdowns(Event? eventItem = null)
        {
            var locations = _context.Locations
                .Select(location => new
                {
                    location.Id,
                    Name = location.City + ", " + location.State
                })
                .ToList();

            ViewData["LocationId"] = new SelectList(
                locations,
                "Id",
                "Name",
                eventItem?.LocationId
            );

            ViewData["EventCategoryId"] = new SelectList(
                _context.EventCategories,
                "Id",
                "Name",
                eventItem?.EventCategoryId
            );
        }
    }
}
