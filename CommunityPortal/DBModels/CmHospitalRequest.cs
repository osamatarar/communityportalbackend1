using System;
using System.Collections.Generic;

namespace CommunityPortal.DBModels;

public partial class CmHospitalRequest
{
    public long Id { get; set; }

    public long? HospitalId { get; set; }

    public long? RequestTypeId { get; set; }

    public string? FullName { get; set; }

    public string? Email { get; set; }

    public string? IdNumber { get; set; }

    public long? CountryId { get; set; }

    public long? CityId { get; set; }

    public string? FullAddress { get; set; }

    public string? ContactNumber { get; set; }

    public decimal? EstimatedAmountRequired { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? ExpectedEndDate { get; set; }

    public DateTime? PaymentReqiredByDate { get; set; }

    public string? Description { get; set; }

    public bool? Active { get; set; }

    public DateTime? InsertDate { get; set; }

    public long? InsertByUserId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public long? UpdateByUserId { get; set; }

    public int? StatusId { get; set; }
}
