using System;
using System.Collections.Generic;

namespace CommunityPortal.DBModels;

public partial class CmEvent
{
    public long Id { get; set; }

    public string? Code { get; set; }

    public string? Name { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string? Location { get; set; }

    public string? LogoUrl { get; set; }

    public int? MinParticipantsRequired { get; set; }

    public int? MaxParticipants { get; set; }

    public int? MinAgeLimit { get; set; }

    public int? MaxAgeLimit { get; set; }

    public string? DraftEmail { get; set; }

    public string? DraftSms { get; set; }

    public string? SpecialInstructions { get; set; }

    public bool? Active { get; set; }

    public DateTime? InsertDate { get; set; }

    public long? InsertByUserId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public long? UpdateByUserId { get; set; }
}
