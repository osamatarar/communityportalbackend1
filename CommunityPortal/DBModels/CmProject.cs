using System;
using System.Collections.Generic;

namespace CommunityPortal.DBModels;

public partial class CmProject
{
    public long Id { get; set; }

    public string? Code { get; set; }

    public string? Title { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string? Location { get; set; }

    public long? CommunityId { get; set; }

    public string? Description { get; set; }

    public bool? Active { get; set; }

    public DateTime? InsertDate { get; set; }

    public long? InsertByUserId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public long? UpdateByUserId { get; set; }

    public int? StatusId { get; set; }
}
