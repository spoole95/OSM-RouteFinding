namespace OverpassNet.Tags;

/// <summary>
/// Places that sell goods or services. Common values of the <c>shop</c> tag
/// </summary>
/// <remarks>For any other value, use <c>new Tag(Shop.Key, "value")</c>. See https://wiki.openstreetmap.org/wiki/Key:shop</remarks>
public static class Shop
{
    /// <summary>
    /// <c>shop</c>, to match any value
    /// </summary>
    public const string Key = "shop";

    /// <summary>
    /// Small local shop. <c>shop=convenience</c>
    /// </summary>
    public static Tag Convenience => new(Key, "convenience");

    /// <summary>
    /// <c>shop=supermarket</c>
    /// </summary>
    public static Tag Supermarket => new(Key, "supermarket");

    /// <summary>
    /// <c>shop=department_store</c>
    /// </summary>
    public static Tag DepartmentStore => new(Key, "department_store");

    /// <summary>
    /// Shopping centre. <c>shop=mall</c>
    /// </summary>
    public static Tag Mall => new(Key, "mall");

    /// <summary>
    /// Older or rural shop selling many things. <c>shop=general</c>
    /// </summary>
    public static Tag General => new(Key, "general");

    /// <summary>
    /// Low cost shop selling many things. <c>shop=variety_store</c>
    /// </summary>
    public static Tag VarietyStore => new(Key, "variety_store");

    /// <summary>
    /// <c>shop=kiosk</c>
    /// </summary>
    public static Tag Kiosk => new(Key, "kiosk");

    /// <summary>
    /// <c>shop=bakery</c>
    /// </summary>
    public static Tag Bakery => new(Key, "bakery");

    /// <summary>
    /// <c>shop=butcher</c>
    /// </summary>
    public static Tag Butcher => new(Key, "butcher");

    /// <summary>
    /// Fruit and vegetables. <c>shop=greengrocer</c>
    /// </summary>
    public static Tag Greengrocer => new(Key, "greengrocer");

    /// <summary>
    /// <c>shop=seafood</c>
    /// </summary>
    public static Tag Seafood => new(Key, "seafood");

    /// <summary>
    /// <c>shop=deli</c>
    /// </summary>
    public static Tag Deli => new(Key, "deli");

    /// <summary>
    /// <c>shop=cheese</c>
    /// </summary>
    public static Tag Cheese => new(Key, "cheese");

    /// <summary>
    /// Sweets. <c>shop=confectionery</c>
    /// </summary>
    public static Tag Confectionery => new(Key, "confectionery");

    /// <summary>
    /// <c>shop=chocolate</c>
    /// </summary>
    public static Tag Chocolate => new(Key, "chocolate");

    /// <summary>
    /// <c>shop=pastry</c>
    /// </summary>
    public static Tag Pastry => new(Key, "pastry");

    /// <summary>
    /// Sells produce from a farm. <c>shop=farm</c>
    /// </summary>
    public static Tag Farm => new(Key, "farm");

    /// <summary>
    /// Off licence. <c>shop=alcohol</c>
    /// </summary>
    public static Tag Alcohol => new(Key, "alcohol");

    /// <summary>
    /// <c>shop=wine</c>
    /// </summary>
    public static Tag Wine => new(Key, "wine");

    /// <summary>
    /// <c>shop=beverages</c>
    /// </summary>
    public static Tag Beverages => new(Key, "beverages");

    /// <summary>
    /// <c>shop=coffee</c>
    /// </summary>
    public static Tag Coffee => new(Key, "coffee");

    /// <summary>
    /// <c>shop=tea</c>
    /// </summary>
    public static Tag Tea => new(Key, "tea");

    /// <summary>
    /// <c>shop=clothes</c>
    /// </summary>
    public static Tag Clothes => new(Key, "clothes");

    /// <summary>
    /// <c>shop=shoes</c>
    /// </summary>
    public static Tag Shoes => new(Key, "shoes");

    /// <summary>
    /// <c>shop=jewelry</c>
    /// </summary>
    public static Tag Jewelry => new(Key, "jewelry");

    /// <summary>
    /// <c>shop=fashion_accessories</c>
    /// </summary>
    public static Tag FashionAccessories => new(Key, "fashion_accessories");

    /// <summary>
    /// <c>shop=boutique</c>
    /// </summary>
    public static Tag Boutique => new(Key, "boutique");

    /// <summary>
    /// <c>shop=tailor</c>
    /// </summary>
    public static Tag Tailor => new(Key, "tailor");

    /// <summary>
    /// <c>shop=charity</c>
    /// </summary>
    public static Tag Charity => new(Key, "charity");

    /// <summary>
    /// <c>shop=second_hand</c>
    /// </summary>
    public static Tag SecondHand => new(Key, "second_hand");

    /// <summary>
    /// <c>shop=hairdresser</c>
    /// </summary>
    public static Tag Hairdresser => new(Key, "hairdresser");

    /// <summary>
    /// <c>shop=beauty</c>
    /// </summary>
    public static Tag Beauty => new(Key, "beauty");

    /// <summary>
    /// <c>shop=cosmetics</c>
    /// </summary>
    public static Tag Cosmetics => new(Key, "cosmetics");

    /// <summary>
    /// Toiletries and cleaning. For medicine, use Amenity.Pharmacy. <c>shop=chemist</c>
    /// </summary>
    public static Tag Chemist => new(Key, "chemist");

    /// <summary>
    /// <c>shop=optician</c>
    /// </summary>
    public static Tag Optician => new(Key, "optician");

    /// <summary>
    /// <c>shop=massage</c>
    /// </summary>
    public static Tag Massage => new(Key, "massage");

    /// <summary>
    /// <c>shop=tattoo</c>
    /// </summary>
    public static Tag Tattoo => new(Key, "tattoo");

    /// <summary>
    /// <c>shop=laundry</c>
    /// </summary>
    public static Tag Laundry => new(Key, "laundry");

    /// <summary>
    /// <c>shop=dry_cleaning</c>
    /// </summary>
    public static Tag DryCleaning => new(Key, "dry_cleaning");

    /// <summary>
    /// <c>shop=hardware</c>
    /// </summary>
    public static Tag Hardware => new(Key, "hardware");

    /// <summary>
    /// Large DIY shop. <c>shop=doityourself</c>
    /// </summary>
    public static Tag DoItYourself => new(Key, "doityourself");

    /// <summary>
    /// <c>shop=furniture</c>
    /// </summary>
    public static Tag Furniture => new(Key, "furniture");

    /// <summary>
    /// <c>shop=garden_centre</c>
    /// </summary>
    public static Tag GardenCentre => new(Key, "garden_centre");

    /// <summary>
    /// <c>shop=florist</c>
    /// </summary>
    public static Tag Florist => new(Key, "florist");

    /// <summary>
    /// <c>shop=electronics</c>
    /// </summary>
    public static Tag Electronics => new(Key, "electronics");

    /// <summary>
    /// <c>shop=computer</c>
    /// </summary>
    public static Tag Computer => new(Key, "computer");

    /// <summary>
    /// <c>shop=mobile_phone</c>
    /// </summary>
    public static Tag MobilePhone => new(Key, "mobile_phone");

    /// <summary>
    /// <c>shop=houseware</c>
    /// </summary>
    public static Tag Houseware => new(Key, "houseware");

    /// <summary>
    /// <c>shop=interior_decoration</c>
    /// </summary>
    public static Tag InteriorDecoration => new(Key, "interior_decoration");

    /// <summary>
    /// <c>shop=books</c>
    /// </summary>
    public static Tag Books => new(Key, "books");

    /// <summary>
    /// <c>shop=newsagent</c>
    /// </summary>
    public static Tag Newsagent => new(Key, "newsagent");

    /// <summary>
    /// <c>shop=stationery</c>
    /// </summary>
    public static Tag Stationery => new(Key, "stationery");

    /// <summary>
    /// <c>shop=gift</c>
    /// </summary>
    public static Tag Gift => new(Key, "gift");

    /// <summary>
    /// <c>shop=toys</c>
    /// </summary>
    public static Tag Toys => new(Key, "toys");

    /// <summary>
    /// <c>shop=art</c>
    /// </summary>
    public static Tag Art => new(Key, "art");

    /// <summary>
    /// <c>shop=antiques</c>
    /// </summary>
    public static Tag Antiques => new(Key, "antiques");

    /// <summary>
    /// <c>shop=music</c>
    /// </summary>
    public static Tag Music => new(Key, "music");

    /// <summary>
    /// <c>shop=musical_instrument</c>
    /// </summary>
    public static Tag MusicalInstrument => new(Key, "musical_instrument");

    /// <summary>
    /// <c>shop=photo</c>
    /// </summary>
    public static Tag Photo => new(Key, "photo");

    /// <summary>
    /// <c>shop=sports</c>
    /// </summary>
    public static Tag Sports => new(Key, "sports");

    /// <summary>
    /// Camping and walking equipment. <c>shop=outdoor</c>
    /// </summary>
    public static Tag Outdoor => new(Key, "outdoor");

    /// <summary>
    /// <c>shop=bicycle</c>
    /// </summary>
    public static Tag Bicycle => new(Key, "bicycle");

    /// <summary>
    /// <c>shop=car</c>
    /// </summary>
    public static Tag Car => new(Key, "car");

    /// <summary>
    /// <c>shop=car_repair</c>
    /// </summary>
    public static Tag CarRepair => new(Key, "car_repair");

    /// <summary>
    /// <c>shop=car_parts</c>
    /// </summary>
    public static Tag CarParts => new(Key, "car_parts");

    /// <summary>
    /// <c>shop=tyres</c>
    /// </summary>
    public static Tag Tyres => new(Key, "tyres");

    /// <summary>
    /// <c>shop=motorcycle</c>
    /// </summary>
    public static Tag Motorcycle => new(Key, "motorcycle");

    /// <summary>
    /// <c>shop=pet</c>
    /// </summary>
    public static Tag Pet => new(Key, "pet");

    /// <summary>
    /// <c>shop=travel_agency</c>
    /// </summary>
    public static Tag TravelAgency => new(Key, "travel_agency");

    /// <summary>
    /// <c>shop=funeral_directors</c>
    /// </summary>
    public static Tag FuneralDirectors => new(Key, "funeral_directors");

    /// <summary>
    /// <c>shop=copyshop</c>
    /// </summary>
    public static Tag Copyshop => new(Key, "copyshop");

    /// <summary>
    /// <c>shop=tobacco</c>
    /// </summary>
    public static Tag Tobacco => new(Key, "tobacco");

    /// <summary>
    /// <c>shop=e-cigarette</c>
    /// </summary>
    public static Tag ECigarette => new(Key, "e-cigarette");

    /// <summary>
    /// Empty shop. <c>shop=vacant</c>
    /// </summary>
    public static Tag Vacant => new(Key, "vacant");
}
