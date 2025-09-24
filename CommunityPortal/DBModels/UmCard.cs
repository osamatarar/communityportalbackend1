using System;
using System.Collections.Generic;

namespace CommunityPortal.DBModels;

public partial class UmCard
{
    public long Id { get; set; }

    public string? CardHolderName { get; set; }

    public string? CardNumber { get; set; }

    public DateTime? DateOfExpiry { get; set; }

    public string? Cvc { get; set; }

    public long? UserId { get; set; }

    public bool? Active { get; set; }

    public DateTime? InsertDate { get; set; }

    public long? InsertByUserId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public long? UpdateByUserId { get; set; }
}
