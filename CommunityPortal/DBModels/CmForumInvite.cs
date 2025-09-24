using System;
using System.Collections.Generic;

namespace CommunityPortal.DBModels;

public partial class CmForumInvite
{
    public long Id { get; set; }

    public long? ForumId { get; set; }

    public long? UserId { get; set; }

    public long? StatusId { get; set; }

    public bool? Active { get; set; }

    public DateTime? InsertDate { get; set; }

    public long? InsertByUserId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public long? UpdateByUserId { get; set; }
}
