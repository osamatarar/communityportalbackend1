using System;
using System.Collections.Generic;

namespace CommunityPortal.DBModels;

public partial class UmCardTransactionHistory
{
    public long Id { get; set; }

    public long? CardId { get; set; }

    public DateTime? TransactionDate { get; set; }

    public decimal? Amount { get; set; }

    public long? StatusId { get; set; }

    public string? SpendOn { get; set; }

    public bool? Active { get; set; }

    public DateTime? InsertDate { get; set; }

    public long? InsertByUserId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public long? UpdateByUserId { get; set; }
}
