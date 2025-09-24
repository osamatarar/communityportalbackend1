using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CommunityPortal.DBModels;

public partial class CommunityPortalContext : DbContext
{
    public CommunityPortalContext()
    {
    }

    public CommunityPortalContext(DbContextOptions<CommunityPortalContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CmCampaign> CmCampaigns { get; set; }

    public virtual DbSet<CmComment> CmComments { get; set; }

    public virtual DbSet<CmCommunity> CmCommunities { get; set; }

    public virtual DbSet<CmEvent> CmEvents { get; set; }

    public virtual DbSet<CmEventGenderMapping> CmEventGenderMappings { get; set; }

    public virtual DbSet<CmFamilyRequest> CmFamilyRequests { get; set; }

    public virtual DbSet<CmForum> CmForums { get; set; }

    public virtual DbSet<CmForumInvite> CmForumInvites { get; set; }

    public virtual DbSet<CmForumPostSeen> CmForumPostSeens { get; set; }

    public virtual DbSet<CmHospital> CmHospitals { get; set; }

    public virtual DbSet<CmHospitalRequest> CmHospitalRequests { get; set; }

    public virtual DbSet<CmHospitalServicesMapping> CmHospitalServicesMappings { get; set; }

    public virtual DbSet<CmPostLike> CmPostLikes { get; set; }

    public virtual DbSet<CmProject> CmProjects { get; set; }

    public virtual DbSet<CmVenue> CmVenues { get; set; }

    public virtual DbSet<CommonDocument> CommonDocuments { get; set; }

    public virtual DbSet<CommonReference> CommonReferences { get; set; }

    public virtual DbSet<CommonReferenceType> CommonReferenceTypes { get; set; }

    public virtual DbSet<UmAccountType> UmAccountTypes { get; set; }

    public virtual DbSet<UmCard> UmCards { get; set; }

    public virtual DbSet<UmCardTransactionHistory> UmCardTransactionHistories { get; set; }

    public virtual DbSet<UmMenu> UmMenus { get; set; }

    public virtual DbSet<UmMenusBackup20250918> UmMenusBackup20250918s { get; set; }

    public virtual DbSet<UmPermission> UmPermissions { get; set; }

    public virtual DbSet<UmRole> UmRoles { get; set; }

    public virtual DbSet<UmRoleMenusMapping> UmRoleMenusMappings { get; set; }

    public virtual DbSet<UmRolePermissionsMapping> UmRolePermissionsMappings { get; set; }

    public virtual DbSet<UmUser> UmUsers { get; set; }

    public virtual DbSet<UmUserFamilyMember> UmUserFamilyMembers { get; set; }

    public virtual DbSet<UmUserOtp> UmUserOtps { get; set; }

    public virtual DbSet<UmUserRolesMapping> UmUserRolesMappings { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=188.245.47.154;Database=CommunityPortal;User Id=sa;Password=Abcd@1234;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CmCampaign>(entity =>
        {
            entity.ToTable("CM.Campaign");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(500);
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.TotalCost).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CmComment>(entity =>
        {
            entity.ToTable("CM.Comments");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CmCommunity>(entity =>
        {
            entity.ToTable("CM.Community");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(1500);
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.Pocid).HasColumnName("POCId");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CmEvent>(entity =>
        {
            entity.ToTable("CM.Event");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.DraftSms).HasColumnName("DraftSMS");
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.Location).HasMaxLength(500);
            entity.Property(e => e.LogoUrl).HasMaxLength(500);
            entity.Property(e => e.Name).HasMaxLength(500);
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CmEventGenderMapping>(entity =>
        {
            entity.ToTable("CM.EventGenderMapping");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CmFamilyRequest>(entity =>
        {
            entity.ToTable("CM.FamilyRequest");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CurrentAddress).HasMaxLength(500);
            entity.Property(e => e.CurrentHouseHoldIncome).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ElectronicSignature).HasMaxLength(500);
            entity.Property(e => e.Guidance).HasMaxLength(500);
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.Timeline).HasMaxLength(500);
            entity.Property(e => e.Title).HasMaxLength(500);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CmForum>(entity =>
        {
            entity.ToTable("CM.Forum");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(500);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CmForumInvite>(entity =>
        {
            entity.ToTable("CM.ForumInvites");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CmForumPostSeen>(entity =>
        {
            entity.ToTable("CM.ForumPostSeen");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CmHospital>(entity =>
        {
            entity.ToTable("CM.Hospital");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AppliedDate).HasColumnType("datetime");
            entity.Property(e => e.FullAddress).HasMaxLength(3000);
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.Pocemail)
                .HasMaxLength(500)
                .HasColumnName("POCEmail");
            entity.Property(e => e.Pocname)
                .HasMaxLength(500)
                .HasColumnName("POCName");
            entity.Property(e => e.Pocnumber)
                .HasMaxLength(500)
                .HasColumnName("POCNumber");
            entity.Property(e => e.StatusId).HasColumnName("StatusID");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CmHospitalRequest>(entity =>
        {
            entity.ToTable("CM.HospitalRequests");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ContactNumber).HasMaxLength(500);
            entity.Property(e => e.Email).HasMaxLength(500);
            entity.Property(e => e.EstimatedAmountRequired).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ExpectedEndDate).HasColumnType("datetime");
            entity.Property(e => e.FullAddress).HasMaxLength(4000);
            entity.Property(e => e.FullName).HasMaxLength(500);
            entity.Property(e => e.IdNumber).HasMaxLength(500);
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.PaymentReqiredByDate).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.StatusId).HasColumnName("StatusID");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CmHospitalServicesMapping>(entity =>
        {
            entity.ToTable("CM.HospitalServicesMapping");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CmPostLike>(entity =>
        {
            entity.ToTable("CM.PostLike");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CmProject>(entity =>
        {
            entity.ToTable("CM.Project");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.Location).HasMaxLength(500);
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.StatusId).HasColumnName("StatusID");
            entity.Property(e => e.Title).HasMaxLength(500);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CmVenue>(entity =>
        {
            entity.ToTable("CM.Venue");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Address).HasMaxLength(3000);
            entity.Property(e => e.Chairs).HasMaxLength(50);
            entity.Property(e => e.Dinner).HasMaxLength(50);
            entity.Property(e => e.HiTea).HasMaxLength(50);
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.Lunch).HasMaxLength(50);
            entity.Property(e => e.MultiMedia).HasMaxLength(50);
            entity.Property(e => e.MusicSystem).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(500);
            entity.Property(e => e.Sofa).HasMaxLength(50);
            entity.Property(e => e.Tables).HasMaxLength(50);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CommonDocument>(entity =>
        {
            entity.ToTable("Common.Documents");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.DocumentType).HasMaxLength(500);
            entity.Property(e => e.Extension).HasMaxLength(50);
            entity.Property(e => e.FullPath).HasMaxLength(500);
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(500);
            entity.Property(e => e.StatusId).HasColumnName("StatusID");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CommonReference>(entity =>
        {
            entity.ToTable("Common.Reference");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(500);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CommonReferenceType>(entity =>
        {
            entity.ToTable("Common.ReferenceType");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(500);
            entity.Property(e => e.ReferenceId).HasColumnName("ReferenceID");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UmAccountType>(entity =>
        {
            entity.ToTable("UM.AccountType");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(500);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UmCard>(entity =>
        {
            entity.ToTable("UM.Card");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CardHolderName).HasMaxLength(500);
            entity.Property(e => e.CardNumber).HasMaxLength(50);
            entity.Property(e => e.Cvc)
                .HasMaxLength(50)
                .HasColumnName("CVC");
            entity.Property(e => e.DateOfExpiry).HasColumnType("datetime");
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UmCardTransactionHistory>(entity =>
        {
            entity.ToTable("UM.CardTransactionHistory");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.SpendOn).HasMaxLength(500);
            entity.Property(e => e.TransactionDate).HasColumnType("datetime");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UmMenu>(entity =>
        {
            entity.ToTable("UM.Menus");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Icon).HasMaxLength(500);
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(500);
            entity.Property(e => e.Path).HasMaxLength(500);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UmMenusBackup20250918>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("UM_Menus_Backup_20250918");

            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Icon).HasMaxLength(500);
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(500);
            entity.Property(e => e.Path).HasMaxLength(500);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UmPermission>(entity =>
        {
            entity.ToTable("UM.Permissions");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(500);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UmRole>(entity =>
        {
            entity.ToTable("UM.Roles");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.RoleDescription).HasMaxLength(500);
            entity.Property(e => e.RoleName).HasMaxLength(500);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UmRoleMenusMapping>(entity =>
        {
            entity.ToTable("UM.RoleMenusMapping");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UmRolePermissionsMapping>(entity =>
        {
            entity.ToTable("UM.RolePermissionsMapping");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UmUser>(entity =>
        {
            entity.ToTable("UM.Users");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Email).HasMaxLength(500);
            entity.Property(e => e.FirstName).HasMaxLength(500);
            entity.Property(e => e.FullName).HasMaxLength(500);
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.LastName).HasMaxLength(500);
            entity.Property(e => e.Mobile).HasMaxLength(500);
            entity.Property(e => e.ProfileImageUrl).HasMaxLength(500);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UmUserFamilyMember>(entity =>
        {
            entity.ToTable("UM.UserFamilyMembers");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Email).HasMaxLength(500);
            entity.Property(e => e.FullName).HasMaxLength(500);
            entity.Property(e => e.IdentityNumber).HasMaxLength(500);
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.ProfilePicUrl).HasMaxLength(500);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UmUserOtp>(entity =>
        {
            entity.ToTable("UM.UserOTPs");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.ExpiresAt).HasColumnType("datetime");
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.Purpose).HasMaxLength(500);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UmUserRolesMapping>(entity =>
        {
            entity.ToTable("UM.UserRolesMapping");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
