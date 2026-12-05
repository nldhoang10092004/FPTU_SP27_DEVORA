using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class User
{
    public Guid Id { get; set; }

    public string Username { get; set; } = null!;

    public string? PasswordHash { get; set; }

    public string DisplayName { get; set; } = null!;

    public string? AvatarKey { get; set; }

    public string? Bio { get; set; }

    public string? Phone { get; set; }

    public DateTime? EmailVerifiedAt { get; set; }

    public DateTime? PhoneVerifiedAt { get; set; }

    public string Status { get; set; } = null!;

    public Guid SecurityStamp { get; set; }

    public int AccessFailedCount { get; set; }

    public DateTime? LockoutEndAt { get; set; }

    public string? GoogleSubject { get; set; }

    public DateTime? LastLoginAt { get; set; }

    public DateTime? PasswordChangedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<AiCallLog> AiCallLogs { get; set; } = new List<AiCallLog>();

    public virtual ICollection<AiRequestDraft> AiRequestDrafts { get; set; } = new List<AiRequestDraft>();

    public virtual ICollection<AuditEvent> AuditEvents { get; set; } = new List<AuditEvent>();

    public virtual ICollection<ContractChangeRequest> ContractChangeRequests { get; set; } = new List<ContractChangeRequest>();

    public virtual ICollection<Contract> Contracts { get; set; } = new List<Contract>();

    public virtual ICollection<ConversationParticipant> ConversationParticipants { get; set; } = new List<ConversationParticipant>();

    public virtual ICollection<CustomRequest> CustomRequests { get; set; } = new List<CustomRequest>();

    public virtual ICollection<DevicePushToken> DevicePushTokens { get; set; } = new List<DevicePushToken>();

    public virtual ICollection<Dispute> DisputeDecidedByNavigations { get; set; } = new List<Dispute>();

    public virtual ICollection<DisputeEvidence> DisputeEvidences { get; set; } = new List<DisputeEvidence>();

    public virtual ICollection<DisputeMessage> DisputeMessages { get; set; } = new List<DisputeMessage>();

    public virtual ICollection<Dispute> DisputeOpenedByNavigations { get; set; } = new List<Dispute>();

    public virtual ICollection<DownloadEvent> DownloadEvents { get; set; } = new List<DownloadEvent>();

    public virtual ICollection<EscrowHold> EscrowHolds { get; set; } = new List<EscrowHold>();

    public virtual ICollection<EscrowTransition> EscrowTransitions { get; set; } = new List<EscrowTransition>();

    public virtual ICollection<LedgerAccount> LedgerAccounts { get; set; } = new List<LedgerAccount>();

    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();

    public virtual ICollection<MilestoneDelivery> MilestoneDeliveries { get; set; } = new List<MilestoneDelivery>();

    public virtual ICollection<MilestoneRevisionRequest> MilestoneRevisionRequests { get; set; } = new List<MilestoneRevisionRequest>();

    public virtual ICollection<ModerationAppeal> ModerationAppealAppellants { get; set; } = new List<ModerationAppeal>();

    public virtual ICollection<ModerationAppeal> ModerationAppealResolvedByNavigations { get; set; } = new List<ModerationAppeal>();

    public virtual ICollection<ModerationCase> ModerationCases { get; set; } = new List<ModerationCase>();

    public virtual ICollection<ModerationDecision> ModerationDecisions { get; set; } = new List<ModerationDecision>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<OtpCode> OtpCodes { get; set; } = new List<OtpCode>();

    public virtual ICollection<PaymentAttempt> PaymentAttempts { get; set; } = new List<PaymentAttempt>();

    public virtual ICollection<PlatformSetting> PlatformSettings { get; set; } = new List<PlatformSetting>();

    public virtual ICollection<ProductComment> ProductCommentAuthors { get; set; } = new List<ProductComment>();

    public virtual ICollection<ProductComment> ProductCommentHiddenByNavigations { get; set; } = new List<ProductComment>();

    public virtual ICollection<Refund> RefundConfirmedByNavigations { get; set; } = new List<Refund>();

    public virtual ICollection<Refund> RefundRequestedByNavigations { get; set; } = new List<Refund>();

    public virtual ICollection<Report> Reports { get; set; } = new List<Report>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual SellerProfile? SellerProfile { get; set; }

    public virtual ICollection<SellerVerification> SellerVerifications { get; set; } = new List<SellerVerification>();

    public virtual ICollection<StoredFile> StoredFiles { get; set; } = new List<StoredFile>();

    public virtual ICollection<SupportTicket> SupportTicketAssignedAdmins { get; set; } = new List<SupportTicket>();

    public virtual ICollection<SupportTicketMessage> SupportTicketMessages { get; set; } = new List<SupportTicketMessage>();

    public virtual ICollection<SupportTicket> SupportTicketRequesters { get; set; } = new List<SupportTicket>();

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    public virtual ICollection<UserSession> UserSessions { get; set; } = new List<UserSession>();

    public virtual ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
}
