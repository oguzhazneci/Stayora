using System.Globalization;
using Stayora.Dtos.SiteDtos;

namespace Stayora.Tests;

public class StayListQueryTests
{
    [Fact]
    public void Default_query_has_no_query_string()
    {
        Assert.False(new StayListQuery().ToQueryString().HasValue);
    }

    [Fact]
    public void ToQueryString_writes_invariant_values_and_skips_defaults()
    {
        var previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
        try
        {
            var query = new StayListQuery { DistrictId = "d1", CheckIn = new DateOnly(2027, 3, 15), CheckOut = new DateOnly(2027, 3, 18), AmenityIds = ["a", "b"], MinRating = 4.5, Sort = StaySort.PriceLow, Page = 2, Map = true };

            Assert.Equal("?DistrictId=d1&CheckIn=2027-03-15&CheckOut=2027-03-18&AmenityIds=a&AmenityIds=b&MinRating=4.5&Sort=PriceLow&Page=2&Map=true", query.ToQueryString().Value);
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public void ToQueryString_leaves_out_the_first_page_and_recommended_sort()
    {
        var query = new StayListQuery { Guests = 2, Page = 1, Sort = StaySort.Recommended };

        Assert.Equal("?Guests=2", query.ToQueryString().Value);
    }
}
