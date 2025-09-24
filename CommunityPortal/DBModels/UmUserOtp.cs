using System;
using System.Collections.Generic;

namespace CommunityPortal.DBModels;

public partial class UmUserOtp
{
    public long Id { get; set; }

    public long? UserId { get; set; }

    public string? Code { get; set; }

    public string? Purpose { get; set; }

    public bool? IsUsed { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public bool? Active { get; set; }

    public DateTime? InsertDate { get; set; }

    public long? InsertByUserId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public long? UpdateByUserId { get; set; }
}
