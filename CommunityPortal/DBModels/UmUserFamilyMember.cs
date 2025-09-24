using System;
using System.Collections.Generic;

namespace CommunityPortal.DBModels;

public partial class UmUserFamilyMember
{
    public long Id { get; set; }

    public string? FullName { get; set; }

    public string? Email { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string? IdentityNumber { get; set; }

    public long? RelationId { get; set; }

    public long? BloodTypeId { get; set; }

    public long? MaritalStatusId { get; set; }

    public string? ProfilePicUrl { get; set; }

    public long? UserId { get; set; }

    public long? StatusId { get; set; }

    public bool? Active { get; set; }

    public DateTime? InsertDate { get; set; }

    public long? InsertByUserId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public long? UpdateByUserId { get; set; }
}
