using System;
using System.Collections.Generic;

namespace CommunityPortal.DBModels;

public partial class CmVenue
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public string? Address { get; set; }

    public long? GuestCountId { get; set; }

    public long? AgeRangeId { get; set; }

    public string? Description { get; set; }

    public string? MultiMedia { get; set; }

    public string? MusicSystem { get; set; }

    public string? HiTea { get; set; }

    public string? Lunch { get; set; }

    public string? Dinner { get; set; }

    public string? Chairs { get; set; }

    public string? Sofa { get; set; }

    public string? Tables { get; set; }

    public bool? Active { get; set; }

    public DateTime? InsertDate { get; set; }

    public long? InsertByUserId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public long? UpdateByUserId { get; set; }
}
