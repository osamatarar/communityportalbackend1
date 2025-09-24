using System;
using System.Collections.Generic;

namespace CommunityPortal.DBModels;

public partial class CommonDocument
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public long? EntityId { get; set; }

    public string? DocumentType { get; set; }

    public string? Extension { get; set; }

    public string? FullPath { get; set; }

    public bool? Active { get; set; }

    public DateTime? InsertDate { get; set; }

    public long? InsertByUserId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public long? UpdateByUserId { get; set; }

    public int? StatusId { get; set; }
}
