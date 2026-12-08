using Domain.Guests;

namespace Tests.Data.Guests;

public static class GuestsTestData
{
    public static Guest FirstTestGuest() => Guest.New(
        GuestId.New(),
        "Olena Kovalenko",
        "olena.kovalenko@example.com",
        "+380671234567");

    public static Guest SecondTestGuest() => Guest.New(
        GuestId.New(),
        "Taras Shevchenko",
        "taras.shevchenko@example.com",
        "+380509876543");
}