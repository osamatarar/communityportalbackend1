using System;
using System.Collections.Generic;

namespace CommunityPortal.DBModels;

public partial class CmComment
{
    public long Id { get; set; }

    public long? EntityId { get; set; }

    public long? UserId { get; set; }

    public long? ParentId { get; set; }

    public string? Comment { get; set; }

    public bool? Active { get; set; }

    public DateTime? InsertDate { get; set; }

    public long? InsertByUserId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public long? UpdateByUserId { get; set; }
}
