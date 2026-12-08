using Domain.Amenities;

namespace Tests.Data.Amenities;

public static class AmenitiesTestData
{
    public static Amenity FirstTestAmenity() => Amenity.New(AmenityId.New(), "High-Speed Wi-Fi");

    public static Amenity SecondTestAmenity() => Amenity.New(AmenityId.New(), "Air Conditioning");

    public static Amenity ThirdTestAmenity() => Amenity.New(AmenityId.New(), "Mini Bar");
}