# C# Windows Forms — Four Assignments

This project contains four separate Windows Forms opened from a simple main menu:

1. Hotel Booking System
2. Flight Booking System
3. Vehicle Rental Management System
4. Course Registration Fee System

## Requirements
- Windows
- Visual Studio 2022 with the **.NET desktop development** workload
- .NET 8 SDK

## Open and run
1. Extract the ZIP file.
2. Open `FourAssignments.csproj` in Visual Studio.
3. If Visual Studio asks to restore packages, allow it.
4. Press **F5** to run.
5. Select one of the four assignments from the main menu.

## Notes about assumptions
- The Hotel handout's room-rate names (Standard, Normal, Hight) do not exactly match its capacity names (Standard, Deluxe, Suite). This implementation maps Standard to 2 guests, Normal to 4, and Hight to 6. Confirm this with the teacher if needed.
- The Flight handout refers to ticket price but does not give a price/rate. The form therefore includes a Ticket Price input with `$200` as an editable example value. No excess baggage fee was specified, so none is added.
- Currency uses the computer's current culture. If it displays another currency symbol, use the numeric totals as the calculation result or change Windows regional settings.

## Learn before presenting
Review each `Calculate()` method and be ready to explain:
- `TryParse()` validates numeric input.
- `if` statements reject invalid values and enforce assignment rules.
- `decimal` is used for money.
- `switch` chooses the fee/rate based on the selected option.
- `ClearForm()` resets the controls.
- `Close()` closes the current form.

The controls are created in C# code at runtime rather than through Visual Studio's drag-and-drop Designer. This keeps the project compact and easy to open, but the forms still run as normal Windows Forms.
