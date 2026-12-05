using System;
using System.Collections.Generic;
using Devora.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Devora.Data;

public partial class DevoraDbContext : DbContext
{
    public DevoraDbContext(DbContextOptions<DevoraDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AiCallLog> AiCallLogs { get; set; }

    public virtual DbSet<AiRequestDraft> AiRequestDrafts { get; set; }

    public virtual DbSet<AuditEvent> AuditEvents { get; set; }

    public virtual DbSet<Bid> Bids { get; set; }

    public virtual DbSet<BidRevision> BidRevisions { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Contract> Contracts { get; set; }

    public virtual DbSet<ContractChangeRequest> ContractChangeRequests { get; set; }

    public virtual DbSet<Conversation> Conversations { get; set; }

    public virtual DbSet<ConversationParticipant> ConversationParticipants { get; set; }

    public virtual DbSet<CustomRequest> CustomRequests { get; set; }

    public virtual DbSet<DevicePushToken> DevicePushTokens { get; set; }

    public virtual DbSet<Dispute> Disputes { get; set; }

    public virtual DbSet<DisputeEvidence> DisputeEvidences { get; set; }

    public virtual DbSet<DisputeMessage> DisputeMessages { get; set; }

    public virtual DbSet<DownloadEvent> DownloadEvents { get; set; }

    public virtual DbSet<EscrowHold> EscrowHolds { get; set; }

    public virtual DbSet<EscrowTransition> EscrowTransitions { get; set; }

    public virtual DbSet<FileScanResult> FileScanResults { get; set; }

    public virtual DbSet<KbChunk> KbChunks { get; set; }

    public virtual DbSet<KbDocument> KbDocuments { get; set; }

    public virtual DbSet<LedgerAccount> LedgerAccounts { get; set; }

    public virtual DbSet<LedgerEntry> LedgerEntries { get; set; }

    public virtual DbSet<LedgerTransaction> LedgerTransactions { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<MessageAttachment> MessageAttachments { get; set; }

    public virtual DbSet<Milestone> Milestones { get; set; }

    public virtual DbSet<MilestoneDelivery> MilestoneDeliveries { get; set; }

    public virtual DbSet<MilestoneRevisionRequest> MilestoneRevisionRequests { get; set; }

    public virtual DbSet<ModerationAppeal> ModerationAppeals { get; set; }

    public virtual DbSet<ModerationCase> ModerationCases { get; set; }

    public virtual DbSet<ModerationDecision> ModerationDecisions { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderLicense> OrderLicenses { get; set; }

    public virtual DbSet<OtpCode> OtpCodes { get; set; }

    public virtual DbSet<PaymentAttempt> PaymentAttempts { get; set; }

    public virtual DbSet<PaymentWebhookEvent> PaymentWebhookEvents { get; set; }

    public virtual DbSet<PlatformSetting> PlatformSettings { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductComment> ProductComments { get; set; }

    public virtual DbSet<ProductEmbedding> ProductEmbeddings { get; set; }

    public virtual DbSet<ProductMedium> ProductMedia { get; set; }

    public virtual DbSet<ProductPageView> ProductPageViews { get; set; }

    public virtual DbSet<ProductVersion> ProductVersions { get; set; }

    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

    public virtual DbSet<Refund> Refunds { get; set; }

    public virtual DbSet<Report> Reports { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SellerBalance> SellerBalances { get; set; }

    public virtual DbSet<SellerNotificationPreference> SellerNotificationPreferences { get; set; }

    public virtual DbSet<SellerProfile> SellerProfiles { get; set; }

    public virtual DbSet<SellerVerification> SellerVerifications { get; set; }

    public virtual DbSet<StoredFile> StoredFiles { get; set; }

    public virtual DbSet<SupportTicket> SupportTickets { get; set; }

    public virtual DbSet<SupportTicketAttachment> SupportTicketAttachments { get; set; }

    public virtual DbSet<SupportTicketMessage> SupportTicketMessages { get; set; }

    public virtual DbSet<Tag> Tags { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    public virtual DbSet<UserSession> UserSessions { get; set; }

    public virtual DbSet<WishlistItem> WishlistItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AiCallLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ai_call_logs_pkey");

            entity.ToTable("ai_call_logs");

            entity.HasIndex(e => e.CreatedAt, "ix_ai_call_logs_created").IsDescending();

            entity.HasIndex(e => new { e.UserId, e.CreatedAt }, "ix_ai_call_logs_user").IsDescending(false, true);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CompletionTokens).HasColumnName("completion_tokens");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Error)
                .HasMaxLength(1000)
                .HasColumnName("error");
            entity.Property(e => e.Feature)
                .HasMaxLength(20)
                .HasColumnName("feature");
            entity.Property(e => e.LatencyMs).HasColumnName("latency_ms");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .HasColumnName("model");
            entity.Property(e => e.PromptTokens).HasColumnName("prompt_tokens");
            entity.Property(e => e.Provider)
                .HasMaxLength(50)
                .HasColumnName("provider");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .HasColumnName("status");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.AiCallLogs)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("ai_call_logs_user_id_fkey");
        });

        modelBuilder.Entity<AiRequestDraft>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ai_request_drafts_pkey");

            entity.ToTable("ai_request_drafts");

            entity.HasIndex(e => new { e.BuyerId, e.CreatedAt }, "ix_ai_request_drafts_buyer").IsDescending(false, true);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BuyerId).HasColumnName("buyer_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.InputMasked).HasColumnName("input_masked");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .HasColumnName("model");
            entity.Property(e => e.Output)
                .HasColumnType("jsonb")
                .HasColumnName("output");
            entity.Property(e => e.Provider)
                .HasMaxLength(50)
                .HasColumnName("provider");

            entity.HasOne(d => d.Buyer).WithMany(p => p.AiRequestDrafts)
                .HasForeignKey(d => d.BuyerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ai_request_drafts_buyer_id_fkey");
        });

        modelBuilder.Entity<AuditEvent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("audit_events_pkey");

            entity.ToTable("audit_events");

            entity.HasIndex(e => new { e.ActorId, e.CreatedAt }, "ix_audit_events_actor").IsDescending(false, true);

            entity.HasIndex(e => e.CreatedAt, "ix_audit_events_created").IsDescending();

            entity.HasIndex(e => new { e.EntityType, e.EntityId, e.CreatedAt }, "ix_audit_events_entity").IsDescending(false, false, true);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Action)
                .HasMaxLength(64)
                .HasColumnName("action");
            entity.Property(e => e.ActorId).HasColumnName("actor_id");
            entity.Property(e => e.ActorRole)
                .HasMaxLength(10)
                .HasColumnName("actor_role");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Data)
                .HasColumnType("jsonb")
                .HasColumnName("data");
            entity.Property(e => e.EntityId)
                .HasMaxLength(64)
                .HasColumnName("entity_id");
            entity.Property(e => e.EntityType)
                .HasMaxLength(50)
                .HasColumnName("entity_type");
            entity.Property(e => e.IpEnc).HasColumnName("ip_enc");
            entity.Property(e => e.RetentionUntil).HasColumnName("retention_until");

            entity.HasOne(d => d.Actor).WithMany(p => p.AuditEvents)
                .HasForeignKey(d => d.ActorId)
                .HasConstraintName("audit_events_actor_id_fkey");
        });

        modelBuilder.Entity<Bid>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("bids_pkey");

            entity.ToTable("bids");

            entity.HasIndex(e => new { e.SellerId, e.CreatedAt }, "ix_bids_seller").IsDescending(false, true);

            entity.HasIndex(e => new { e.Id, e.RequestId }, "uq_bids_id_request").IsUnique();

            entity.HasIndex(e => new { e.RequestId, e.SellerId }, "uq_bids_request_seller").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.Approach).HasColumnName("approach");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.RequestId).HasColumnName("request_id");
            entity.Property(e => e.SellerId).HasColumnName("seller_id");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'ACTIVE'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TimelineDays).HasColumnName("timeline_days");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Request).WithMany(p => p.Bids)
                .HasForeignKey(d => d.RequestId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("bids_request_id_fkey");

            entity.HasOne(d => d.Seller).WithMany(p => p.Bids)
                .HasForeignKey(d => d.SellerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("bids_seller_id_fkey");
        });

        modelBuilder.Entity<BidRevision>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("bid_revisions_pkey");

            entity.ToTable("bid_revisions");

            entity.HasIndex(e => new { e.BidId, e.CreatedAt }, "ix_bid_revisions_bid");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.BidId).HasColumnName("bid_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.TimelineDays).HasColumnName("timeline_days");

            entity.HasOne(d => d.Bid).WithMany(p => p.BidRevisions)
                .HasForeignKey(d => d.BidId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("bid_revisions_bid_id_fkey");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("categories_pkey");

            entity.ToTable("categories");

            entity.HasIndex(e => e.Slug, "uq_categories_slug").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasMaxLength(1000)
                .HasColumnName("description");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Slug)
                .HasMaxLength(120)
                .HasColumnName("slug");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<Contract>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("contracts_pkey");

            entity.ToTable("contracts");

            entity.HasIndex(e => e.BuyerId, "ix_contracts_buyer");

            entity.HasIndex(e => e.SellerId, "ix_contracts_seller");

            entity.HasIndex(e => e.BidId, "uq_contracts_bid").IsUnique();

            entity.HasIndex(e => e.RequestId, "uq_contracts_request").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BidId).HasColumnName("bid_id");
            entity.Property(e => e.BuyerId).HasColumnName("buyer_id");
            entity.Property(e => e.CancelReason)
                .HasMaxLength(1000)
                .HasColumnName("cancel_reason");
            entity.Property(e => e.CancelledAt).HasColumnName("cancelled_at");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Currency)
                .HasMaxLength(3)
                .HasDefaultValueSql("'VND'::bpchar")
                .IsFixedLength()
                .HasColumnName("currency");
            entity.Property(e => e.RequestId).HasColumnName("request_id");
            entity.Property(e => e.RevisionLimit)
                .HasDefaultValue(2)
                .HasColumnName("revision_limit");
            entity.Property(e => e.SellerId).HasColumnName("seller_id");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'ACTIVE'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TermsSnapshot).HasColumnName("terms_snapshot");
            entity.Property(e => e.TotalAmount).HasColumnName("total_amount");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Buyer).WithMany(p => p.Contracts)
                .HasForeignKey(d => d.BuyerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("contracts_buyer_id_fkey");

            entity.HasOne(d => d.Seller).WithMany(p => p.Contracts)
                .HasForeignKey(d => d.SellerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("contracts_seller_id_fkey");

            entity.HasOne(d => d.Bid).WithMany(p => p.Contracts)
                .HasPrincipalKey(p => new { p.Id, p.RequestId })
                .HasForeignKey(d => new { d.BidId, d.RequestId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_contracts_bid_request");
        });

        modelBuilder.Entity<ContractChangeRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("contract_change_requests_pkey");

            entity.ToTable("contract_change_requests");

            entity.HasIndex(e => e.ContractId, "ix_contract_change_requests_contract");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.ContractId).HasColumnName("contract_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.RequestedBy).HasColumnName("requested_by");
            entity.Property(e => e.RespondedAt).HasColumnName("responded_at");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .HasDefaultValueSql("'PENDING'::character varying")
                .HasColumnName("status");

            entity.HasOne(d => d.Contract).WithMany(p => p.ContractChangeRequests)
                .HasForeignKey(d => d.ContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("contract_change_requests_contract_id_fkey");

            entity.HasOne(d => d.RequestedByNavigation).WithMany(p => p.ContractChangeRequests)
                .HasForeignKey(d => d.RequestedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("contract_change_requests_requested_by_fkey");
        });

        modelBuilder.Entity<Conversation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("conversations_pkey");

            entity.ToTable("conversations");

            entity.HasIndex(e => e.ProductId, "ix_conversations_product").HasFilter("(product_id IS NOT NULL)");

            entity.HasIndex(e => e.RequestId, "ix_conversations_request").HasFilter("(request_id IS NOT NULL)");

            entity.HasIndex(e => e.ContractId, "ux_conversations_contract")
                .IsUnique()
                .HasFilter("(contract_id IS NOT NULL)");

            entity.HasIndex(e => e.OrderId, "ux_conversations_order")
                .IsUnique()
                .HasFilter("(order_id IS NOT NULL)");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.ContextType)
                .HasMaxLength(10)
                .HasColumnName("context_type");
            entity.Property(e => e.ContractId).HasColumnName("contract_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.RequestId).HasColumnName("request_id");

            entity.HasOne(d => d.Contract).WithOne(p => p.Conversation)
                .HasForeignKey<Conversation>(d => d.ContractId)
                .HasConstraintName("conversations_contract_id_fkey");

            entity.HasOne(d => d.Order).WithOne(p => p.Conversation)
                .HasForeignKey<Conversation>(d => d.OrderId)
                .HasConstraintName("conversations_order_id_fkey");

            entity.HasOne(d => d.Product).WithMany(p => p.Conversations)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("conversations_product_id_fkey");

            entity.HasOne(d => d.Request).WithMany(p => p.Conversations)
                .HasForeignKey(d => d.RequestId)
                .HasConstraintName("conversations_request_id_fkey");
        });

        modelBuilder.Entity<ConversationParticipant>(entity =>
        {
            entity.HasKey(e => new { e.ConversationId, e.UserId }).HasName("conversation_participants_pkey");

            entity.ToTable("conversation_participants");

            entity.HasIndex(e => e.UserId, "ix_conversation_participants_user");

            entity.Property(e => e.ConversationId).HasColumnName("conversation_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.JoinedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("joined_at");
            entity.Property(e => e.LastReadAt).HasColumnName("last_read_at");

            entity.HasOne(d => d.Conversation).WithMany(p => p.ConversationParticipants)
                .HasForeignKey(d => d.ConversationId)
                .HasConstraintName("conversation_participants_conversation_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.ConversationParticipants)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("conversation_participants_user_id_fkey");
        });

        modelBuilder.Entity<CustomRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("custom_requests_pkey");

            entity.ToTable("custom_requests");

            entity.HasIndex(e => new { e.BuyerId, e.CreatedAt }, "ix_custom_requests_buyer").IsDescending(false, true);

            entity.HasIndex(e => e.ClosesAt, "ix_custom_requests_open").HasFilter("((status)::text = 'OPEN'::text)");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AcceptanceCriteria).HasColumnName("acceptance_criteria");
            entity.Property(e => e.AiDraftId).HasColumnName("ai_draft_id");
            entity.Property(e => e.BudgetMax).HasColumnName("budget_max");
            entity.Property(e => e.BudgetMin).HasColumnName("budget_min");
            entity.Property(e => e.BuyerId).HasColumnName("buyer_id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.ClosesAt).HasColumnName("closes_at");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Currency)
                .HasMaxLength(3)
                .HasDefaultValueSql("'VND'::bpchar")
                .IsFixedLength()
                .HasColumnName("currency");
            entity.Property(e => e.Deliverables).HasColumnName("deliverables");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Scope).HasColumnName("scope");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'OPEN'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.AiDraft).WithMany(p => p.CustomRequests)
                .HasForeignKey(d => d.AiDraftId)
                .HasConstraintName("fk_custom_requests_ai_draft");

            entity.HasOne(d => d.Buyer).WithMany(p => p.CustomRequests)
                .HasForeignKey(d => d.BuyerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("custom_requests_buyer_id_fkey");

            entity.HasOne(d => d.Category).WithMany(p => p.CustomRequests)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("custom_requests_category_id_fkey");
        });

        modelBuilder.Entity<DevicePushToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("device_push_tokens_pkey");

            entity.ToTable("device_push_tokens");

            entity.HasIndex(e => e.UserId, "ix_device_push_tokens_user").HasFilter("(revoked_at IS NULL)");

            entity.HasIndex(e => e.ExpoToken, "uq_device_push_tokens_token").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.ExpoToken)
                .HasMaxLength(255)
                .HasColumnName("expo_token");
            entity.Property(e => e.LastSeenAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("last_seen_at");
            entity.Property(e => e.Platform)
                .HasMaxLength(10)
                .HasDefaultValueSql("'ANDROID'::character varying")
                .HasColumnName("platform");
            entity.Property(e => e.RevokedAt).HasColumnName("revoked_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.DevicePushTokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("device_push_tokens_user_id_fkey");
        });

        modelBuilder.Entity<Dispute>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("disputes_pkey");

            entity.ToTable("disputes");

            entity.HasIndex(e => new { e.CreatedAt, e.Id }, "ix_disputes_queue").HasFilter("((status)::text = ANY ((ARRAY['OPEN'::character varying, 'UNDER_REVIEW'::character varying])::text[]))");

            entity.HasIndex(e => e.EscrowHoldId, "ux_disputes_open_hold")
                .IsUnique()
                .HasFilter("((status)::text = ANY ((ARRAY['OPEN'::character varying, 'UNDER_REVIEW'::character varying])::text[]))");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DecidedAt).HasColumnName("decided_at");
            entity.Property(e => e.DecidedBy).HasColumnName("decided_by");
            entity.Property(e => e.DecisionReason).HasColumnName("decision_reason");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.EscrowHoldId).HasColumnName("escrow_hold_id");
            entity.Property(e => e.OpenedBy).HasColumnName("opened_by");
            entity.Property(e => e.ReasonCode)
                .HasMaxLength(30)
                .HasColumnName("reason_code");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'OPEN'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.DecidedByNavigation).WithMany(p => p.DisputeDecidedByNavigations)
                .HasForeignKey(d => d.DecidedBy)
                .HasConstraintName("disputes_decided_by_fkey");

            entity.HasOne(d => d.EscrowHold).WithOne(p => p.Dispute)
                .HasForeignKey<Dispute>(d => d.EscrowHoldId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("disputes_escrow_hold_id_fkey");

            entity.HasOne(d => d.OpenedByNavigation).WithMany(p => p.DisputeOpenedByNavigations)
                .HasForeignKey(d => d.OpenedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("disputes_opened_by_fkey");
        });

        modelBuilder.Entity<DisputeEvidence>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("dispute_evidences_pkey");

            entity.ToTable("dispute_evidences");

            entity.HasIndex(e => e.DisputeId, "ix_dispute_evidences_dispute");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.ContentType)
                .HasMaxLength(20)
                .HasColumnName("content_type");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DisputeId).HasColumnName("dispute_id");
            entity.Property(e => e.Sha256)
                .HasMaxLength(64)
                .IsFixedLength()
                .HasColumnName("sha256");
            entity.Property(e => e.SizeBytes).HasColumnName("size_bytes");
            entity.Property(e => e.StorageKey).HasColumnName("storage_key");
            entity.Property(e => e.UploadedBy).HasColumnName("uploaded_by");

            entity.HasOne(d => d.Dispute).WithMany(p => p.DisputeEvidences)
                .HasForeignKey(d => d.DisputeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("dispute_evidences_dispute_id_fkey");

            entity.HasOne(d => d.UploadedByNavigation).WithMany(p => p.DisputeEvidences)
                .HasForeignKey(d => d.UploadedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("dispute_evidences_uploaded_by_fkey");
        });

        modelBuilder.Entity<DisputeMessage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("dispute_messages_pkey");

            entity.ToTable("dispute_messages");

            entity.HasIndex(e => new { e.DisputeId, e.CreatedAt }, "ix_dispute_messages_dispute");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Body).HasColumnName("body");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DisputeId).HasColumnName("dispute_id");
            entity.Property(e => e.Kind)
                .HasMaxLength(10)
                .HasDefaultValueSql("'MESSAGE'::character varying")
                .HasColumnName("kind");
            entity.Property(e => e.SenderId).HasColumnName("sender_id");

            entity.HasOne(d => d.Dispute).WithMany(p => p.DisputeMessages)
                .HasForeignKey(d => d.DisputeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("dispute_messages_dispute_id_fkey");

            entity.HasOne(d => d.Sender).WithMany(p => p.DisputeMessages)
                .HasForeignKey(d => d.SenderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("dispute_messages_sender_id_fkey");
        });

        modelBuilder.Entity<DownloadEvent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("download_events_pkey");

            entity.ToTable("download_events");

            entity.HasIndex(e => new { e.MilestoneId, e.CreatedAt }, "ix_download_events_milestone")
                .IsDescending(false, true)
                .HasFilter("(milestone_id IS NOT NULL)");

            entity.HasIndex(e => new { e.OrderId, e.CreatedAt }, "ix_download_events_order")
                .IsDescending(false, true)
                .HasFilter("(order_id IS NOT NULL)");

            entity.HasIndex(e => new { e.UserId, e.CreatedAt }, "ix_download_events_user").IsDescending(false, true);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.FileId).HasColumnName("file_id");
            entity.Property(e => e.FileSha256)
                .HasMaxLength(64)
                .IsFixedLength()
                .HasColumnName("file_sha256");
            entity.Property(e => e.IpEnc).HasColumnName("ip_enc");
            entity.Property(e => e.MilestoneId).HasColumnName("milestone_id");
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.UserAgent)
                .HasMaxLength(512)
                .HasColumnName("user_agent");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.File).WithMany(p => p.DownloadEvents)
                .HasForeignKey(d => d.FileId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("download_events_file_id_fkey");

            entity.HasOne(d => d.Milestone).WithMany(p => p.DownloadEvents)
                .HasForeignKey(d => d.MilestoneId)
                .HasConstraintName("download_events_milestone_id_fkey");

            entity.HasOne(d => d.Order).WithMany(p => p.DownloadEvents)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("download_events_order_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.DownloadEvents)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("download_events_user_id_fkey");
        });

        modelBuilder.Entity<EscrowHold>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("escrow_holds_pkey");

            entity.ToTable("escrow_holds");

            entity.HasIndex(e => e.BuyerId, "ix_escrow_holds_buyer");

            entity.HasIndex(e => new { e.ExpiresAt, e.Id }, "ix_escrow_holds_due").HasFilter("((status)::text = 'HOLDING'::text)");

            entity.HasIndex(e => new { e.SellerId, e.Status }, "ix_escrow_holds_seller");

            entity.HasIndex(e => e.MilestoneId, "ux_escrow_holds_milestone")
                .IsUnique()
                .HasFilter("(milestone_id IS NOT NULL)");

            entity.HasIndex(e => e.OrderId, "ux_escrow_holds_order")
                .IsUnique()
                .HasFilter("(order_id IS NOT NULL)");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.BuyerId).HasColumnName("buyer_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Currency)
                .HasMaxLength(3)
                .HasDefaultValueSql("'VND'::bpchar")
                .IsFixedLength()
                .HasColumnName("currency");
            entity.Property(e => e.ExpiresAt).HasColumnName("expires_at");
            entity.Property(e => e.FeeAmount).HasColumnName("fee_amount");
            entity.Property(e => e.HeldAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("held_at");
            entity.Property(e => e.HoldHours).HasColumnName("hold_hours");
            entity.Property(e => e.MilestoneId).HasColumnName("milestone_id");
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.ReleasedAt).HasColumnName("released_at");
            entity.Property(e => e.SellerId).HasColumnName("seller_id");
            entity.Property(e => e.SourceType)
                .HasMaxLength(10)
                .HasColumnName("source_type");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'HOLDING'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Buyer).WithMany(p => p.EscrowHolds)
                .HasForeignKey(d => d.BuyerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("escrow_holds_buyer_id_fkey");

            entity.HasOne(d => d.Milestone).WithOne(p => p.EscrowHold)
                .HasForeignKey<EscrowHold>(d => d.MilestoneId)
                .HasConstraintName("escrow_holds_milestone_id_fkey");

            entity.HasOne(d => d.Order).WithOne(p => p.EscrowHold)
                .HasForeignKey<EscrowHold>(d => d.OrderId)
                .HasConstraintName("escrow_holds_order_id_fkey");

            entity.HasOne(d => d.Seller).WithMany(p => p.EscrowHolds)
                .HasForeignKey(d => d.SellerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("escrow_holds_seller_id_fkey");
        });

        modelBuilder.Entity<EscrowTransition>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("escrow_transitions_pkey");

            entity.ToTable("escrow_transitions");

            entity.HasIndex(e => new { e.HoldId, e.CreatedAt }, "ix_escrow_transitions_hold");

            entity.HasIndex(e => e.IdempotencyKey, "uq_escrow_transitions_idem").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.ActorId).HasColumnName("actor_id");
            entity.Property(e => e.ActorType)
                .HasMaxLength(10)
                .HasColumnName("actor_type");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.FromStatus)
                .HasMaxLength(20)
                .HasColumnName("from_status");
            entity.Property(e => e.HoldId).HasColumnName("hold_id");
            entity.Property(e => e.IdempotencyKey)
                .HasMaxLength(100)
                .HasColumnName("idempotency_key");
            entity.Property(e => e.Reason)
                .HasMaxLength(1000)
                .HasColumnName("reason");
            entity.Property(e => e.ToStatus)
                .HasMaxLength(20)
                .HasColumnName("to_status");

            entity.HasOne(d => d.Actor).WithMany(p => p.EscrowTransitions)
                .HasForeignKey(d => d.ActorId)
                .HasConstraintName("escrow_transitions_actor_id_fkey");

            entity.HasOne(d => d.Hold).WithMany(p => p.EscrowTransitions)
                .HasForeignKey(d => d.HoldId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("escrow_transitions_hold_id_fkey");
        });

        modelBuilder.Entity<FileScanResult>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("file_scan_results_pkey");

            entity.ToTable("file_scan_results");

            entity.HasIndex(e => new { e.FileId, e.CreatedAt }, "ix_file_scan_results_file").IsDescending(false, true);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Engine)
                .HasMaxLength(50)
                .HasColumnName("engine");
            entity.Property(e => e.FileId).HasColumnName("file_id");
            entity.Property(e => e.Result)
                .HasMaxLength(10)
                .HasColumnName("result");
            entity.Property(e => e.Signature)
                .HasMaxLength(255)
                .HasColumnName("signature");

            entity.HasOne(d => d.File).WithMany(p => p.FileScanResults)
                .HasForeignKey(d => d.FileId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("file_scan_results_file_id_fkey");
        });

        modelBuilder.Entity<KbChunk>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("kb_chunks_pkey");

            entity.ToTable("kb_chunks");

            entity.HasIndex(e => new { e.DocumentId, e.Model, e.ChunkNo }, "uq_kb_chunks_chunk").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.ChunkNo).HasColumnName("chunk_no");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DocumentId).HasColumnName("document_id");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .HasColumnName("model");

            entity.HasOne(d => d.Document).WithMany(p => p.KbChunks)
                .HasForeignKey(d => d.DocumentId)
                .HasConstraintName("kb_chunks_document_id_fkey");
        });

        modelBuilder.Entity<KbDocument>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("kb_documents_pkey");

            entity.ToTable("kb_documents");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Body).HasColumnName("body");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.IsPublished).HasColumnName("is_published");
            entity.Property(e => e.SourceUrl)
                .HasMaxLength(2048)
                .HasColumnName("source_url");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<LedgerAccount>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ledger_accounts_pkey");

            entity.ToTable("ledger_accounts");

            entity.HasIndex(e => new { e.AccountType, e.OwnerUserId, e.Currency }, "uq_ledger_accounts").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AccountType)
                .HasMaxLength(30)
                .HasColumnName("account_type");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Currency)
                .HasMaxLength(3)
                .HasDefaultValueSql("'VND'::bpchar")
                .IsFixedLength()
                .HasColumnName("currency");
            entity.Property(e => e.OwnerUserId).HasColumnName("owner_user_id");

            entity.HasOne(d => d.OwnerUser).WithMany(p => p.LedgerAccounts)
                .HasForeignKey(d => d.OwnerUserId)
                .HasConstraintName("ledger_accounts_owner_user_id_fkey");
        });

        modelBuilder.Entity<LedgerEntry>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ledger_entries_pkey");

            entity.ToTable("ledger_entries");

            entity.HasIndex(e => new { e.AccountId, e.CreatedAt }, "ix_ledger_entries_account");

            entity.HasIndex(e => e.TransactionId, "ix_ledger_entries_tx");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AccountId).HasColumnName("account_id");
            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Currency)
                .HasMaxLength(3)
                .HasDefaultValueSql("'VND'::bpchar")
                .IsFixedLength()
                .HasColumnName("currency");
            entity.Property(e => e.TransactionId).HasColumnName("transaction_id");

            entity.HasOne(d => d.Account).WithMany(p => p.LedgerEntries)
                .HasForeignKey(d => d.AccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ledger_entries_account_id_fkey");

            entity.HasOne(d => d.Transaction).WithMany(p => p.LedgerEntries)
                .HasForeignKey(d => d.TransactionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ledger_entries_transaction_id_fkey");
        });

        modelBuilder.Entity<LedgerTransaction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ledger_transactions_pkey");

            entity.ToTable("ledger_transactions");

            entity.HasIndex(e => e.EscrowHoldId, "ix_ledger_transactions_hold");

            entity.HasIndex(e => e.IdempotencyKey, "uq_ledger_transactions_idem").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasColumnName("description");
            entity.Property(e => e.EscrowHoldId).HasColumnName("escrow_hold_id");
            entity.Property(e => e.IdempotencyKey)
                .HasMaxLength(100)
                .HasColumnName("idempotency_key");
            entity.Property(e => e.RefundId).HasColumnName("refund_id");
            entity.Property(e => e.TxType)
                .HasMaxLength(30)
                .HasColumnName("tx_type");

            entity.HasOne(d => d.EscrowHold).WithMany(p => p.LedgerTransactions)
                .HasForeignKey(d => d.EscrowHoldId)
                .HasConstraintName("ledger_transactions_escrow_hold_id_fkey");

            entity.HasOne(d => d.Refund).WithMany(p => p.LedgerTransactions)
                .HasForeignKey(d => d.RefundId)
                .HasConstraintName("ledger_transactions_refund_id_fkey");
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("messages_pkey");

            entity.ToTable("messages");

            entity.HasIndex(e => new { e.ConversationId, e.CreatedAt, e.Id }, "ix_messages_conversation");

            entity.HasIndex(e => e.SenderId, "ix_messages_sender");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Body).HasColumnName("body");
            entity.Property(e => e.ConversationId).HasColumnName("conversation_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.EditedAt).HasColumnName("edited_at");
            entity.Property(e => e.IsHidden).HasColumnName("is_hidden");
            entity.Property(e => e.SenderId).HasColumnName("sender_id");

            entity.HasOne(d => d.Conversation).WithMany(p => p.Messages)
                .HasForeignKey(d => d.ConversationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("messages_conversation_id_fkey");

            entity.HasOne(d => d.Sender).WithMany(p => p.Messages)
                .HasForeignKey(d => d.SenderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("messages_sender_id_fkey");
        });

        modelBuilder.Entity<MessageAttachment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("message_attachments_pkey");

            entity.ToTable("message_attachments");

            entity.HasIndex(e => new { e.MessageId, e.Position }, "uq_message_attachments_position").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.ContentType)
                .HasMaxLength(20)
                .HasColumnName("content_type");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.MessageId).HasColumnName("message_id");
            entity.Property(e => e.OriginalName)
                .HasMaxLength(255)
                .HasColumnName("original_name");
            entity.Property(e => e.Position).HasColumnName("position");
            entity.Property(e => e.SizeBytes).HasColumnName("size_bytes");
            entity.Property(e => e.StorageKey).HasColumnName("storage_key");

            entity.HasOne(d => d.Message).WithMany(p => p.MessageAttachments)
                .HasForeignKey(d => d.MessageId)
                .HasConstraintName("message_attachments_message_id_fkey");
        });

        modelBuilder.Entity<Milestone>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("milestones_pkey");

            entity.ToTable("milestones");

            entity.HasIndex(e => e.DueAt, "ix_milestones_due").HasFilter("((status)::text = ANY ((ARRAY['FUNDED'::character varying, 'REVISION_REQUESTED'::character varying])::text[]))");

            entity.HasIndex(e => new { e.ContractId, e.Seq }, "uq_milestones_seq").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AcceptanceCriteria).HasColumnName("acceptance_criteria");
            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.BuyerAgreedAt).HasColumnName("buyer_agreed_at");
            entity.Property(e => e.ContractId).HasColumnName("contract_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Currency)
                .HasMaxLength(3)
                .HasDefaultValueSql("'VND'::bpchar")
                .IsFixedLength()
                .HasColumnName("currency");
            entity.Property(e => e.DueAt).HasColumnName("due_at");
            entity.Property(e => e.RevisionsUsed).HasColumnName("revisions_used");
            entity.Property(e => e.Scope).HasColumnName("scope");
            entity.Property(e => e.SellerAgreedAt).HasColumnName("seller_agreed_at");
            entity.Property(e => e.Seq).HasColumnName("seq");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PROPOSED'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Contract).WithMany(p => p.Milestones)
                .HasForeignKey(d => d.ContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("milestones_contract_id_fkey");
        });

        modelBuilder.Entity<MilestoneDelivery>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("milestone_deliveries_pkey");

            entity.ToTable("milestone_deliveries");

            entity.HasIndex(e => new { e.MilestoneId, e.CreatedAt }, "ix_milestone_deliveries_milestone").IsDescending(false, true);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DeliveredBy).HasColumnName("delivered_by");
            entity.Property(e => e.MilestoneId).HasColumnName("milestone_id");
            entity.Property(e => e.Note)
                .HasMaxLength(4000)
                .HasColumnName("note");

            entity.HasOne(d => d.DeliveredByNavigation).WithMany(p => p.MilestoneDeliveries)
                .HasForeignKey(d => d.DeliveredBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("milestone_deliveries_delivered_by_fkey");

            entity.HasOne(d => d.Milestone).WithMany(p => p.MilestoneDeliveries)
                .HasForeignKey(d => d.MilestoneId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("milestone_deliveries_milestone_id_fkey");

            entity.HasMany(d => d.Files).WithMany(p => p.Deliveries)
                .UsingEntity<Dictionary<string, object>>(
                    "MilestoneDeliveryFile",
                    r => r.HasOne<StoredFile>().WithMany()
                        .HasForeignKey("FileId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("milestone_delivery_files_file_id_fkey"),
                    l => l.HasOne<MilestoneDelivery>().WithMany()
                        .HasForeignKey("DeliveryId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("milestone_delivery_files_delivery_id_fkey"),
                    j =>
                    {
                        j.HasKey("DeliveryId", "FileId").HasName("milestone_delivery_files_pkey");
                        j.ToTable("milestone_delivery_files");
                        j.HasIndex(new[] { "FileId" }, "ix_milestone_delivery_files_file");
                        j.IndexerProperty<Guid>("DeliveryId").HasColumnName("delivery_id");
                        j.IndexerProperty<Guid>("FileId").HasColumnName("file_id");
                    });
        });

        modelBuilder.Entity<MilestoneRevisionRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("milestone_revision_requests_pkey");

            entity.ToTable("milestone_revision_requests");

            entity.HasIndex(e => e.MilestoneId, "ix_milestone_revision_requests_milestone");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.MilestoneId).HasColumnName("milestone_id");
            entity.Property(e => e.Note)
                .HasMaxLength(4000)
                .HasColumnName("note");
            entity.Property(e => e.RequestedBy).HasColumnName("requested_by");

            entity.HasOne(d => d.Milestone).WithMany(p => p.MilestoneRevisionRequests)
                .HasForeignKey(d => d.MilestoneId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("milestone_revision_requests_milestone_id_fkey");

            entity.HasOne(d => d.RequestedByNavigation).WithMany(p => p.MilestoneRevisionRequests)
                .HasForeignKey(d => d.RequestedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("milestone_revision_requests_requested_by_fkey");
        });

        modelBuilder.Entity<ModerationAppeal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("moderation_appeals_pkey");

            entity.ToTable("moderation_appeals");

            entity.HasIndex(e => e.CaseId, "ux_moderation_appeals_pending")
                .IsUnique()
                .HasFilter("((status)::text = 'PENDING'::text)");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AppellantId).HasColumnName("appellant_id");
            entity.Property(e => e.CaseId).HasColumnName("case_id");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.ResolutionNote)
                .HasMaxLength(2000)
                .HasColumnName("resolution_note");
            entity.Property(e => e.ResolvedAt).HasColumnName("resolved_at");
            entity.Property(e => e.ResolvedBy).HasColumnName("resolved_by");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .HasDefaultValueSql("'PENDING'::character varying")
                .HasColumnName("status");

            entity.HasOne(d => d.Appellant).WithMany(p => p.ModerationAppealAppellants)
                .HasForeignKey(d => d.AppellantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("moderation_appeals_appellant_id_fkey");

            entity.HasOne(d => d.Case).WithOne(p => p.ModerationAppeal)
                .HasForeignKey<ModerationAppeal>(d => d.CaseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("moderation_appeals_case_id_fkey");

            entity.HasOne(d => d.ResolvedByNavigation).WithMany(p => p.ModerationAppealResolvedByNavigations)
                .HasForeignKey(d => d.ResolvedBy)
                .HasConstraintName("moderation_appeals_resolved_by_fkey");
        });

        modelBuilder.Entity<ModerationCase>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("moderation_cases_pkey");

            entity.ToTable("moderation_cases");

            entity.HasIndex(e => e.CreatedAt, "ix_moderation_cases_queue").HasFilter("((status)::text <> 'CLOSED'::text)");

            entity.HasIndex(e => new { e.TargetType, e.TargetId }, "ix_moderation_cases_target");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AssignedAdminId).HasColumnName("assigned_admin_id");
            entity.Property(e => e.ClosedAt).HasColumnName("closed_at");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.ReportId).HasColumnName("report_id");
            entity.Property(e => e.RuleCode)
                .HasMaxLength(50)
                .HasColumnName("rule_code");
            entity.Property(e => e.Source)
                .HasMaxLength(10)
                .HasColumnName("source");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .HasDefaultValueSql("'OPEN'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TargetId).HasColumnName("target_id");
            entity.Property(e => e.TargetType)
                .HasMaxLength(10)
                .HasColumnName("target_type");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.AssignedAdmin).WithMany(p => p.ModerationCases)
                .HasForeignKey(d => d.AssignedAdminId)
                .HasConstraintName("moderation_cases_assigned_admin_id_fkey");

            entity.HasOne(d => d.Report).WithMany(p => p.ModerationCases)
                .HasForeignKey(d => d.ReportId)
                .HasConstraintName("moderation_cases_report_id_fkey");
        });

        modelBuilder.Entity<ModerationDecision>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("moderation_decisions_pkey");

            entity.ToTable("moderation_decisions");

            entity.HasIndex(e => new { e.CaseId, e.CreatedAt }, "ix_moderation_decisions_case");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Action)
                .HasMaxLength(20)
                .HasColumnName("action");
            entity.Property(e => e.AdminId).HasColumnName("admin_id");
            entity.Property(e => e.CaseId).HasColumnName("case_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Reason)
                .HasMaxLength(2000)
                .HasColumnName("reason");

            entity.HasOne(d => d.Admin).WithMany(p => p.ModerationDecisions)
                .HasForeignKey(d => d.AdminId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("moderation_decisions_admin_id_fkey");

            entity.HasOne(d => d.Case).WithMany(p => p.ModerationDecisions)
                .HasForeignKey(d => d.CaseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("moderation_decisions_case_id_fkey");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("notifications_pkey");

            entity.ToTable("notifications");

            entity.HasIndex(e => new { e.UserId, e.CreatedAt }, "ix_notifications_unread")
                .IsDescending(false, true)
                .HasFilter("(read_at IS NULL)");

            entity.HasIndex(e => new { e.UserId, e.CreatedAt }, "ix_notifications_user").IsDescending(false, true);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Body).HasColumnName("body");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Data)
                .HasColumnType("jsonb")
                .HasColumnName("data");
            entity.Property(e => e.ReadAt).HasColumnName("read_at");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasColumnName("type");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("notifications_user_id_fkey");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("orders_pkey");

            entity.ToTable("orders");

            entity.HasIndex(e => new { e.BuyerId, e.CreatedAt }, "ix_orders_buyer").IsDescending(false, true);

            entity.HasIndex(e => e.ProductId, "ix_orders_product");

            entity.HasIndex(e => new { e.SellerId, e.CreatedAt }, "ix_orders_seller").IsDescending(false, true);

            entity.HasIndex(e => e.PaymentAttemptId, "uq_orders_payment_attempt").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BuyerId).HasColumnName("buyer_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Currency)
                .HasMaxLength(3)
                .HasDefaultValueSql("'VND'::bpchar")
                .IsFixedLength()
                .HasColumnName("currency");
            entity.Property(e => e.FeeAmount).HasColumnName("fee_amount");
            entity.Property(e => e.FeeBps).HasColumnName("fee_bps");
            entity.Property(e => e.LicenseTermsSnapshot).HasColumnName("license_terms_snapshot");
            entity.Property(e => e.LicenseType)
                .HasMaxLength(20)
                .HasColumnName("license_type");
            entity.Property(e => e.PaymentAttemptId).HasColumnName("payment_attempt_id");
            entity.Property(e => e.PriceSnapshot).HasColumnName("price_snapshot");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.ProductVersionId).HasColumnName("product_version_id");
            entity.Property(e => e.SellerId).HasColumnName("seller_id");
            entity.Property(e => e.SellerNet).HasColumnName("seller_net");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'ACTIVE'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TitleSnapshot)
                .HasMaxLength(200)
                .HasColumnName("title_snapshot");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Buyer).WithMany(p => p.Orders)
                .HasForeignKey(d => d.BuyerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("orders_buyer_id_fkey");

            entity.HasOne(d => d.PaymentAttempt).WithOne(p => p.Order)
                .HasForeignKey<Order>(d => d.PaymentAttemptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("orders_payment_attempt_id_fkey");

            entity.HasOne(d => d.Product).WithMany(p => p.Orders)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("orders_product_id_fkey");

            entity.HasOne(d => d.ProductVersion).WithMany(p => p.Orders)
                .HasForeignKey(d => d.ProductVersionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("orders_product_version_id_fkey");

            entity.HasOne(d => d.Seller).WithMany(p => p.Orders)
                .HasForeignKey(d => d.SellerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("orders_seller_id_fkey");
        });

        modelBuilder.Entity<OrderLicense>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("order_licenses_pkey");

            entity.ToTable("order_licenses");

            entity.HasIndex(e => e.LicenseKey, "uq_order_licenses_key").IsUnique();

            entity.HasIndex(e => e.OrderId, "uq_order_licenses_order").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.LicenseKey)
                .HasMaxLength(40)
                .HasColumnName("license_key");
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.RevokedAt).HasColumnName("revoked_at");
            entity.Property(e => e.RevokedReason)
                .HasMaxLength(500)
                .HasColumnName("revoked_reason");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .HasDefaultValueSql("'ACTIVE'::character varying")
                .HasColumnName("status");

            entity.HasOne(d => d.Order).WithOne(p => p.OrderLicense)
                .HasForeignKey<OrderLicense>(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("order_licenses_order_id_fkey");
        });

        modelBuilder.Entity<OtpCode>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("otp_codes_pkey");

            entity.ToTable("otp_codes");

            entity.HasIndex(e => new { e.Target, e.Purpose, e.CreatedAt }, "ix_otp_codes_target").IsDescending(false, false, true);

            entity.HasIndex(e => e.UserId, "ix_otp_codes_user");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Attempts).HasColumnName("attempts");
            entity.Property(e => e.CodeHash).HasColumnName("code_hash");
            entity.Property(e => e.ConsumedAt).HasColumnName("consumed_at");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.ExpiresAt).HasColumnName("expires_at");
            entity.Property(e => e.LastSentAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("last_sent_at");
            entity.Property(e => e.Purpose)
                .HasMaxLength(20)
                .HasColumnName("purpose");
            entity.Property(e => e.Target)
                .HasMaxLength(320)
                .HasColumnName("target");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.OtpCodes)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("otp_codes_user_id_fkey");
        });

        modelBuilder.Entity<PaymentAttempt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("payment_attempts_pkey");

            entity.ToTable("payment_attempts");

            entity.HasIndex(e => new { e.BuyerId, e.CreatedAt }, "ix_payment_attempts_buyer").IsDescending(false, true);

            entity.HasIndex(e => e.ExpiresAt, "ix_payment_attempts_pending_expiry").HasFilter("((status)::text = 'PENDING'::text)");

            entity.HasIndex(e => e.ReferenceCode, "uq_payment_attempts_reference").IsUnique();

            entity.HasIndex(e => e.MilestoneId, "ux_payment_attempts_open_milestone")
                .IsUnique()
                .HasFilter("(((status)::text = ANY ((ARRAY['PENDING'::character varying, 'PAID'::character varying])::text[])) AND (milestone_id IS NOT NULL))");

            entity.HasIndex(e => new { e.BuyerId, e.ProductId }, "ux_payment_attempts_pending_product")
                .IsUnique()
                .HasFilter("(((status)::text = 'PENDING'::text) AND (product_id IS NOT NULL))");

            entity.HasIndex(e => new { e.Provider, e.ProviderTxnId }, "ux_payment_attempts_provider_txn")
                .IsUnique()
                .HasFilter("(provider_txn_id IS NOT NULL)");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BuyerId).HasColumnName("buyer_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Currency)
                .HasMaxLength(3)
                .HasDefaultValueSql("'VND'::bpchar")
                .IsFixedLength()
                .HasColumnName("currency");
            entity.Property(e => e.ExpectedAmount).HasColumnName("expected_amount");
            entity.Property(e => e.ExpiresAt).HasColumnName("expires_at");
            entity.Property(e => e.FeeBps).HasColumnName("fee_bps");
            entity.Property(e => e.MilestoneId).HasColumnName("milestone_id");
            entity.Property(e => e.PaidAmount).HasColumnName("paid_amount");
            entity.Property(e => e.PaidAt).HasColumnName("paid_at");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Provider)
                .HasMaxLength(10)
                .HasDefaultValueSql("'SEPAY'::character varying")
                .HasColumnName("provider");
            entity.Property(e => e.ProviderTxnId)
                .HasMaxLength(100)
                .HasColumnName("provider_txn_id");
            entity.Property(e => e.Purpose)
                .HasMaxLength(20)
                .HasColumnName("purpose");
            entity.Property(e => e.ReferenceCode)
                .HasMaxLength(32)
                .HasColumnName("reference_code");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PENDING'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Buyer).WithMany(p => p.PaymentAttempts)
                .HasForeignKey(d => d.BuyerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("payment_attempts_buyer_id_fkey");

            entity.HasOne(d => d.Milestone).WithOne(p => p.PaymentAttempt)
                .HasForeignKey<PaymentAttempt>(d => d.MilestoneId)
                .HasConstraintName("payment_attempts_milestone_id_fkey");

            entity.HasOne(d => d.Product).WithMany(p => p.PaymentAttempts)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("payment_attempts_product_id_fkey");
        });

        modelBuilder.Entity<PaymentWebhookEvent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("payment_webhook_events_pkey");

            entity.ToTable("payment_webhook_events");

            entity.HasIndex(e => e.PaymentAttemptId, "ix_payment_webhook_events_attempt");

            entity.HasIndex(e => e.ReceivedAt, "ix_payment_webhook_events_pending").HasFilter("((outcome)::text = 'PENDING'::text)");

            entity.HasIndex(e => new { e.Provider, e.ProviderTxnId }, "uq_payment_webhook_events_txn").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Error)
                .HasMaxLength(1000)
                .HasColumnName("error");
            entity.Property(e => e.Outcome)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PENDING'::character varying")
                .HasColumnName("outcome");
            entity.Property(e => e.PaymentAttemptId).HasColumnName("payment_attempt_id");
            entity.Property(e => e.ProcessedAt).HasColumnName("processed_at");
            entity.Property(e => e.Provider)
                .HasMaxLength(10)
                .HasDefaultValueSql("'SEPAY'::character varying")
                .HasColumnName("provider");
            entity.Property(e => e.ProviderTxnId)
                .HasMaxLength(100)
                .HasColumnName("provider_txn_id");
            entity.Property(e => e.RawPayload)
                .HasColumnType("jsonb")
                .HasColumnName("raw_payload");
            entity.Property(e => e.ReceivedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("received_at");
            entity.Property(e => e.SignatureValid).HasColumnName("signature_valid");

            entity.HasOne(d => d.PaymentAttempt).WithMany(p => p.PaymentWebhookEvents)
                .HasForeignKey(d => d.PaymentAttemptId)
                .HasConstraintName("payment_webhook_events_payment_attempt_id_fkey");
        });

        modelBuilder.Entity<PlatformSetting>(entity =>
        {
            entity.HasKey(e => e.Key).HasName("platform_settings_pkey");

            entity.ToTable("platform_settings");

            entity.Property(e => e.Key)
                .HasMaxLength(64)
                .HasColumnName("key");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasColumnName("description");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by");
            entity.Property(e => e.Value).HasColumnName("value");
            entity.Property(e => e.ValueType)
                .HasMaxLength(10)
                .HasDefaultValueSql("'TEXT'::character varying")
                .HasColumnName("value_type");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.PlatformSettings)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("platform_settings_updated_by_fkey");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("products_pkey");

            entity.ToTable("products");

            entity.HasIndex(e => e.CategoryId, "ix_products_category");

            entity.HasIndex(e => new { e.PublishedAt, e.Id }, "ix_products_published")
                .IsDescending(true, false)
                .HasFilter("((status)::text = 'PUBLISHED'::text)");

            entity.HasIndex(e => e.SearchTsv, "ix_products_search_tsv").HasMethod("gin");

            entity.HasIndex(e => new { e.SellerId, e.CreatedAt }, "ix_products_seller").IsDescending(false, true);

            entity.HasIndex(e => e.Slug, "uq_products_slug").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Currency)
                .HasMaxLength(3)
                .HasDefaultValueSql("'VND'::bpchar")
                .IsFixedLength()
                .HasColumnName("currency");
            entity.Property(e => e.CurrentVersionId).HasColumnName("current_version_id");
            entity.Property(e => e.DemoUrl)
                .HasMaxLength(2048)
                .HasColumnName("demo_url");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.LicenseTerms).HasColumnName("license_terms");
            entity.Property(e => e.LicenseType)
                .HasMaxLength(20)
                .HasColumnName("license_type");
            entity.Property(e => e.OriginalityConfirmedAt).HasColumnName("originality_confirmed_at");
            entity.Property(e => e.Price).HasColumnName("price");
            entity.Property(e => e.PublishedAt).HasColumnName("published_at");
            entity.Property(e => e.SearchTsv)
                .HasComputedColumnSql("to_tsvector('simple'::regconfig, f_unaccent((((COALESCE(title, ''::character varying))::text || ' '::text) || COALESCE(description, ''::text))))", true)
                .HasColumnName("search_tsv");
            entity.Property(e => e.SellerId).HasColumnName("seller_id");
            entity.Property(e => e.Slug)
                .HasMaxLength(220)
                .HasColumnName("slug");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'DRAFT'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TakedownReason)
                .HasMaxLength(500)
                .HasColumnName("takedown_reason");
            entity.Property(e => e.TechStack)
                .HasDefaultValueSql("'{}'::text[]")
                .HasColumnName("tech_stack");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Category).WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("products_category_id_fkey");

            entity.HasOne(d => d.Seller).WithMany(p => p.Products)
                .HasForeignKey(d => d.SellerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("products_seller_id_fkey");

            entity.HasOne(d => d.ProductVersion).WithMany(p => p.Products)
                .HasPrincipalKey(p => new { p.Id, p.ProductId })
                .HasForeignKey(d => new { d.CurrentVersionId, d.Id })
                .HasConstraintName("fk_products_current_version");

            entity.HasMany(d => d.Tags).WithMany(p => p.Products)
                .UsingEntity<Dictionary<string, object>>(
                    "ProductTag",
                    r => r.HasOne<Tag>().WithMany()
                        .HasForeignKey("TagId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("product_tags_tag_id_fkey"),
                    l => l.HasOne<Product>().WithMany()
                        .HasForeignKey("ProductId")
                        .HasConstraintName("product_tags_product_id_fkey"),
                    j =>
                    {
                        j.HasKey("ProductId", "TagId").HasName("product_tags_pkey");
                        j.ToTable("product_tags");
                        j.HasIndex(new[] { "TagId" }, "ix_product_tags_tag");
                        j.IndexerProperty<Guid>("ProductId").HasColumnName("product_id");
                        j.IndexerProperty<Guid>("TagId").HasColumnName("tag_id");
                    });
        });

        modelBuilder.Entity<ProductComment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("product_comments_pkey");

            entity.ToTable("product_comments");

            entity.HasIndex(e => new { e.ParentId, e.CreatedAt }, "ix_product_comments_parent").HasFilter("(parent_id IS NOT NULL)");

            entity.HasIndex(e => new { e.ProductId, e.CreatedAt }, "ix_product_comments_product")
                .IsDescending(false, true)
                .HasFilter("(parent_id IS NULL)");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AuthorId).HasColumnName("author_id");
            entity.Property(e => e.Body).HasColumnName("body");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.HiddenAt).HasColumnName("hidden_at");
            entity.Property(e => e.HiddenBy).HasColumnName("hidden_by");
            entity.Property(e => e.HiddenReason)
                .HasMaxLength(500)
                .HasColumnName("hidden_reason");
            entity.Property(e => e.IsHidden).HasColumnName("is_hidden");
            entity.Property(e => e.IsSellerReply).HasColumnName("is_seller_reply");
            entity.Property(e => e.ParentId).HasColumnName("parent_id");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Author).WithMany(p => p.ProductCommentAuthors)
                .HasForeignKey(d => d.AuthorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("product_comments_author_id_fkey");

            entity.HasOne(d => d.HiddenByNavigation).WithMany(p => p.ProductCommentHiddenByNavigations)
                .HasForeignKey(d => d.HiddenBy)
                .HasConstraintName("product_comments_hidden_by_fkey");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("product_comments_parent_id_fkey");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductComments)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("product_comments_product_id_fkey");
        });

        modelBuilder.Entity<ProductEmbedding>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("product_embeddings_pkey");

            entity.ToTable("product_embeddings");

            entity.HasIndex(e => new { e.ProductId, e.Model, e.ChunkNo }, "uq_product_embeddings_chunk").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.ChunkNo).HasColumnName("chunk_no");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .HasColumnName("model");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.VersionId).HasColumnName("version_id");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductEmbeddings)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("product_embeddings_product_id_fkey");

            entity.HasOne(d => d.Version).WithMany(p => p.ProductEmbeddings)
                .HasForeignKey(d => d.VersionId)
                .HasConstraintName("product_embeddings_version_id_fkey");
        });

        modelBuilder.Entity<ProductMedium>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("product_media_pkey");

            entity.ToTable("product_media");

            entity.HasIndex(e => new { e.ProductId, e.Position }, "uq_product_media_position").IsUnique();

            entity.HasIndex(e => e.ProductId, "ux_product_media_cover")
                .IsUnique()
                .HasFilter("((kind)::text = 'COVER'::text)");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Kind)
                .HasMaxLength(10)
                .HasColumnName("kind");
            entity.Property(e => e.Position).HasColumnName("position");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.StorageKey).HasColumnName("storage_key");

            entity.HasOne(d => d.Product).WithOne(p => p.ProductMedium)
                .HasForeignKey<ProductMedium>(d => d.ProductId)
                .HasConstraintName("product_media_product_id_fkey");
        });

        modelBuilder.Entity<ProductPageView>(entity =>
        {
            entity.HasKey(e => new { e.ProductId, e.ViewDate, e.VisitorHash }).HasName("product_page_views_pkey");

            entity.ToTable("product_page_views");

            entity.HasIndex(e => new { e.ViewDate, e.ProductId }, "ix_product_page_views_date");

            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.ViewDate).HasColumnName("view_date");
            entity.Property(e => e.VisitorHash)
                .HasMaxLength(64)
                .IsFixedLength()
                .HasColumnName("visitor_hash");
            entity.Property(e => e.FirstSeenAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("first_seen_at");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductPageViews)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("product_page_views_product_id_fkey");
        });

        modelBuilder.Entity<ProductVersion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("product_versions_pkey");

            entity.ToTable("product_versions");

            entity.HasIndex(e => new { e.Id, e.ProductId }, "uq_product_versions_id_product").IsUnique();

            entity.HasIndex(e => new { e.ProductId, e.VersionLabel }, "uq_product_versions_label").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Changelog)
                .HasMaxLength(4000)
                .HasColumnName("changelog");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.ReleasedAt).HasColumnName("released_at");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'DRAFT'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.VersionLabel)
                .HasMaxLength(30)
                .HasColumnName("version_label");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductVersions)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("product_versions_product_id_fkey");

            entity.HasMany(d => d.Files).WithMany(p => p.Versions)
                .UsingEntity<Dictionary<string, object>>(
                    "ProductVersionFile",
                    r => r.HasOne<StoredFile>().WithMany()
                        .HasForeignKey("FileId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("product_version_files_file_id_fkey"),
                    l => l.HasOne<ProductVersion>().WithMany()
                        .HasForeignKey("VersionId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("product_version_files_version_id_fkey"),
                    j =>
                    {
                        j.HasKey("VersionId", "FileId").HasName("product_version_files_pkey");
                        j.ToTable("product_version_files");
                        j.HasIndex(new[] { "FileId" }, "ix_product_version_files_file");
                        j.IndexerProperty<Guid>("VersionId").HasColumnName("version_id");
                        j.IndexerProperty<Guid>("FileId").HasColumnName("file_id");
                    });
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("refresh_tokens_pkey");

            entity.ToTable("refresh_tokens");

            entity.HasIndex(e => e.ExpiresAt, "ix_refresh_tokens_expiry");

            entity.HasIndex(e => e.TokenHash, "uq_refresh_tokens_hash").IsUnique();

            entity.HasIndex(e => e.ParentTokenId, "uq_refresh_tokens_parent").IsUnique();

            entity.HasIndex(e => e.SessionId, "ux_refresh_tokens_current")
                .IsUnique()
                .HasFilter("((consumed_at IS NULL) AND (revoked_at IS NULL))");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.ConsumedAt).HasColumnName("consumed_at");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.ExpiresAt).HasColumnName("expires_at");
            entity.Property(e => e.ParentTokenId).HasColumnName("parent_token_id");
            entity.Property(e => e.RevokedAt).HasColumnName("revoked_at");
            entity.Property(e => e.SessionId).HasColumnName("session_id");
            entity.Property(e => e.TokenHash).HasColumnName("token_hash");

            entity.HasOne(d => d.ParentToken).WithOne(p => p.InverseParentToken)
                .HasForeignKey<RefreshToken>(d => d.ParentTokenId)
                .HasConstraintName("refresh_tokens_parent_token_id_fkey");

            entity.HasOne(d => d.Session).WithOne(p => p.RefreshToken)
                .HasForeignKey<RefreshToken>(d => d.SessionId)
                .HasConstraintName("refresh_tokens_session_id_fkey");
        });

        modelBuilder.Entity<Refund>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("refunds_pkey");

            entity.ToTable("refunds");

            entity.HasIndex(e => e.EscrowHoldId, "uq_refunds_hold").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.ConfirmedAt).HasColumnName("confirmed_at");
            entity.Property(e => e.ConfirmedBy).HasColumnName("confirmed_by");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Currency)
                .HasMaxLength(3)
                .HasDefaultValueSql("'VND'::bpchar")
                .IsFixedLength()
                .HasColumnName("currency");
            entity.Property(e => e.DisputeId).HasColumnName("dispute_id");
            entity.Property(e => e.EscrowHoldId).HasColumnName("escrow_hold_id");
            entity.Property(e => e.ExternalReference)
                .HasMaxLength(200)
                .HasColumnName("external_reference");
            entity.Property(e => e.Reason)
                .HasMaxLength(1000)
                .HasColumnName("reason");
            entity.Property(e => e.RequestedBy).HasColumnName("requested_by");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .HasDefaultValueSql("'PENDING'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.ConfirmedByNavigation).WithMany(p => p.RefundConfirmedByNavigations)
                .HasForeignKey(d => d.ConfirmedBy)
                .HasConstraintName("refunds_confirmed_by_fkey");

            entity.HasOne(d => d.Dispute).WithMany(p => p.Refunds)
                .HasForeignKey(d => d.DisputeId)
                .HasConstraintName("fk_refunds_dispute");

            entity.HasOne(d => d.EscrowHold).WithOne(p => p.Refund)
                .HasForeignKey<Refund>(d => d.EscrowHoldId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("refunds_escrow_hold_id_fkey");

            entity.HasOne(d => d.RequestedByNavigation).WithMany(p => p.RefundRequestedByNavigations)
                .HasForeignKey(d => d.RequestedBy)
                .HasConstraintName("refunds_requested_by_fkey");
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("reports_pkey");

            entity.ToTable("reports");

            entity.HasIndex(e => e.CreatedAt, "ix_reports_open").HasFilter("((status)::text = ANY ((ARRAY['OPEN'::character varying, 'IN_REVIEW'::character varying])::text[]))");

            entity.HasIndex(e => new { e.TargetType, e.TargetId }, "ix_reports_target");

            entity.HasIndex(e => new { e.ReporterId, e.TargetType, e.TargetId }, "ux_reports_open_per_reporter")
                .IsUnique()
                .HasFilter("((status)::text = ANY ((ARRAY['OPEN'::character varying, 'IN_REVIEW'::character varying])::text[]))");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Reason)
                .HasMaxLength(1000)
                .HasColumnName("reason");
            entity.Property(e => e.ReporterId).HasColumnName("reporter_id");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'OPEN'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TargetId).HasColumnName("target_id");
            entity.Property(e => e.TargetType)
                .HasMaxLength(10)
                .HasColumnName("target_type");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Reporter).WithMany(p => p.Reports)
                .HasForeignKey(d => d.ReporterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("reports_reporter_id_fkey");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("reviews_pkey");

            entity.ToTable("reviews");

            entity.HasIndex(e => e.CreatedAt, "ix_reviews_visible")
                .IsDescending()
                .HasFilter("(NOT is_hidden)");

            entity.HasIndex(e => e.OrderId, "uq_reviews_order").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Comment)
                .HasMaxLength(2000)
                .HasColumnName("comment");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.HiddenAt).HasColumnName("hidden_at");
            entity.Property(e => e.HiddenBy).HasColumnName("hidden_by");
            entity.Property(e => e.HiddenReason)
                .HasMaxLength(500)
                .HasColumnName("hidden_reason");
            entity.Property(e => e.IsHidden).HasColumnName("is_hidden");
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.Rating).HasColumnName("rating");
            entity.Property(e => e.SellerRepliedAt).HasColumnName("seller_replied_at");
            entity.Property(e => e.SellerReply)
                .HasMaxLength(2000)
                .HasColumnName("seller_reply");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.HiddenByNavigation).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.HiddenBy)
                .HasConstraintName("reviews_hidden_by_fkey");

            entity.HasOne(d => d.Order).WithOne(p => p.Review)
                .HasForeignKey<Review>(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("reviews_order_id_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.HasIndex(e => e.Name, "uq_roles_name").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasColumnName("name");
        });

        modelBuilder.Entity<SellerBalance>(entity =>
        {
            entity.HasKey(e => e.SellerId).HasName("seller_balances_pkey");

            entity.ToTable("seller_balances");

            entity.Property(e => e.SellerId)
                .ValueGeneratedNever()
                .HasColumnName("seller_id");
            entity.Property(e => e.Available).HasColumnName("available");
            entity.Property(e => e.Currency)
                .HasMaxLength(3)
                .HasDefaultValueSql("'VND'::bpchar")
                .IsFixedLength()
                .HasColumnName("currency");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Seller).WithOne(p => p.SellerBalance)
                .HasForeignKey<SellerBalance>(d => d.SellerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("seller_balances_seller_id_fkey");
        });

        modelBuilder.Entity<SellerNotificationPreference>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("seller_notification_preferences_pkey");

            entity.ToTable("seller_notification_preferences");

            entity.Property(e => e.UserId)
                .ValueGeneratedNever()
                .HasColumnName("user_id");
            entity.Property(e => e.EmailDispute)
                .HasDefaultValue(true)
                .HasColumnName("email_dispute");
            entity.Property(e => e.EmailNewOrder)
                .HasDefaultValue(true)
                .HasColumnName("email_new_order");
            entity.Property(e => e.EmailQuestion)
                .HasDefaultValue(true)
                .HasColumnName("email_question");
            entity.Property(e => e.EmailReview)
                .HasDefaultValue(true)
                .HasColumnName("email_review");
            entity.Property(e => e.EmailWeeklySummary).HasColumnName("email_weekly_summary");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.User).WithOne(p => p.SellerNotificationPreference)
                .HasForeignKey<SellerNotificationPreference>(d => d.UserId)
                .HasConstraintName("seller_notification_preferences_user_id_fkey");
        });

        modelBuilder.Entity<SellerProfile>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("seller_profiles_pkey");

            entity.ToTable("seller_profiles");

            entity.Property(e => e.UserId)
                .ValueGeneratedNever()
                .HasColumnName("user_id");
            entity.Property(e => e.Bio)
                .HasMaxLength(2000)
                .HasColumnName("bio");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.PortfolioUrl)
                .HasMaxLength(2048)
                .HasColumnName("portfolio_url");
            entity.Property(e => e.ShopName)
                .HasMaxLength(100)
                .HasColumnName("shop_name");
            entity.Property(e => e.Specialties)
                .HasDefaultValueSql("'{}'::text[]")
                .HasColumnName("specialties");
            entity.Property(e => e.SuspendedAt).HasColumnName("suspended_at");
            entity.Property(e => e.SuspensionReason)
                .HasMaxLength(500)
                .HasColumnName("suspension_reason");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
            entity.Property(e => e.VerificationStatus)
                .HasMaxLength(20)
                .HasDefaultValueSql("'UNVERIFIED'::character varying")
                .HasColumnName("verification_status");
            entity.Property(e => e.VerifiedAt).HasColumnName("verified_at");

            entity.HasOne(d => d.User).WithOne(p => p.SellerProfile)
                .HasForeignKey<SellerProfile>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("seller_profiles_user_id_fkey");
        });

        modelBuilder.Entity<SellerVerification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("seller_verifications_pkey");

            entity.ToTable("seller_verifications");

            entity.HasIndex(e => new { e.SellerId, e.CreatedAt }, "ix_seller_verifications_seller").IsDescending(false, true);

            entity.HasIndex(e => e.SellerId, "ux_seller_verifications_pending")
                .IsUnique()
                .HasFilter("((status)::text = 'PENDING'::text)");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DecisionReason)
                .HasMaxLength(1000)
                .HasColumnName("decision_reason");
            entity.Property(e => e.IdDocumentKey).HasColumnName("id_document_key");
            entity.Property(e => e.IdNumberEnc).HasColumnName("id_number_enc");
            entity.Property(e => e.LegalNameEnc).HasColumnName("legal_name_enc");
            entity.Property(e => e.RetentionUntil).HasColumnName("retention_until");
            entity.Property(e => e.ReviewedAt).HasColumnName("reviewed_at");
            entity.Property(e => e.ReviewedBy).HasColumnName("reviewed_by");
            entity.Property(e => e.SellerId).HasColumnName("seller_id");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PENDING'::character varying")
                .HasColumnName("status");

            entity.HasOne(d => d.ReviewedByNavigation).WithMany(p => p.SellerVerifications)
                .HasForeignKey(d => d.ReviewedBy)
                .HasConstraintName("seller_verifications_reviewed_by_fkey");

            entity.HasOne(d => d.Seller).WithOne(p => p.SellerVerification)
                .HasForeignKey<SellerVerification>(d => d.SellerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("seller_verifications_seller_id_fkey");
        });

        modelBuilder.Entity<StoredFile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("stored_files_pkey");

            entity.ToTable("stored_files");

            entity.HasIndex(e => e.CreatedAt, "ix_stored_files_pending").HasFilter("((scan_status)::text = 'PENDING'::text)");

            entity.HasIndex(e => e.UploadedBy, "ix_stored_files_uploader");

            entity.HasIndex(e => e.StorageKey, "uq_stored_files_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.ContentType)
                .HasMaxLength(100)
                .HasColumnName("content_type");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.FileName)
                .HasMaxLength(255)
                .HasColumnName("file_name");
            entity.Property(e => e.Purpose)
                .HasMaxLength(30)
                .HasColumnName("purpose");
            entity.Property(e => e.ScanStatus)
                .HasMaxLength(10)
                .HasDefaultValueSql("'PENDING'::character varying")
                .HasColumnName("scan_status");
            entity.Property(e => e.ScannedAt).HasColumnName("scanned_at");
            entity.Property(e => e.Sha256)
                .HasMaxLength(64)
                .IsFixedLength()
                .HasColumnName("sha256");
            entity.Property(e => e.SizeBytes).HasColumnName("size_bytes");
            entity.Property(e => e.StorageKey).HasColumnName("storage_key");
            entity.Property(e => e.UploadedBy).HasColumnName("uploaded_by");

            entity.HasOne(d => d.UploadedByNavigation).WithMany(p => p.StoredFiles)
                .HasForeignKey(d => d.UploadedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stored_files_uploaded_by_fkey");
        });

        modelBuilder.Entity<SupportTicket>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("support_tickets_pkey");

            entity.ToTable("support_tickets");

            entity.HasIndex(e => new { e.Status, e.Priority, e.CreatedAt }, "ix_support_tickets_queue").IsDescending(false, false, true);

            entity.HasIndex(e => new { e.RequesterId, e.CreatedAt }, "ix_support_tickets_requester").IsDescending(false, true);

            entity.HasIndex(e => e.Code, "uq_support_tickets_code").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AssignedAdminId).HasColumnName("assigned_admin_id");
            entity.Property(e => e.Category)
                .HasMaxLength(20)
                .HasColumnName("category");
            entity.Property(e => e.ClosedAt).HasColumnName("closed_at");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.Priority)
                .HasMaxLength(10)
                .HasDefaultValueSql("'NORMAL'::character varying")
                .HasColumnName("priority");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.RequesterId).HasColumnName("requester_id");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .HasDefaultValueSql("'OPEN'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.Subject)
                .HasMaxLength(150)
                .HasColumnName("subject");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.AssignedAdmin).WithMany(p => p.SupportTicketAssignedAdmins)
                .HasForeignKey(d => d.AssignedAdminId)
                .HasConstraintName("support_tickets_assigned_admin_id_fkey");

            entity.HasOne(d => d.Order).WithMany(p => p.SupportTickets)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("support_tickets_order_id_fkey");

            entity.HasOne(d => d.Product).WithMany(p => p.SupportTickets)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("support_tickets_product_id_fkey");

            entity.HasOne(d => d.Requester).WithMany(p => p.SupportTicketRequesters)
                .HasForeignKey(d => d.RequesterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("support_tickets_requester_id_fkey");
        });

        modelBuilder.Entity<SupportTicketAttachment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("support_ticket_attachments_pkey");

            entity.ToTable("support_ticket_attachments");

            entity.HasIndex(e => new { e.MessageId, e.Position }, "uq_support_ticket_attachments_position").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.ContentType)
                .HasMaxLength(20)
                .HasColumnName("content_type");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.MessageId).HasColumnName("message_id");
            entity.Property(e => e.OriginalName)
                .HasMaxLength(255)
                .HasColumnName("original_name");
            entity.Property(e => e.Position).HasColumnName("position");
            entity.Property(e => e.SizeBytes).HasColumnName("size_bytes");
            entity.Property(e => e.StorageKey).HasColumnName("storage_key");

            entity.HasOne(d => d.Message).WithMany(p => p.SupportTicketAttachments)
                .HasForeignKey(d => d.MessageId)
                .HasConstraintName("support_ticket_attachments_message_id_fkey");
        });

        modelBuilder.Entity<SupportTicketMessage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("support_ticket_messages_pkey");

            entity.ToTable("support_ticket_messages");

            entity.HasIndex(e => new { e.TicketId, e.CreatedAt }, "ix_support_ticket_messages_ticket");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AuthorId).HasColumnName("author_id");
            entity.Property(e => e.Body).HasColumnName("body");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.IsStaff).HasColumnName("is_staff");
            entity.Property(e => e.TicketId).HasColumnName("ticket_id");

            entity.HasOne(d => d.Author).WithMany(p => p.SupportTicketMessages)
                .HasForeignKey(d => d.AuthorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("support_ticket_messages_author_id_fkey");

            entity.HasOne(d => d.Ticket).WithMany(p => p.SupportTicketMessages)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("support_ticket_messages_ticket_id_fkey");
        });

        modelBuilder.Entity<Tag>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tags_pkey");

            entity.ToTable("tags");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Username, "uq_users_username").IsUnique();

            entity.HasIndex(e => e.GoogleSubject, "ux_users_google_subject")
                .IsUnique()
                .HasFilter("(google_subject IS NOT NULL)");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AccessFailedCount).HasColumnName("access_failed_count");
            entity.Property(e => e.AvatarKey).HasColumnName("avatar_key");
            entity.Property(e => e.Bio)
                .HasMaxLength(2000)
                .HasColumnName("bio");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(100)
                .HasColumnName("display_name");
            entity.Property(e => e.EmailVerifiedAt).HasColumnName("email_verified_at");
            entity.Property(e => e.GoogleSubject)
                .HasMaxLength(255)
                .HasColumnName("google_subject");
            entity.Property(e => e.LastLoginAt).HasColumnName("last_login_at");
            entity.Property(e => e.LockoutEndAt).HasColumnName("lockout_end_at");
            entity.Property(e => e.PasswordChangedAt).HasColumnName("password_changed_at");
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.PhoneVerifiedAt).HasColumnName("phone_verified_at");
            entity.Property(e => e.SecurityStamp)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("security_stamp");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'ACTIVE'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
            entity.Property(e => e.Username)
                .HasMaxLength(40)
                .HasColumnName("username");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.RoleId }).HasName("user_roles_pkey");

            entity.ToTable("user_roles");

            entity.HasIndex(e => e.RoleId, "ix_user_roles_role");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");

            entity.HasOne(d => d.Role).WithMany(p => p.UserRoles)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_roles_role_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.UserRoles)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("user_roles_user_id_fkey");
        });

        modelBuilder.Entity<UserSession>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_sessions_pkey");

            entity.ToTable("user_sessions");

            entity.HasIndex(e => e.ExpiresAt, "ix_user_sessions_expiry");

            entity.HasIndex(e => new { e.UserId, e.CreatedAt }, "ix_user_sessions_user").IsDescending(false, true);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.ClientType)
                .HasMaxLength(10)
                .HasColumnName("client_type");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DeviceName)
                .HasMaxLength(200)
                .HasColumnName("device_name");
            entity.Property(e => e.ExpiresAt).HasColumnName("expires_at");
            entity.Property(e => e.IpEnc).HasColumnName("ip_enc");
            entity.Property(e => e.LastSeenAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("last_seen_at");
            entity.Property(e => e.RevokeReason)
                .HasMaxLength(20)
                .HasColumnName("revoke_reason");
            entity.Property(e => e.RevokedAt).HasColumnName("revoked_at");
            entity.Property(e => e.SecurityStamp).HasColumnName("security_stamp");
            entity.Property(e => e.UserAgent)
                .HasMaxLength(512)
                .HasColumnName("user_agent");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.UserSessions)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("user_sessions_user_id_fkey");
        });

        modelBuilder.Entity<WishlistItem>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.ProductId }).HasName("wishlist_items_pkey");

            entity.ToTable("wishlist_items");

            entity.HasIndex(e => e.ProductId, "ix_wishlist_items_product");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");

            entity.HasOne(d => d.Product).WithMany(p => p.WishlistItems)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("wishlist_items_product_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.WishlistItems)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("wishlist_items_user_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
