# EventEase - Blazor WebAssembly Event Management Application

A modern, responsive event management application built with Blazor WebAssembly (.NET 8).

## 📋 Project Overview

EventEase is a fictional event management platform that allows users to browse events, view detailed information, and register for events with a clean, intuitive interface.

## ✨ Features

### Activity 1: Foundation
- ✅ **Reusable EventCard Component** - Displays event information with two-way data binding
- ✅ **Event List Page** - Browse all available events with mock in-memory data
- ✅ **Routing System** - Navigate between `/events`, `/event/{id}`, `/register`
- ✅ **Navigation Menu** - Consistent navigation with active route highlighting
- ✅ **NotFound Page** - Graceful 404 handling for invalid routes

### Activity 2: Debug & Optimize
- ✅ **Field Validation** - DataAnnotations on Event and Registration models prevent invalid data
- ✅ **Defensive Routing** - EventDetails page validates IDs and handles non-existent events gracefully
- ✅ **Optimized Rendering** - Virtualize component for efficient rendering of event lists
- ✅ **Null Safety** - Defensive checks throughout components prevent null reference exceptions

### Activity 3: Advanced Features
- ✅ **Registration Form** - Complete form with Name and Email validation
- ✅ **State Management** - Scoped RegistrationService tracks registered events across navigation
- ✅ **Attendance Tracking** - Increments attendee count when users register
- ✅ **Duplicate Prevention** - Prevents multiple registrations with the same email
- ✅ **Enhanced UX** - Loading states, success messages, and intuitive navigation flows

## 🏗️ Architecture

```
EventEase/
├── Components/          # Reusable UI components
│   └── EventCard.razor  # Event display component with two-way binding
├── Pages/              # Routable pages
│   ├── Home.razor      # Landing page
│   ├── Events.razor    # Event listing with virtualization
│   ├── EventDetails.razor  # Detailed event view
│   ├── Register.razor  # Registration form with validation
│   └── NotFoundPage.razor  # 404 error page
├── Models/             # Data models
│   ├── Event.cs        # Event model with validation
│   └── Registration.cs # Registration model with validation
├── Services/           # Business logic services
│   ├── EventService.cs # Event data management (Scoped)
│   └── RegistrationService.cs  # Registration state management (Scoped)
├── Layout/             # Layout components
│   ├── MainLayout.razor    # Main application layout
│   └── NavMenu.razor       # Navigation sidebar
└── wwwroot/            # Static files
    └── css/app.css     # Global styles
```

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK or later
- A modern web browser

### Running the Application

1. Navigate to the project directory:
```bash
cd /Users/payaam/repos/blazor-app
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Run the application:
```bash
dotnet run
```

4. Open your browser and navigate to `https://localhost:5001` (or the port shown in console)

## 🤖 Copilot Contributions

### Activity 1: Code Generation

**What Copilot Contributed:**
- **Component Scaffolding**: Copilot helped generate the initial EventCard.razor component structure with proper parameter binding syntax
- **Routing Setup**: Suggested the proper `@page` directive syntax and route parameter handling (`/event/{id:int}`)
- **CSS Architecture**: Recommended component-scoped CSS files (.razor.css) for better organization
- **Mock Data Generation**: Created realistic mock event data with diverse event types and dates

**Debugging Suggestions:**
- Recommended adding null checks in EventCard to prevent rendering errors when EventData is null
- Suggested using `EventCallback<T>` instead of raw Action delegates for better Blazor component interop
- Identified missing `StateHasChanged()` calls needed for UI updates during async operations

### Activity 2: Optimization & Debugging

**What Copilot Contributed:**
- **Virtualization**: Suggested using the `<Virtualize>` component for efficient rendering of event lists
- **Validation Attributes**: Recommended DataAnnotations like `[Required]`, `[StringLength]`, and `[EmailAddress]` for robust validation
- **Defensive Programming**: Helped add validation for route parameters (e.g., checking if `Id <= 0` in EventDetails)
- **Error Boundaries**: Implemented conditional rendering with proper error messages

**Performance Improvements:**
- Use of `Virtualize` component reduces DOM nodes for large event lists
- Component-scoped CSS reduces global style conflicts
- Lazy loading of event data only when needed
- Efficient LINQ queries with `.FirstOrDefault()` instead of loading all data

### Activity 3: Advanced Features

**What Copilot Contributed:**
- **Form Validation**: Generated EditForm with DataAnnotationsValidator and ValidationMessage components
- **Service Pattern**: Suggested proper dependency injection setup with scoped services
- **State Management**: Implemented RegistrationService as a scoped service to maintain state across navigation
- **UX Enhancements**: Added loading states, success messages, and duplicate registration prevention

**Best Practices Implemented:**
- Separation of concerns (Models, Services, Components, Pages)
- Dependency injection for testability
- Component reusability (EventCard used across multiple pages)
- Responsive design with CSS Grid and Flexbox
- Proper async/await patterns
- Null-safe navigation throughout

## 🎨 Design Decisions

### Two-Way Data Binding
The EventCard component uses `[Parameter]` attributes to accept event data and callbacks, enabling parent components to control behavior while maintaining reusability.

### State Management
- **EventService**: Manages mock event data and attendee count updates
- **RegistrationService**: Tracks user registrations in-memory with duplicate prevention
- Both services are registered as **Scoped** to persist state during the user session

### Validation Strategy
- **Model-level validation**: DataAnnotations on Event and Registration models
- **Component-level validation**: Defensive checks in components (null checks, capacity checks)
- **Service-level validation**: Duplicate registration checks in RegistrationService

### UX Considerations
- Clear visual feedback for event availability (full vs. available)
- Loading states during form submission
- Success confirmation after registration
- Breadcrumb navigation (back buttons)
- Responsive design for mobile and desktop

## 📊 Mock Data

The application includes 5 pre-populated events:
1. Tech Conference 2025 (San Francisco)
2. Music Festival (Austin)
3. Startup Pitch Night (New York)
4. Food & Wine Expo (Los Angeles)
5. Marathon Run (Boston)

## 🔄 Routing Structure

| Route | Component | Description |
|-------|-----------|-------------|
| `/` | Home | Landing page with hero section |
| `/events` | Events | List all events with virtualization |
| `/event/{id}` | EventDetails | Detailed event view with defensive routing |
| `/register` | Register | Registration form with validation |
| `/register?eventId={id}` | Register | Pre-selected event registration |
| `*` (any other) | NotFoundPage | 404 error page |

## 🧪 Testing the Application

### Test Scenarios
1. **Browse Events**: Navigate to `/events` and verify all 5 events are displayed
2. **Event Details**: Click "View Details" on any event
3. **Invalid Route**: Try `/event/999` to test 404 handling
4. **Registration**: Register for an event and verify:
   - Attendee count increments
   - Success message displays
   - Duplicate registration is prevented
5. **Full Event**: Register until an event is full, verify registration button is disabled

## 📝 Key Learnings

### What Worked Well
- Component-based architecture makes the app highly maintainable
- Scoped services provide excellent state management for SPA scenarios
- Virtualize component significantly improves performance
- DataAnnotations provide robust, declarative validation

### Challenges Overcome
- **Route Parameter Validation**: Initially, invalid IDs would crash the app. Copilot suggested defensive validation in `OnParametersSet()`
- **State Persistence**: Needed scoped services (not transient) to maintain state across navigation
- **Two-Way Binding**: Understanding EventCallback vs. Action for component communication
- **CSS Scoping**: Component-scoped CSS required specific naming conventions

## 🎓 Project Requirements Met

✅ All Activity 1 requirements (EventCard, list page, routing, NotFound)
✅ All Activity 2 requirements (validation, defensive routing, optimization)
✅ All Activity 3 requirements (registration form, state management, attendance tracking)
✅ Copilot logging documented in this README

## 🔮 Future Enhancements

If this were a production application, potential improvements include:
- Real backend API integration (ASP.NET Core Web API)
- Database persistence (SQL Server, PostgreSQL)
- User authentication (ASP.NET Identity)
- Email confirmation system
- Event search and filtering
- Calendar integration
- Payment processing for paid events
- Admin dashboard for event management

## 📄 License

This project is created for educational purposes as part of a Coursera assignment.

---

**Built with ❤️ using Blazor WebAssembly and GitHub Copilot**

