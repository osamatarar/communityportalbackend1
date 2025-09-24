using System;
using System.Collections.Generic;

namespace CommunityPortal.DBModels;

public partial class CmCampaign
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public decimal? TotalCost { get; set; }

    public long? DonationTypeId { get; set; }

    public string? Description { get; set; }

    public long? ProjectId { get; set; }

    public bool? Active { get; set; }

    public DateTime? InsertDate { get; set; }

    public long? InsertByUserId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public long? UpdateByUserId { get; set; }
}
