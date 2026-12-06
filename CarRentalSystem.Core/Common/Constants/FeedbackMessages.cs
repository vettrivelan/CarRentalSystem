namespace CarRentalSystem.Core.Constants;

public static class FeedbackMessages
{
    public const string InvalidRating =
        "Rating must be between 1 and 5";

    public const string BookingNotFound =
        "Booking not found";

    public const string FeedbackNotFound =
        "Feedback not found";

    public const string FeedbackDeletedSuccessfully =
        "Feedback deleted successfully.";

    public const string FeedbackAllowedOnlyAfterCompletion =
    "Feedback can only be submitted after the booking is completed.";

    public const string FeedbackAlreadySubmitted =
    "Feedback has already been submitted for this booking.";
}