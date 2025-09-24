using System;
using System.Collections.Generic;

namespace CommunityPortal.DBModels;

public partial class CmHospitalServicesMapping
{
    public long Id { get; set; }

    public long? HospitalId { get; set; }

    public long? ServiceId { get; set; }

    public bool? Active { get; set; }

    public DateTime? InsertDate { get; set; }

    public long? InsertByUserId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public long? UpdateByUserId { get; set; }
}
