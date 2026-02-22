using Google.Apis.PeopleService.v1.Data;
using Microsoft.VisualBasic;

namespace DonutSystemsApi_test.Models
{
    public class CollectionCreate
    {

        public string OwnerUserGuid { get; set; } = null!;
        public string? collectionPublicID { get; set; } = null!;
        public string collectionName { get; set; } = null!;
        public int collectionAmount { get; set; }
        public int currentAccumulated { get; set; } = 0;
        public string collectionDescription { get; set; } = null!;
        public DateTime collectionDate { get; set; } = DateTime.UtcNow;

    }
}