using System;
using System.Collections.Generic;

namespace CommunityPortal.DBModels;

public partial class UmMenusBackup20250918
{
    public long Id { get; set; }

    public string? Code { get; set; }

    public string? Name { get; set; }

    public string? Path { get; set; }

    public string? Icon { get; set; }

    public long? ParentId { get; set; }

    public string? Description { get; set; }

    public bool? Active { get; set; }

    public DateTime? InsertDate { get; set; }

    public long? InsertByUserId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public long? UpdateByUserId { get; set; }
}
