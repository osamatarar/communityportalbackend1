using System;
using System.Collections.Generic;

namespace CommunityPortal.DBModels;

public partial class CmForum
{
    public long Id { get; set; }

    public string? Title { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public int? StartAge { get; set; }

    public int? EndAge { get; set; }

    public int? CountryId { get; set; }

    public int? CityId { get; set; }

    public int? GenderId { get; set; }

    public string? Description { get; set; }

    public bool? Active { get; set; }

    public DateTime? InsertDate { get; set; }

    public long? InsertByUserId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public long? UpdateByUserId { get; set; }
}
