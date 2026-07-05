# How Microsoft Copilot Assisted in Building EventEase

This document summarizes how Copilot supported each stage of building the EventEase Blazor application, across Activities 1–3.

## Activity 1: Generating Foundational Code

Copilot was used to scaffold the initial **EventCard** component. I described the requirement — a card that displays event details (name, description, date, location, capacity) and supports two-way data binding so parent pages could both read and update event data — and Copilot generated the base `@code` block with a bindable `[Parameter]` and matching `EventChanged` `EventCallback`. Copilot also suggested the `@bind:event="oninput"` pattern for the inline edit fields so changes register immediately rather than only on blur.

## Activity 2: Debugging and Optimization

Copilot helped identify and resolve several issues:

- **Routing errors**: an early version of the app used a mismatched `@page` route (`/Events` vs the NavMenu linking to `/events` with different casing), which caused 404s on the fallback page. Copilot flagged the case sensitivity issue and helped standardize all routes to lowercase.
- **Input validation gaps**: the initial Registration Form only had `[Required]` attributes. Copilot suggested adding `[EmailAddress]`, `[Phone]`, `[StringLength]`, and `[Range]` attributes so invalid input (bad email formats, out-of-range seat counts) is caught before submission rather than causing runtime errors downstream.
- **Performance/logic issue**: the Attendance Tracker originally allowed unlimited check-ins past an event's capacity. Copilot helped add a guard clause in `EventService.CheckInAttendee()` to reject check-ins once capacity is reached, preventing bad state from accumulating.
- **Null-reference risk**: Copilot pointed out that `EventService.GetEventById()` could return `null` if an invalid ID was passed (e.g., from a stale route), and recommended using nullable (`EventItem?`) return types with proper null checks in the consuming pages.

## Activity 3: Comprehensive Feature Development

For the final feature set, Copilot assisted with:

- **Registration Form**: generating the `EditForm` structure with `DataAnnotationsValidator` and `ValidationSummary`/`ValidationMessage` components wired to the `Registration` model.
- **State management**: recommending a scoped service (`EventSessionState`) registered with `AddScoped` so each user's browser session/circuit maintains its own list of registrations, rather than a static/singleton list that would leak data across users.
- **Attendance Tracker**: generating the table-based UI and the check-in button logic, plus the "duplicate registration" check (same email + event) added to the Registration Form to avoid double sign-ups within a session.
- **Routing between features**: setting up `NavMenu.razor` links (`/`, `/register`, `/attendance`, `/my-registrations`) and verifying `NavLink` active-state matching worked correctly using `Match="NavLinkMatch.All"` only on the home route.

## Overall Reflection

Across all three activities, Copilot was most useful for quickly scaffolding boilerplate (component parameters, validation attributes, EditForm structure) and for pattern-matching common Blazor pitfalls (routing case sensitivity, missing null checks, singleton vs. scoped service lifetimes). Final logic decisions — such as how capacity limits should behave, and what counts as a "duplicate" registration — were reviewed and adjusted manually to match the app's intended behavior.
