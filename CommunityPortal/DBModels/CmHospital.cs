using System;
using System.Collections.Generic;

namespace CommunityPortal.DBModels;

public partial class CmHospital
{
    public long Id { get; set; }

    public string? Pocname { get; set; }

    public string? Pocnumber { get; set; }

    public string? Pocemail { get; set; }

    public string? FullAddress { get; set; }

    public long? CountryId { get; set; }

    public long? CityId { get; set; }

    public DateTime? AppliedDate { get; set; }

    public string? Introduction { get; set; }

    public bool? Active { get; set; }

    public DateTime? InsertDate { get; set; }

    public long? InsertByUserId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public long? UpdateByUserId { get; set; }

    public int? StatusId { get; set; }
}
