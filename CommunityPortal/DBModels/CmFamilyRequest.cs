using System;
using System.Collections.Generic;

namespace CommunityPortal.DBModels;

public partial class CmFamilyRequest
{
    public long Id { get; set; }

    public long? RequesterUserId { get; set; }

    public string? Title { get; set; }

    public long? NatureOfAssistanceNeededId { get; set; }

    public long? LeveOfUregencyId { get; set; }

    public string? DetailDescriptionOfNeed { get; set; }

    public long? BeneficiaryFamilyId { get; set; }

    public int? NumberOfFamilyMemebers { get; set; }

    public string? CurrentAddress { get; set; }

    public string? CurrentSituations { get; set; }

    public decimal? CurrentHouseHoldIncome { get; set; }

    public long? EmploymentStatus { get; set; }

    public bool? ReceivingAssistance { get; set; }

    public string? Timeline { get; set; }

    public bool? OtherSource { get; set; }

    public string? Guidance { get; set; }

    public bool? Constent1 { get; set; }

    public bool? Constent2 { get; set; }

    public string? ElectronicSignature { get; set; }

    public bool? Active { get; set; }

    public DateTime? InsertDate { get; set; }

    public long? InsertByUserId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public long? UpdateByUserId { get; set; }
}
