using System;
using System.Collections.Generic;

namespace CommunityPortal.DBModels;

public partial class UmUser
{
    public long Id { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? FullName { get; set; }

    public string? Email { get; set; }

    public string? Mobile { get; set; }

    public long? DepartmentId { get; set; }

    public string? Password { get; set; }

    public long? AccountType { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public int? Age { get; set; }

    public long? Gender { get; set; }

    public long? Nationality { get; set; }

    public long? Profession { get; set; }

    public string? ProfileImageUrl { get; set; }

    public bool? Active { get; set; }

    public DateTime? InsertDate { get; set; }

    public long? InsertByUserId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public long? UpdateByUserId { get; set; }

    public long? MaritalTypeId { get; set; }

    public long? BloodTypeId { get; set; }
}
