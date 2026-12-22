namespace OverpassNet.Tags;

/// <summary>
/// Useful places and facilities. Common values of the <c>amenity</c> tag
/// </summary>
/// <remarks>For any other value, use <c>new Tag(Amenity.Key, "value")</c>. See https://wiki.openstreetmap.org/wiki/Key:amenity</remarks>
public static class Amenity
{
    /// <summary>
    /// <c>amenity</c>, to match any value
    /// </summary>
    public const string Key = "amenity";

    /// <summary>
    /// Car park. <c>amenity=parking</c>
    /// </summary>
    public static Tag Parking => new(Key, "parking");

    /// <summary>
    /// Single space in a car park. <c>amenity=parking_space</c>
    /// </summary>
    public static Tag ParkingSpace => new(Key, "parking_space");

    /// <summary>
    /// Way in to an underground or multi-storey car park. <c>amenity=parking_entrance</c>
    /// </summary>
    public static Tag ParkingEntrance => new(Key, "parking_entrance");

    /// <summary>
    /// <c>amenity=bicycle_parking</c>
    /// </summary>
    public static Tag BicycleParking => new(Key, "bicycle_parking");

    /// <summary>
    /// <c>amenity=bicycle_rental</c>
    /// </summary>
    public static Tag BicycleRental => new(Key, "bicycle_rental");

    /// <summary>
    /// <c>amenity=car_rental</c>
    /// </summary>
    public static Tag CarRental => new(Key, "car_rental");

    /// <summary>
    /// <c>amenity=car_wash</c>
    /// </summary>
    public static Tag CarWash => new(Key, "car_wash");

    /// <summary>
    /// For electric vehicles. <c>amenity=charging_station</c>
    /// </summary>
    public static Tag ChargingStation => new(Key, "charging_station");

    /// <summary>
    /// Petrol station. <c>amenity=fuel</c>
    /// </summary>
    public static Tag Fuel => new(Key, "fuel");

    /// <summary>
    /// Taxi rank. <c>amenity=taxi</c>
    /// </summary>
    public static Tag Taxi => new(Key, "taxi");

    /// <summary>
    /// <c>amenity=bus_station</c>
    /// </summary>
    public static Tag BusStation => new(Key, "bus_station");

    /// <summary>
    /// <c>amenity=ferry_terminal</c>
    /// </summary>
    public static Tag FerryTerminal => new(Key, "ferry_terminal");

    /// <summary>
    /// <c>amenity=restaurant</c>
    /// </summary>
    public static Tag Restaurant => new(Key, "restaurant");

    /// <summary>
    /// <c>amenity=cafe</c>
    /// </summary>
    public static Tag Cafe => new(Key, "cafe");

    /// <summary>
    /// <c>amenity=fast_food</c>
    /// </summary>
    public static Tag FastFood => new(Key, "fast_food");

    /// <summary>
    /// <c>amenity=pub</c>
    /// </summary>
    public static Tag Pub => new(Key, "pub");

    /// <summary>
    /// <c>amenity=bar</c>
    /// </summary>
    public static Tag Bar => new(Key, "bar");

    /// <summary>
    /// <c>amenity=ice_cream</c>
    /// </summary>
    public static Tag IceCream => new(Key, "ice_cream");

    /// <summary>
    /// <c>amenity=food_court</c>
    /// </summary>
    public static Tag FoodCourt => new(Key, "food_court");

    /// <summary>
    /// Outdoor area serving beer. <c>amenity=biergarten</c>
    /// </summary>
    public static Tag Biergarten => new(Key, "biergarten");

    /// <summary>
    /// <c>amenity=marketplace</c>
    /// </summary>
    public static Tag Marketplace => new(Key, "marketplace");

    /// <summary>
    /// <c>amenity=school</c>
    /// </summary>
    public static Tag School => new(Key, "school");

    /// <summary>
    /// Nursery or preschool. <c>amenity=kindergarten</c>
    /// </summary>
    public static Tag Kindergarten => new(Key, "kindergarten");

    /// <summary>
    /// <c>amenity=childcare</c>
    /// </summary>
    public static Tag Childcare => new(Key, "childcare");

    /// <summary>
    /// Further education. <c>amenity=college</c>
    /// </summary>
    public static Tag College => new(Key, "college");

    /// <summary>
    /// <c>amenity=university</c>
    /// </summary>
    public static Tag University => new(Key, "university");

    /// <summary>
    /// <c>amenity=library</c>
    /// </summary>
    public static Tag Library => new(Key, "library");

    /// <summary>
    /// <c>amenity=hospital</c>
    /// </summary>
    public static Tag Hospital => new(Key, "hospital");

    /// <summary>
    /// Medical centre, larger than a doctor's surgery. <c>amenity=clinic</c>
    /// </summary>
    public static Tag Clinic => new(Key, "clinic");

    /// <summary>
    /// Doctor's surgery. <c>amenity=doctors</c>
    /// </summary>
    public static Tag Doctors => new(Key, "doctors");

    /// <summary>
    /// <c>amenity=dentist</c>
    /// </summary>
    public static Tag Dentist => new(Key, "dentist");

    /// <summary>
    /// <c>amenity=pharmacy</c>
    /// </summary>
    public static Tag Pharmacy => new(Key, "pharmacy");

    /// <summary>
    /// <c>amenity=veterinary</c>
    /// </summary>
    public static Tag Veterinary => new(Key, "veterinary");

    /// <summary>
    /// Such as a care home or homeless shelter. <c>amenity=social_facility</c>
    /// </summary>
    public static Tag SocialFacility => new(Key, "social_facility");

    /// <summary>
    /// Older tag, now usually a social facility. <c>amenity=nursing_home</c>
    /// </summary>
    public static Tag NursingHome => new(Key, "nursing_home");

    /// <summary>
    /// <c>amenity=bank</c>
    /// </summary>
    public static Tag Bank => new(Key, "bank");

    /// <summary>
    /// Cash machine. <c>amenity=atm</c>
    /// </summary>
    public static Tag Atm => new(Key, "atm");

    /// <summary>
    /// <c>amenity=bureau_de_change</c>
    /// </summary>
    public static Tag BureauDeChange => new(Key, "bureau_de_change");

    /// <summary>
    /// <c>amenity=post_office</c>
    /// </summary>
    public static Tag PostOffice => new(Key, "post_office");

    /// <summary>
    /// <c>amenity=post_box</c>
    /// </summary>
    public static Tag PostBox => new(Key, "post_box");

    /// <summary>
    /// <c>amenity=parcel_locker</c>
    /// </summary>
    public static Tag ParcelLocker => new(Key, "parcel_locker");

    /// <summary>
    /// <c>amenity=police</c>
    /// </summary>
    public static Tag Police => new(Key, "police");

    /// <summary>
    /// <c>amenity=fire_station</c>
    /// </summary>
    public static Tag FireStation => new(Key, "fire_station");

    /// <summary>
    /// <c>amenity=townhall</c>
    /// </summary>
    public static Tag Townhall => new(Key, "townhall");

    /// <summary>
    /// <c>amenity=courthouse</c>
    /// </summary>
    public static Tag Courthouse => new(Key, "courthouse");

    /// <summary>
    /// <c>amenity=prison</c>
    /// </summary>
    public static Tag Prison => new(Key, "prison");

    /// <summary>
    /// <c>amenity=community_centre</c>
    /// </summary>
    public static Tag CommunityCentre => new(Key, "community_centre");

    /// <summary>
    /// Any religion, which is in the religion tag. <c>amenity=place_of_worship</c>
    /// </summary>
    public static Tag PlaceOfWorship => new(Key, "place_of_worship");

    /// <summary>
    /// Beside a place of worship. Others are cemeteries, in Landuse. <c>amenity=grave_yard</c>
    /// </summary>
    public static Tag GraveYard => new(Key, "grave_yard");

    /// <summary>
    /// <c>amenity=cinema</c>
    /// </summary>
    public static Tag Cinema => new(Key, "cinema");

    /// <summary>
    /// <c>amenity=theatre</c>
    /// </summary>
    public static Tag Theatre => new(Key, "theatre");

    /// <summary>
    /// <c>amenity=arts_centre</c>
    /// </summary>
    public static Tag ArtsCentre => new(Key, "arts_centre");

    /// <summary>
    /// <c>amenity=nightclub</c>
    /// </summary>
    public static Tag Nightclub => new(Key, "nightclub");

    /// <summary>
    /// <c>amenity=toilets</c>
    /// </summary>
    public static Tag Toilets => new(Key, "toilets");

    /// <summary>
    /// <c>amenity=drinking_water</c>
    /// </summary>
    public static Tag DrinkingWater => new(Key, "drinking_water");

    /// <summary>
    /// <c>amenity=fountain</c>
    /// </summary>
    public static Tag Fountain => new(Key, "fountain");

    /// <summary>
    /// <c>amenity=shower</c>
    /// </summary>
    public static Tag Shower => new(Key, "shower");

    /// <summary>
    /// <c>amenity=bench</c>
    /// </summary>
    public static Tag Bench => new(Key, "bench");

    /// <summary>
    /// <c>amenity=shelter</c>
    /// </summary>
    public static Tag Shelter => new(Key, "shelter");

    /// <summary>
    /// <c>amenity=telephone</c>
    /// </summary>
    public static Tag Telephone => new(Key, "telephone");

    /// <summary>
    /// <c>amenity=vending_machine</c>
    /// </summary>
    public static Tag VendingMachine => new(Key, "vending_machine");

    /// <summary>
    /// Small bin. <c>amenity=waste_basket</c>
    /// </summary>
    public static Tag WasteBasket => new(Key, "waste_basket");

    /// <summary>
    /// Large bin. <c>amenity=waste_disposal</c>
    /// </summary>
    public static Tag WasteDisposal => new(Key, "waste_disposal");

    /// <summary>
    /// <c>amenity=recycling</c>
    /// </summary>
    public static Tag Recycling => new(Key, "recycling");
}
