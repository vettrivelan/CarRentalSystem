namespace CarRentalSystem.Core.Constants;

/// <summary>
/// Contains booking related application messages.
/// </summary>
public static class BookingMessages
{
    public const string BookingNotFound =
        "Booking not found";

    public const string CarNotFound =
        "Car not found";

    public const string InvalidBookingDates =
        "Invalid booking dates";

    public const string CarAlreadyBooked =
        "Car is already booked for selected dates";

    public const string OnlyPendingCanBeUpdated =
        "Only pending bookings can be updated";

    public const string OnlyPendingCanBeDeleted =
        "Only pending bookings can be deleted";

    public const string OnlyPendingCanBeApproved =
        "Only pending bookings can be approved";

    public const string OnlyPendingCanBeRejected =
        "Only pending bookings can be rejected";

    public const string OnlyApprovedCanStartRental =
        "Only approved bookings can start rental";

    public const string OnlyActiveCanBeReturned =
        "Only active rentals can be returned";

    public const string BookingUpdatedSuccessfully =
        "Booking updated successfully";

    public const string BookingApprovedSuccessfully =
        "Booking approved successfully";

    public const string BookingRejectedSuccessfully =
        "Booking rejected successfully";

    public const string RentalStartedSuccessfully =
        "Rental started successfully";

    public const string CarReturnedSuccessfully =
        "Car returned successfully";

    public const string UserNotAuthenticated =
    "User not authenticated";

    public const string BookingDeletedSuccessfully =
    "Booking deleted successfully";
}