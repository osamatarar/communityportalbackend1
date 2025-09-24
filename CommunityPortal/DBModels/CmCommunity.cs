using System;
using System.Collections.Generic;

namespace CommunityPortal.DBModels;

public partial class CmCommunity
{
    public long Id { get; set; }

    public string? Code { get; set; }

    public string? Description { get; set; }

    public long? CountryId { get; set; }

    public long? CityId { get; set; }

    public long? Pocid { get; set; }

    public bool? Active { get; set; }

    public DateTime? InsertDate { get; set; }

    public long? InsertByUserId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public long? UpdateByUserId { get; set; }
}
