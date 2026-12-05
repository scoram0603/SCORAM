using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ScoramAPI.Models;
using ScoramAPI.Services;

namespace ScoramAPI.Data
{
    public class ScoramDbContext : DbContext
    {
        public ScoramDbContext(DbContextOptions<ScoramDbContext> options) : base(options) { }

        // BUG FIX (SCORAM_TESTS live-attempt timer) -- SQL Server's datetime2 columns don't persist
        // DateTime.Kind. Every value we write is UTC (DateTime.UtcNow throughout the codebase), but
        // once EF Core reads a row back from the database, the materialized DateTime comes back with
        // Kind = Unspecified. System.Text.Json then serializes an Unspecified DateTime WITHOUT a "Z"
        // suffix (e.g. "2026-08-13T09:35:57" instead of "...Z"), so the frontend's `new Date(...)`
        // parses it as LOCAL time instead of UTC. On an IST machine that's a 5:30 offset -- which is
        // exactly why TestRunner's countdown was reading `expiresAt` as already having passed and
        // auto-submitting the attempt within the same second it was created (see StartedAt/ExpiresAt
        // on TestAttemptStartResponseDto, and every other DateTime column below).
        //
        // Fixing this globally here (rather than patching each DTO mapping) means every existing and
        // future DateTime/DateTime? column is protected the same way, not just the Tests module.
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);

            configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
            configurationBuilder.Properties<DateTime?>().HaveConversion<NullableUtcDateTimeConverter>();
        }

        // Core
        public DbSet<User> Users => Set<User>();
        public DbSet<Admin> Admins => Set<Admin>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<ImportJob> ImportJobs => Set<ImportJob>();
        public DbSet<Exam> Exams => Set<Exam>();
        public DbSet<Organization> Organizations => Set<Organization>();
        // "MY EXAMS" -- see Models/UserExamPreference.cs.
        public DbSet<UserExamPreference> UserExamPreferences => Set<UserExamPreference>();
        public DbSet<UserFeedback> UserFeedbacks => Set<UserFeedback>();
        // SUPPORT WORKFLOW -- notes / responses / events on a feedback ticket. See Models/FeedbackNote.cs.
        public DbSet<FeedbackNote> FeedbackNotes => Set<FeedbackNote>();
        // ADMIN PLATFORM -- runtime app config + its append-only revision history. See Models/AppConfigModels.cs.
        public DbSet<AppSetting> AppSettings => Set<AppSetting>();
        public DbSet<AppSettingRevision> AppSettingRevisions => Set<AppSettingRevision>();
        // STUDENT REVIEWS + LANDING CONTENT -- see Models/StudentReviewModels.cs.
        public DbSet<StudentReview> StudentReviews => Set<StudentReview>();
        public DbSet<LandingContentItem> LandingContentItems => Set<LandingContentItem>();
        // OUR TEAM -- leadership members shown on the public Our Team page. See Models/TeamMemberModels.cs.
        public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<QuestionSolution> QuestionSolutions => Set<QuestionSolution>();
        public DbSet<QuestionReport> QuestionReports => Set<QuestionReport>();
        public DbSet<QuestionComment> QuestionComments => Set<QuestionComment>();
        public DbSet<CommentReport> CommentReports => Set<CommentReport>();
        public DbSet<CommentVote> CommentVotes => Set<CommentVote>();
        public DbSet<QuestionVote> QuestionVotes => Set<QuestionVote>();
        public DbSet<ChatRoom> ChatRooms => Set<ChatRoom>();
        public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
        public DbSet<ChatRoomMembership> ChatRoomMemberships => Set<ChatRoomMembership>();
        public DbSet<ChatMessageMention> ChatMessageMentions => Set<ChatMessageMention>();
        public DbSet<ChatReport> ChatReports => Set<ChatReport>();
        public DbSet<ChatPoll> ChatPolls => Set<ChatPoll>();
        public DbSet<ChatPollOption> ChatPollOptions => Set<ChatPollOption>();
        public DbSet<ChatPollVote> ChatPollVotes => Set<ChatPollVote>();
        public DbSet<DirectConversation> DirectConversations => Set<DirectConversation>();
        public DbSet<DirectMessage> DirectMessages => Set<DirectMessage>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<PushSubscription> PushSubscriptions => Set<PushSubscription>();
        public DbSet<DeviceToken> DeviceTokens => Set<DeviceToken>();
        // STUDY PARTNER
        public DbSet<StudyPartnerRequest> StudyPartnerRequests => Set<StudyPartnerRequest>();
        public DbSet<StudyPartnership> StudyPartnerships => Set<StudyPartnership>();
        public DbSet<UserBlock> UserBlocks => Set<UserBlock>();
        public DbSet<UserPrivacySettings> PrivacySettings => Set<UserPrivacySettings>();
        public DbSet<StudyPartnerChallenge> StudyPartnerChallenges => Set<StudyPartnerChallenge>();
        public DbSet<BannedWord> BannedWords => Set<BannedWord>();
        public DbSet<MockTest> MockTests => Set<MockTest>();
        public DbSet<MockTestQuestion> MockTestQuestions => Set<MockTestQuestion>();
        public DbSet<MockTestSection> MockTestSections => Set<MockTestSection>();
        public DbSet<TestImportJob> TestImportJobs => Set<TestImportJob>();
        public DbSet<Quiz> Quizzes => Set<Quiz>();
        public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();
        public DbSet<QuizChallenge> QuizChallenges => Set<QuizChallenge>();
        public DbSet<StudentTestResult> StudentTestResults => Set<StudentTestResult>();
        public DbSet<StudentAnswer> StudentAnswers => Set<StudentAnswer>();
        // SMART PROGRESS
        public DbSet<RevisionAttempt> RevisionAttempts => Set<RevisionAttempt>();
        public DbSet<MistakeRevisionItem> MistakeRevisionItems => Set<MistakeRevisionItem>();
        public DbSet<StudyPlanTask> StudyPlanTasks => Set<StudyPlanTask>();
        public DbSet<AdminTask> AdminTasks => Set<AdminTask>();
        public DbSet<Paper> Papers => Set<Paper>();
        // Previous Year Paper Practice -- existing Question Bank questions mapped onto a Paper.
        public DbSet<PaperQuestionBankLink> PaperQuestionBankLinks => Set<PaperQuestionBankLink>();
        // Shared Stimulus + Paper Instructions (admin content-authoring) -- see Models/SharedStimulusModels.cs.
        public DbSet<SharedStimulus> SharedStimuli => Set<SharedStimulus>();
        public DbSet<PaperQuestionStimulus> PaperQuestionStimuli => Set<PaperQuestionStimulus>();
        public DbSet<PaperInstruction> PaperInstructions => Set<PaperInstruction>();
        public DbSet<AdminPermissionGrant> AdminPermissionGrants => Set<AdminPermissionGrant>();

        // Question Bank (SCORAM_QUESTION_BANK)
        public DbSet<QuestionBankSubject> QuestionBankSubjects => Set<QuestionBankSubject>();

        // BUSINESS IDs -- see Models/BusinessIdModels.cs. Counter = "next number" per prefix;
        // Registry = permanent ledger of every ID ever issued (what guarantees no reuse).
        public DbSet<BusinessIdCounter> BusinessIdCounters => Set<BusinessIdCounter>();
        public DbSet<BusinessIdRegistryEntry> BusinessIdRegistry => Set<BusinessIdRegistryEntry>();
        public DbSet<QuestionBankTopic> QuestionBankTopics => Set<QuestionBankTopic>();
        public DbSet<QuestionBankQuestion> QuestionBankQuestions => Set<QuestionBankQuestion>();
        public DbSet<QuestionBankExamMapping> QuestionBankExamMappings => Set<QuestionBankExamMapping>();
        public DbSet<QuestionBankImportJob> QuestionBankImportJobs => Set<QuestionBankImportJob>();

        // Exam-wise Subject & Topic taxonomy -- see Models/ExamTaxonomyModels.cs.
        public DbSet<ExamSubject> ExamSubjects => Set<ExamSubject>();
        public DbSet<ExamTopic> ExamTopics => Set<ExamTopic>();
        public DbSet<QuestionBankExamClassification> QuestionBankExamClassifications => Set<QuestionBankExamClassification>();

        // Tests -- Practice Tests + Mock Tests (SCORAM_TESTS)
        public DbSet<PracticeTestTemplate> PracticeTestTemplates => Set<PracticeTestTemplate>();
        public DbSet<PracticeTestTemplateQuestion> PracticeTestTemplateQuestions => Set<PracticeTestTemplateQuestion>();

        // Gamification & Engagement (New)
        public DbSet<UserStreak> UserStreaks => Set<UserStreak>();
        public DbSet<UserXP> UserXPs => Set<UserXP>();
        public DbSet<Badge> Badges => Set<Badge>();
        public DbSet<UserBadge> UserBadges => Set<UserBadge>();
        public DbSet<Referral> Referrals => Set<Referral>();
        public DbSet<XpTransaction> XpTransactions => Set<XpTransaction>();
        public DbSet<UserQuestionSolve> UserQuestionSolves => Set<UserQuestionSolve>();

        // Question Bank browsing progress (resume where the student left off) -- not a test attempt.
        public DbSet<QuestionBrowseSession> QuestionBrowseSessions => Set<QuestionBrowseSession>();
        public DbSet<QuestionBrowseAnswer> QuestionBrowseAnswers => Set<QuestionBrowseAnswer>();

        // Exam Utility (New)
        public DbSet<SyllabusTopic> SyllabusTopics => Set<SyllabusTopic>();
        public DbSet<StudentSyllabusProgress> StudentSyllabusProgress => Set<StudentSyllabusProgress>();
        public DbSet<CurrentAffair> CurrentAffairs => Set<CurrentAffair>();
        public DbSet<TypingTestResult> TypingTestResults => Set<TypingTestResult>();
        public DbSet<ExamCalendarEvent> ExamCalendarEvents => Set<ExamCalendarEvent>();
        public DbSet<JobAlert> JobAlerts => Set<JobAlert>();

        // Azure Blob Storage -- file metadata only, actual bytes live in the "uploads" container.
        public DbSet<Document> Documents => Set<Document>();
        public DbSet<Bookmark> Bookmarks => Set<Bookmark>();

        // ---------- BUSINESS IDs: central assignment + edit guard ----------
        //
        // Every insert of an Exam / Subject (QuestionBankSubject) / Test (PracticeTestTemplate) /
        // Mock Test / Admin goes through here, wherever in the app it originates (admin forms, bulk
        // imports, mirror services, bootstrap) -- so nothing that creates one of these has to know
        // Business IDs exist, and a new creation path added later can't forget to assign one.
        //
        // Set ONLY by BusinessIdService.ChangeAsync (the SuperAdmin-only correction flow) for the
        // duration of its own save. Everything else that tries to rewrite an existing BusinessId is
        // rejected below, so "normal admins can't change it" holds even if some future endpoint
        // accidentally binds the property from a request body.
        internal bool AllowBusinessIdChange { get; set; }

        // Shared Stimulus links that point at a QB-link row must go before that row (or its Paper) is
        // deleted. Runs inside SaveChangesAsync so ALL existing delete paths are covered without
        // touching their controllers: UnmapQuestion, Paper delete, exam-merge paper removal, rollbacks.
        // The rows are only relationships -- the SharedStimulus and the questions are never touched.
        private async Task RemoveStimulusLinksOfDeletedEntitiesAsync(CancellationToken ct)
        {
            var deleted = ChangeTracker.Entries().Where(e => e.State == EntityState.Deleted).Select(e => e.Entity).ToList();
            if (deleted.Count == 0) return;

            var linkIds = deleted.OfType<PaperQuestionBankLink>().Select(l => l.Id).ToList();
            var paperIds = deleted.OfType<Paper>().Select(p => p.Id).ToList();
            if (linkIds.Count == 0 && paperIds.Count == 0) return;

            var rows = await PaperQuestionStimuli
                .Where(x => x.PaperQuestionBankLinkId != null
                    && (linkIds.Contains(x.PaperQuestionBankLinkId.Value)
                        || paperIds.Contains(x.PaperQuestionBankLink!.PaperId)))
                .ToListAsync(ct);
            if (rows.Count > 0) PaperQuestionStimuli.RemoveRange(rows);
        }

        public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            await RemoveStimulusLinksOfDeletedEntitiesAsync(cancellationToken);
            GuardBusinessIdEdits();

            var needId = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added
                    && e.Entity is IHasBusinessId b
                    && string.IsNullOrWhiteSpace(b.BusinessId))
                .Select(e => (IHasBusinessId)e.Entity)
                .ToList();

            // Nothing to assign -- or the one-time backfill of existing records hasn't run yet, in
            // which case these new rows stay null and the backfill numbers them in creation order.
            if (needId.Count == 0 || !await BusinessIdGenerator.IsBackfillCompleteAsync(this, cancellationToken))
                return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);

            // Counter increment + registry row + the entity insert must commit or roll back TOGETHER.
            // If the caller already opened a transaction (e.g. Subject Management's merge), join it;
            // otherwise open one just for this save.
            var ownTx = Database.CurrentTransaction == null
                ? await Database.BeginTransactionAsync(cancellationToken)
                : null;
            try
            {
                await BusinessIdGenerator.AssignAsync(this, needId, cancellationToken);
                var saved = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
                if (ownTx != null) await ownTx.CommitAsync(cancellationToken);
                return saved;
            }
            catch
            {
                // The counter bump and registry rows roll back with the transaction; also undo the
                // in-memory side so a caller that retries SaveChanges on these same objects gets fresh
                // IDs instead of re-using ones that were never actually recorded.
                foreach (var entity in needId) entity.BusinessId = null;
                foreach (var entry in ChangeTracker.Entries<BusinessIdRegistryEntry>()
                             .Where(e => e.State == EntityState.Added).ToList())
                    entry.State = EntityState.Detached;
                if (ownTx != null) await ownTx.RollbackAsync(CancellationToken.None);
                throw;
            }
            finally
            {
                if (ownTx != null) await ownTx.DisposeAsync();
            }
        }

        // No code path in the app uses the synchronous SaveChanges (everything is async), but a future
        // one must not be able to silently skip the Business ID rules.
        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            GuardBusinessIdEdits();
            if (ChangeTracker.Entries().Any(e => e.State == EntityState.Added
                    && e.Entity is IHasBusinessId b && string.IsNullOrWhiteSpace(b.BusinessId)))
                throw new NotSupportedException("Use SaveChangesAsync: new records need a Business ID assigned inside a transaction.");
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        // A BusinessId that already has a value may only change via BusinessIdService.ChangeAsync.
        // (null -> value is allowed: that is the one-time backfill assigning an existing record its
        // first ID.)
        private void GuardBusinessIdEdits()
        {
            if (AllowBusinessIdChange) return;

            foreach (var entry in ChangeTracker.Entries().Where(e => e.State == EntityState.Modified && e.Entity is IHasBusinessId))
            {
                var prop = entry.Property(nameof(IHasBusinessId.BusinessId));
                if (!prop.IsModified) continue;

                var original = prop.OriginalValue as string;
                var current = prop.CurrentValue as string;
                if (!string.IsNullOrEmpty(original)
                    && !string.Equals(original, current, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        $"BusinessId is not editable (attempted {original} -> {current ?? "null"}). Only a SuperAdmin can change it, via the Business ID change endpoint.");
                }
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------- Unique constraints ----------
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.PhoneNumber)
                .IsUnique();

            // Explicit HasDefaultValue(true) rather than relying on the C# property initializer --
            // that only covers newly-inserted rows. This also backfills every existing user to "on"
            // when the migration runs, matching "notifications are on by default" for the whole base.
            modelBuilder.Entity<User>().Property(u => u.NotifyOnGroupMessages).HasDefaultValue(true);
            modelBuilder.Entity<User>().Property(u => u.NotifyOnDirectMessages).HasDefaultValue(true);

            // Same "explicit beats relying on the C# initializer" reasoning as the two lines above --
            // false happens to already be bool's own CLR default, but this still backfills every
            // pre-existing row to false explicitly when the migration runs, rather than leaving that
            // to EF's own inference of what a new NOT NULL column's default should be.
            modelBuilder.Entity<User>().Property(u => u.PhoneVerified).HasDefaultValue(false);

            modelBuilder.Entity<Admin>()
                .HasIndex(a => a.Email)
                .IsUnique();

            // GAMIFICATION -- ReferralCode here is a *copy* of the referrer's permanent User.ReferralCode
            // (see User.cs), written onto every successful-referral row, so it is deliberately NOT
            // unique at this table's level -- many rows share one referrer's code. Non-unique index
            // kept only for lookup speed (e.g. admin auditing "who used code X").
            modelBuilder.Entity<Referral>()
                .HasIndex(r => r.ReferralCode);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.ReferralCode)
                .IsUnique()
                .HasFilter("[ReferralCode] IS NOT NULL"); // most users never generate one -- many nulls must coexist

            modelBuilder.Entity<UserStreak>()
                .HasIndex(s => s.UserId)
                .IsUnique();

            modelBuilder.Entity<UserXP>()
                .HasIndex(x => x.UserId)
                .IsUnique();

            // One solve record per (student, question) -- re-visiting a question you've already
            // solved doesn't grant XP/streak credit again.
            modelBuilder.Entity<UserQuestionSolve>()
                .HasIndex(s => new { s.UserId, s.QuestionBankQuestionId })
                .IsUnique();

            // Question Bank browsing progress: at most ONE active session per (student, scope) -- a filtered
            // unique index, so archived sessions ("Start fresh") are unlimited -- and one answer row per
            // (session, question). Deleting a student or a question cleans these up through the cascades.
            modelBuilder.Entity<QuestionBrowseSession>(e =>
            {
                e.HasIndex(s => new { s.UserId, s.Scope })
                    .IsUnique()
                    .HasFilter("[IsActive] = 1")
                    .HasDatabaseName("UX_QuestionBrowseSessions_ActivePerUser");
                e.HasOne(s => s.User).WithMany().HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<QuestionBrowseAnswer>(e =>
            {
                e.HasIndex(a => new { a.SessionId, a.QuestionBankQuestionId }).IsUnique();
                e.HasIndex(a => a.QuestionBankQuestionId);
                e.HasOne(a => a.Session).WithMany(s => s.Answers).HasForeignKey(a => a.SessionId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(a => a.QuestionBankQuestion).WithMany().HasForeignKey(a => a.QuestionBankQuestionId).OnDelete(DeleteBehavior.Cascade);
            });

            // Leaderboard queries filter by CreatedAt range (weekly/monthly) and group by UserId, and
            // exam-wise leaderboards additionally filter by ExamName -- both as composite indexes so
            // neither query pattern falls back to a full table scan as XpTransactions grows.
            modelBuilder.Entity<XpTransaction>()
                .HasIndex(t => new { t.UserId, t.CreatedAt });
            modelBuilder.Entity<XpTransaction>()
                .HasIndex(t => new { t.ExamName, t.CreatedAt });

            // ---------- Business IDs ----------
            // Unique among NON-NULL values (filtered index): existing production rows have no
            // BusinessId until the one-time backfill runs, and SQL Server would otherwise treat a
            // second NULL as a duplicate. BusinessId is never a key or foreign key -- Id (Guid) stays
            // the primary key and every relationship keeps pointing at it.
            modelBuilder.Entity<Exam>().Property(e => e.BusinessId).HasMaxLength(30);
            modelBuilder.Entity<Exam>().HasIndex(e => e.BusinessId).IsUnique().HasFilter("[BusinessId] IS NOT NULL").HasDatabaseName("UX_Exams_BusinessId");
            modelBuilder.Entity<QuestionBankSubject>().Property(s => s.BusinessId).HasMaxLength(30);
            modelBuilder.Entity<QuestionBankSubject>().HasIndex(s => s.BusinessId).IsUnique().HasFilter("[BusinessId] IS NOT NULL").HasDatabaseName("UX_QuestionBankSubjects_BusinessId");
            modelBuilder.Entity<PracticeTestTemplate>().Property(t => t.BusinessId).HasMaxLength(30);
            modelBuilder.Entity<PracticeTestTemplate>().HasIndex(t => t.BusinessId).IsUnique().HasFilter("[BusinessId] IS NOT NULL").HasDatabaseName("UX_PracticeTestTemplates_BusinessId");
            modelBuilder.Entity<MockTest>().Property(m => m.BusinessId).HasMaxLength(30);
            modelBuilder.Entity<MockTest>().HasIndex(m => m.BusinessId).IsUnique().HasFilter("[BusinessId] IS NOT NULL").HasDatabaseName("UX_MockTests_BusinessId");
            modelBuilder.Entity<Admin>().Property(a => a.BusinessId).HasMaxLength(30);
            modelBuilder.Entity<Admin>().HasIndex(a => a.BusinessId).IsUnique().HasFilter("[BusinessId] IS NOT NULL").HasDatabaseName("UX_Admins_BusinessId");

            modelBuilder.Entity<BusinessIdCounter>().HasKey(c => c.CounterKey);
            modelBuilder.Entity<BusinessIdRegistryEntry>().HasKey(r => r.BusinessId);
            modelBuilder.Entity<BusinessIdRegistryEntry>().HasIndex(r => r.EntityId);

            // ---------- Enum -> string conversions (readable in DB) ----------
            modelBuilder.Entity<Admin>().Property(a => a.Role).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<Question>().Property(q => q.DifficultyLevel).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<Question>().Property(q => q.CorrectOption).HasConversion<string>().HasMaxLength(5);

            modelBuilder.Entity<Exam>().HasIndex(e => e.Name).IsUnique();

            // ORGANIZATION HIERARCHY -- see Exam.OrganizationId's own comment. Restrict (not
            // Cascade/SetNull): OrganizationsController's own delete guard already refuses to
            // hard-delete an Organization that still has exams attached (same "Block, not Delete"
            // pattern ExamsController.Delete uses), so this only ever matters as a safety net.
            modelBuilder.Entity<Exam>()
                .HasOne(e => e.Organization)
                .WithMany(o => o.Exams)
                .HasForeignKey(e => e.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Organization>().HasIndex(o => o.Name).IsUnique();

            modelBuilder.Entity<Question>()
                .HasOne(q => q.Exam)
                .WithMany(e => e.Questions)
                .HasForeignKey(q => q.ExamId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<QuestionSolution>().Property(s => s.SolutionType).HasConversion<string>().HasMaxLength(30);
            modelBuilder.Entity<QuestionReport>().Property(r => r.ReportType).HasConversion<string>().HasMaxLength(30);
            modelBuilder.Entity<QuestionReport>().Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<MockTest>().Property(m => m.TestType).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<MockTest>().Property(m => m.Status).HasConversion<string>().HasMaxLength(20);
            // Result release (Instant / AfterDelay / OnDate / AfterWindowEnds) -- readable string column like Status.
            modelBuilder.Entity<MockTest>().Property(m => m.ResultReleaseMode).HasConversion<string>().HasMaxLength(20).HasDefaultValue(ScoramAPI.Enums.ResultReleaseMode.Instant);
            modelBuilder.Entity<MockTest>().HasIndex(m => m.ImportJobId);
            modelBuilder.Entity<PracticeTestTemplate>().HasIndex(t => t.ImportJobId);
            modelBuilder.Entity<QuestionBankQuestion>().HasIndex(q => q.TestImportJobId);

            // Section-wise timing. A section's own questions are protected from cascade (Restrict) -- the
            // import rollback removes questions, then sections, then the test, in that order -- and the test
            // -> sections cascade is a single path (no other FK reaches MockTestSections from MockTests).
            modelBuilder.Entity<MockTestSection>()
                .HasOne(s => s.MockTest)
                .WithMany(t => t.Sections)
                .HasForeignKey(s => s.MockTestId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<MockTestSection>().HasIndex(s => new { s.MockTestId, s.SectionOrder });
            modelBuilder.Entity<MockTestQuestion>()
                .HasOne(mq => mq.Section)
                .WithMany()
                .HasForeignKey(mq => mq.SectionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TestImportJob>()
                .HasOne(j => j.CreatedByAdmin)
                .WithMany()
                .HasForeignKey(j => j.CreatedByAdminId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<TestImportJob>().HasIndex(j => j.CreatedAt);
            modelBuilder.Entity<TestImportJob>().Property(j => j.Kind).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<TestImportJob>().Property(j => j.Format).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<TestImportJob>().Property(j => j.Status).HasConversion<string>().HasMaxLength(20);
            // "MY EXAMS" -- nullable FK alongside the pre-existing free-text ExamName (see
            // MockTest.ExamId's own comment in Models/MockTestModels.cs). Restrict, same reasoning
            // as every other student-facing Exam FK in this file.
            modelBuilder.Entity<MockTest>()
                .HasOne(m => m.Exam)
                .WithMany()
                .HasForeignKey(m => m.ExamId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Quiz>().Property(q => q.Status).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<QuizChallenge>().Property(c => c.Status).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<StudentAnswer>().Property(a => a.CorrectOptionSnapshot).HasConversion<string>().HasMaxLength(5);
            modelBuilder.Entity<StudentTestResult>().Property(r => r.TestKind).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<StudentTestResult>().Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<StudentTestResult>().Property(r => r.PracticeDifficulty).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<PracticeTestTemplate>().Property(t => t.Difficulty).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<PracticeTestTemplate>().Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<PracticeTestTemplate>().Property(t => t.NegativeMarkingRatio).HasPrecision(4, 2);
            modelBuilder.Entity<UserXP>().Property(x => x.CurrentLevel).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<Referral>().Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<StudentSyllabusProgress>().Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<CurrentAffair>().Property(c => c.Category).HasConversion<string>().HasMaxLength(30);
            modelBuilder.Entity<TypingTestResult>().Property(t => t.Language).HasConversion<string>().HasMaxLength(10);
            modelBuilder.Entity<ExamCalendarEvent>().Property(e => e.EventType).HasConversion<string>().HasMaxLength(30);
            modelBuilder.Entity<AdminTask>().Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<StudentAnswer>().Property(a => a.SelectedOption).HasConversion<string>().HasMaxLength(5);
            modelBuilder.Entity<Paper>().Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<Paper>().Property(p => p.Language).HasConversion<string>().HasMaxLength(10);
            modelBuilder.Entity<AdminPermissionGrant>().Property(g => g.Permission).HasConversion<string>().HasMaxLength(30);
            modelBuilder.Entity<Notification>().Property(n => n.Type).HasConversion<string>().HasMaxLength(40);
            modelBuilder.Entity<ChatMessage>().Property(m => m.MessageType).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<DirectMessage>().Property(m => m.MessageType).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<ChatReport>().Property(r => r.Status).HasConversion<string>().HasMaxLength(20);

            // ---------- Decimal precision ----------
            modelBuilder.Entity<MockTest>().Property(m => m.NegativeMarkingRatio).HasPrecision(4, 2);
            modelBuilder.Entity<Quiz>().Property(q => q.NegativeMarkingRatio).HasPrecision(4, 2);
            modelBuilder.Entity<StudentTestResult>().Property(r => r.Score).HasPrecision(6, 2);
            // Matches MockTest/Quiz's own precision (4,2) -- this is where their NegativeMarkingRatio
            // gets snapshotted onto the attempt at start time, so it should hold the same range.
            modelBuilder.Entity<StudentTestResult>().Property(r => r.NegativeMarkingRatio).HasPrecision(4, 2);
            modelBuilder.Entity<TypingTestResult>().Property(t => t.WPM).HasPrecision(5, 2);
            modelBuilder.Entity<TypingTestResult>().Property(t => t.Accuracy).HasPrecision(5, 2);

            // ---------- Restrict cascade deletes where it would create multiple cascade paths ----------
            modelBuilder.Entity<QuestionSolution>()
                .HasOne(s => s.SubmittedByUser)
                .WithMany(u => u.QuestionSolutions)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<QuestionSolution>()
                .HasOne(s => s.SubmittedByAdmin)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<QuestionComment>()
                .HasOne(c => c.ParentComment)
                .WithMany()
                .HasForeignKey(c => c.ParentCommentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<QuestionComment>()
                .HasOne(c => c.SubmittedByAdmin)
                .WithMany()
                .HasForeignKey(c => c.SubmittedByAdminId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CommentReport>()
                .HasOne(r => r.Comment)
                .WithMany()
                .HasForeignKey(r => r.CommentId)
                .OnDelete(DeleteBehavior.Cascade); // a deleted comment takes its own reports with it

            modelBuilder.Entity<CommentReport>()
                .HasOne(r => r.ReportedByUser)
                .WithMany()
                .HasForeignKey(r => r.ReportedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MockTestQuestion>()
                .HasOne(mq => mq.Question)
                .WithMany(q => q.MockTestQuestions)
                .HasForeignKey(mq => mq.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            // SCORAM_TESTS: a MockTest paper can mix legacy PYQ and Question Bank questions --
            // same dual-FK reuse pattern as Solutions/Reports/Comments/Votes.
            modelBuilder.Entity<MockTestQuestion>()
                .HasOne(mq => mq.QuestionBankQuestion)
                .WithMany()
                .HasForeignKey(mq => mq.QuestionBankQuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Quizzes (Phase 2, admin-curated Daily Quiz) -- Question Bank only, no legacy-Question
            // FK needed (see QuizQuestion's own comment).
            modelBuilder.Entity<QuizQuestion>()
                .HasOne(qq => qq.QuestionBankQuestion)
                .WithMany()
                .HasForeignKey(qq => qq.QuestionBankQuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Quiz Challenges (Phase 3) -- four separate FKs converging on just two tables (User,
            // StudentTestResult). ALL FOUR need Restrict, not just three of them -- SQL Server
            // refuses to even create the schema if more than one cascade path could reach the same
            // table, and every other FK in this file already defaults to Restrict for exactly this
            // reason, so this isn't a special case, just consistency.
            modelBuilder.Entity<QuizChallenge>()
                .HasOne(c => c.ChallengerUser)
                .WithMany()
                .HasForeignKey(c => c.ChallengerUserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<QuizChallenge>()
                .HasOne(c => c.ChallengedUser)
                .WithMany()
                .HasForeignKey(c => c.ChallengedUserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<QuizChallenge>()
                .HasOne(c => c.SourceAttempt)
                .WithMany()
                .HasForeignKey(c => c.SourceAttemptId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<QuizChallenge>()
                .HasOne(c => c.ChallengedAttempt)
                .WithMany()
                .HasForeignKey(c => c.ChallengedAttemptId)
                .OnDelete(DeleteBehavior.Restrict);
            // Fast "my pending challenges" lookup -- the one query this feature actually needs to be
            // quick, everything else here is low-volume enough not to matter.
            modelBuilder.Entity<QuizChallenge>()
                .HasIndex(c => new { c.ChallengedUserId, c.Status });
            modelBuilder.Entity<QuizChallenge>()
                .HasIndex(c => c.ChallengerUserId);
            modelBuilder.Entity<QuizChallenge>()
                .HasIndex(c => c.BatchId);

            modelBuilder.Entity<StudentAnswer>()
                .HasOne(a => a.Question)
                .WithMany()
                .HasForeignKey(a => a.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentAnswer>()
                .HasOne(a => a.QuestionBankQuestion)
                .WithMany()
                .HasForeignKey(a => a.QuestionBankQuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentTestResult>()
                .HasOne(r => r.MockTest)
                .WithMany(m => m.Results)
                .HasForeignKey(r => r.MockTestId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentTestResult>()
                .HasOne(r => r.PracticeTestTemplate)
                .WithMany()
                .HasForeignKey(r => r.PracticeTestTemplateId)
                .OnDelete(DeleteBehavior.Restrict);

            // Previous Year Paper Practice -- same reasoning as MockTest/PracticeTestTemplate above:
            // an attempt references its Paper but a Paper is never deleted out from under a
            // historical attempt without that being an explicit, deliberate admin action elsewhere.
            modelBuilder.Entity<StudentTestResult>()
                .HasOne(r => r.Paper)
                .WithMany()
                .HasForeignKey(r => r.PaperId)
                .OnDelete(DeleteBehavior.Restrict);

            // Quizzes (Phase 2) -- same reasoning again, for an attempt's link back to its
            // admin-curated Quiz (null for a Phase 1 Weak Topics Quiz attempt).
            modelBuilder.Entity<StudentTestResult>()
                .HasOne(r => r.Quiz)
                .WithMany(q => q.Results)
                .HasForeignKey(r => r.QuizId)
                .OnDelete(DeleteBehavior.Restrict);

            // A student can only have one IN-PROGRESS attempt at a time for a given MockTest (Practice
            // attempts are exempt -- MockTestId is null for those, so this filtered index doesn't apply
            // to them, and re-generating a fresh ad-hoc/template practice attempt any time is fine).
            // This is what makes "resume" well-defined: if a row already exists, resume it instead of
            // silently creating a second one.
            modelBuilder.Entity<StudentTestResult>()
                .HasIndex(r => new { r.UserId, r.MockTestId, r.Status })
                .HasFilter("[MockTestId] IS NOT NULL AND [Status] = 'InProgress'")
                .IsUnique();

            // Same "one in-progress attempt per paper" rule as MockTest above, for Previous Year
            // Paper Practice attempts.
            modelBuilder.Entity<StudentTestResult>()
                .HasIndex(r => new { r.UserId, r.PaperId, r.Status })
                .HasFilter("[PaperId] IS NOT NULL AND [Status] = 'InProgress'")
                .IsUnique();

            // Same rule again for a Quiz (Phase 2) attempt -- a Weak Topics Quiz (Phase 1, QuizId
            // null) is exempt, same as an ad-hoc Practice attempt is exempt from the MockTest index
            // above; regenerating a fresh Weak Topics Quiz any time is fine.
            modelBuilder.Entity<StudentTestResult>()
                .HasIndex(r => new { r.UserId, r.QuizId, r.Status })
                .HasFilter("[QuizId] IS NOT NULL AND [Status] = 'InProgress'")
                .IsUnique();

            modelBuilder.Entity<StudentAnswer>()
                .HasIndex(a => new { a.StudentTestResultId, a.QuestionOrder });

            // ==========================================================================
            // Practice Test templates (SCORAM_TESTS)
            // ==========================================================================

            modelBuilder.Entity<PracticeTestTemplate>()
                .HasOne(t => t.Subject)
                .WithMany()
                .HasForeignKey(t => t.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PracticeTestTemplate>()
                .HasOne(t => t.Topic)
                .WithMany()
                .HasForeignKey(t => t.TopicId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PracticeTestTemplate>()
                .HasOne(t => t.Exam)
                .WithMany()
                .HasForeignKey(t => t.ExamId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PracticeTestTemplate>()
                .HasOne(t => t.CreatedByAdmin)
                .WithMany()
                .HasForeignKey(t => t.CreatedByAdminId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PracticeTestTemplateQuestion>()
                .HasOne(q => q.PracticeTestTemplate)
                .WithMany(t => t.Questions)
                .HasForeignKey(q => q.PracticeTestTemplateId)
                .OnDelete(DeleteBehavior.Cascade); // deleting a template takes its fixed question list with it

            modelBuilder.Entity<PracticeTestTemplateQuestion>()
                .HasOne(q => q.Question)
                .WithMany()
                .HasForeignKey(q => q.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PracticeTestTemplateQuestion>()
                .HasOne(q => q.QuestionBankQuestion)
                .WithMany()
                .HasForeignKey(q => q.QuestionBankQuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Referral>()
                .HasOne(r => r.ReferrerUser)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Referral>()
                .HasOne(r => r.ReferredUser)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            // AdminTask has two FKs to Admin (AssignedToAdmin, AssignedByAdmin). Leaving both as the
            // EF Core default (Cascade) would give SQL Server two cascade paths into the same table,
            // which it rejects at migration time -- so the "assigned by" side is Restrict instead.
            modelBuilder.Entity<AdminTask>()
                .HasOne(t => t.AssignedToAdmin)
                .WithMany(a => a.AssignedTasks)
                .HasForeignKey(t => t.AssignedToAdminId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AdminTask>()
                .HasOne(t => t.AssignedByAdmin)
                .WithMany()
                .HasForeignKey(t => t.AssignedByAdminId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- Paper / permission system ----------
            modelBuilder.Entity<Paper>()
                .HasOne(p => p.Exam)
                .WithMany(e => e.Papers)
                .HasForeignKey(p => p.ExamId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Paper>()
                .HasOne(p => p.CreatedByAdmin)
                .WithMany(a => a.UploadedPapers)
                .HasForeignKey(p => p.CreatedByAdminId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- Audit log ----------
            // No inverse collection on Admin (a growing accountability trail isn't something the rest
            // of the app ever needs to navigate to from an Admin instance) -- WithMany() with no
            // argument gives EF Core a shadow inverse navigation instead of requiring one on the model.
            modelBuilder.Entity<AuditLog>()
                .HasOne(a => a.Admin)
                .WithMany()
                .HasForeignKey(a => a.AdminId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- Bulk import ----------
            modelBuilder.Entity<ImportJob>()
                .HasOne(j => j.Paper)
                .WithMany()
                .HasForeignKey(j => j.PaperId)
                .OnDelete(DeleteBehavior.Cascade); // deleting a paper takes its import history with it

            modelBuilder.Entity<ImportJob>()
                .HasOne(j => j.CreatedByAdmin)
                .WithMany()
                .HasForeignKey(j => j.CreatedByAdminId)
                .OnDelete(DeleteBehavior.Restrict);

            // Restrict, not SetNull: SQL Server rejected SetNull here with "may cause cycles or
            // multiple cascade paths" -- deleting a Paper would cascade to Questions directly AND
            // cascade to ImportJobs, which would then need to SetNull back onto the very Questions
            // rows already being deleted by the first path. Restrict breaks that ambiguity. Safe in
            // practice because the app never deletes an ImportJob row directly (Rollback deletes the
            // Questions it created and just updates the ImportJob's Status to RolledBack) -- so this
            // constraint's NO ACTION is never actually exercised in normal use.
            modelBuilder.Entity<Question>()
                .HasOne(q => q.ImportJob)
                .WithMany()
                .HasForeignKey(q => q.ImportJobId)
                .OnDelete(DeleteBehavior.Restrict);

            // Non-unique -- fast lookups for the duplicate-paper check and the "Uploaded Papers" list.
            // PaperCode/Tier/ExamDate/Shift/PaperLabel aren't part of this index because the exact-match
            // duplicate check (which does include all of them) is application-level, not a DB
            // constraint -- see PapersController.Create.
            modelBuilder.Entity<Paper>()
                .HasIndex(p => new { p.ExamId, p.Year, p.Language });

            // Deleting a Paper deletes every Question under it -- this is exactly what "Delete Paper"
            // (to allow a fresh re-upload) means. Legacy Questions with PaperId = null are unaffected.
            modelBuilder.Entity<Question>()
                .HasOne(q => q.Paper)
                .WithMany(p => p.Questions)
                .HasForeignKey(q => q.PaperId)
                .OnDelete(DeleteBehavior.Cascade);

            // Catches accidental double-entry of the same Q.No within one paper. SQL Server allows
            // multiple NULLs through a composite unique index, so legacy rows with PaperId = null
            // (created before Paper existed) are unaffected by this constraint.
            modelBuilder.Entity<Question>()
                .HasIndex(q => new { q.PaperId, q.QuestionNumber })
                .IsUnique();

            // ---------- Previous Year Paper Practice ----------
            modelBuilder.Entity<Paper>().Property(p => p.NegativeMarkingRatio).HasPrecision(5, 2);

            modelBuilder.Entity<PaperQuestionBankLink>()
                .HasOne(l => l.Paper)
                .WithMany(p => p.QuestionBankLinks)
                .HasForeignKey(l => l.PaperId)
                .OnDelete(DeleteBehavior.Cascade); // deleting a Paper takes its QB mappings with it, same as its own Questions

            modelBuilder.Entity<PaperQuestionBankLink>()
                .HasOne(l => l.QuestionBankQuestion)
                .WithMany()
                .HasForeignKey(l => l.QuestionBankQuestionId)
                .OnDelete(DeleteBehavior.Restrict); // never cascade-delete a live Question Bank question because a paper referenced it

            modelBuilder.Entity<PaperQuestionBankLink>()
                .HasOne(l => l.LinkedByAdmin)
                .WithMany()
                .HasForeignKey(l => l.LinkedByAdminId)
                .OnDelete(DeleteBehavior.Restrict);

            // Same double-entry protection as Question's own (PaperId, QuestionNumber) index above,
            // for the Question-Bank side of a paper's question list.
            modelBuilder.Entity<PaperQuestionBankLink>()
                .HasIndex(l => new { l.PaperId, l.QuestionNumber })
                .IsUnique();

            // Prevents mapping the same Question Bank question into the same paper twice (spec
            // section 15, "Duplicacy Prevention").
            modelBuilder.Entity<PaperQuestionBankLink>()
                .HasIndex(l => new { l.PaperId, l.QuestionBankQuestionId })
                .IsUnique();

            // ---------- Shared Stimulus / Paper Instructions ----------
            // Delete rules: a stimulus can never be hard-deleted while referenced (Restrict) --
            // admins archive instead. Links die with the question / paper-link they belong to
            // (they are only a relationship, never content), so existing Question / Paper /
            // QuestionBank delete flows keep working unchanged. Nothing cascades UP to Paper,
            // Question or SharedStimulus.
            modelBuilder.Entity<SharedStimulus>(e =>
            {
                e.Property(s => s.BusinessId).HasMaxLength(30);
                e.HasIndex(s => s.BusinessId).IsUnique().HasFilter("[BusinessId] IS NOT NULL").HasDatabaseName("UX_SharedStimuli_BusinessId");
                e.HasIndex(s => s.Status);
                e.HasOne(s => s.CreatedByAdmin).WithMany().HasForeignKey(s => s.CreatedByAdminId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(s => s.UpdatedByAdmin).WithMany().HasForeignKey(s => s.UpdatedByAdminId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<PaperQuestionStimulus>(e =>
            {
                e.ToTable(t => t.HasCheckConstraint("CK_PaperQuestionStimuli_ExactlyOneTarget",
                    "([QuestionId] IS NOT NULL AND [PaperQuestionBankLinkId] IS NULL) OR ([QuestionId] IS NULL AND [PaperQuestionBankLinkId] IS NOT NULL)"));
                e.HasOne(x => x.SharedStimulus).WithMany(s => s.Links).HasForeignKey(x => x.SharedStimulusId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Question).WithMany().HasForeignKey(x => x.QuestionId).OnDelete(DeleteBehavior.Cascade);
                // Restrict (not Cascade): Paper -> Question -> Link-row and Paper -> QB-link -> Link-row would be
                // two cascade paths into this table, which SQL Server rejects (error 1785). The rows are
                // removed instead by RemoveStimulusLinksOfDeletedEntitiesAsync in SaveChangesAsync, in the
                // same save/transaction, so every existing unmap / paper-delete flow keeps working.
                e.HasOne(x => x.PaperQuestionBankLink).WithMany().HasForeignKey(x => x.PaperQuestionBankLinkId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.CreatedByAdmin).WithMany().HasForeignKey(x => x.CreatedByAdminId).OnDelete(DeleteBehavior.Restrict);
                // No duplicate Q -> STM relationship, on either side of a paper's question list.
                e.HasIndex(x => new { x.QuestionId, x.SharedStimulusId }).IsUnique().HasFilter("[QuestionId] IS NOT NULL").HasDatabaseName("UX_PaperQuestionStimuli_Question_Stimulus");
                e.HasIndex(x => new { x.PaperQuestionBankLinkId, x.SharedStimulusId }).IsUnique().HasFilter("[PaperQuestionBankLinkId] IS NOT NULL").HasDatabaseName("UX_PaperQuestionStimuli_Link_Stimulus");
                e.HasIndex(x => x.SharedStimulusId);
            });

            modelBuilder.Entity<PaperInstruction>(e =>
            {
                e.HasOne(i => i.Paper).WithMany().HasForeignKey(i => i.PaperId).OnDelete(DeleteBehavior.Cascade); // instructions belong to the paper only
                e.HasOne(i => i.CreatedByAdmin).WithMany().HasForeignKey(i => i.CreatedByAdminId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(i => i.UpdatedByAdmin).WithMany().HasForeignKey(i => i.UpdatedByAdminId).OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(i => new { i.PaperId, i.DisplayOrder });
            });

            modelBuilder.Entity<AdminPermissionGrant>()
                .HasOne(g => g.Admin)
                .WithMany(a => a.PermissionGrants)
                .HasForeignKey(g => g.AdminId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AdminPermissionGrant>()
                .HasIndex(g => new { g.AdminId, g.Permission })
                .IsUnique();

            // ---------- Group Chat ----------
            modelBuilder.Entity<ChatRoom>()
                .HasOne(r => r.Exam)
                .WithMany()
                .HasForeignKey(r => r.ExamId)
                .OnDelete(DeleteBehavior.Restrict);

            // One room per exam -- this is what ExamsController.Create's auto-create check relies on.
            // Filtered so it only applies to Exam-linked rooms; many standalone rooms (ExamId == null,
            // e.g. "Daily Doubt Room") can coexist without tripping this constraint.
            modelBuilder.Entity<ChatRoom>()
                .HasIndex(r => r.ExamId)
                .IsUnique()
                .HasFilter("[ExamId] IS NOT NULL");

            modelBuilder.Entity<ChatMessage>()
                .HasOne(m => m.SharedQuestionBankQuestion)
                .WithMany()
                .HasForeignKey(m => m.SharedQuestionBankQuestionId)
                .OnDelete(DeleteBehavior.SetNull); // a shared message survives the source question being deleted later

            modelBuilder.Entity<ChatRoomMembership>()
                .HasOne(m => m.ChatRoom)
                .WithMany(r => r.Memberships)
                .HasForeignKey(m => m.ChatRoomId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChatRoomMembership>()
                .HasOne(m => m.User)
                .WithMany()
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChatRoomMembership>()
                .HasOne(m => m.BannedByAdmin)
                .WithMany()
                .HasForeignKey(m => m.BannedByAdminId)
                .OnDelete(DeleteBehavior.Restrict);

            // A user has at most one membership row per room -- re-joining just flips IsBanned back to
            // false on the same row rather than creating a duplicate.
            modelBuilder.Entity<ChatRoomMembership>()
                .HasIndex(m => new { m.ChatRoomId, m.UserId })
                .IsUnique();

            modelBuilder.Entity<ChatMessage>()
                .HasOne(m => m.ChatRoom)
                .WithMany(r => r.Messages)
                .HasForeignKey(m => m.ChatRoomId)
                .OnDelete(DeleteBehavior.Cascade);

            // WithMany(u => u.ChatMessages), NOT WithMany(): User.ChatMessages exists, and leaving it out of this
            // mapping made EF treat it as a SECOND, convention-discovered relationship with a shadow foreign key
            // (ChatMessages.UserId1 + its index + FK, always NULL, written on every chat insert, and logged as
            // "ChatMessage.UserId1 was created in shadow state" at every start-up). See the migration
            // FixChatMessageUserRelationship.
            modelBuilder.Entity<ChatMessage>()
                .HasOne(m => m.User)
                .WithMany(u => u.ChatMessages)
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Serves the two chat-history access paths: the room's newest page (ORDER BY SentAt DESC, Id DESC
            // TAKE n, optionally SentAt < @before -- ChatController.GetMessages) and each room's newest
            // non-deleted message for the room list (ChatController.ListRooms). Id is the final key column so the
            // tiebreaker in GetMessages' ORDER BY is also satisfied by index order. See AddChatMessagesRoomSentAtIndex.
            modelBuilder.Entity<ChatMessage>()
                .HasIndex(m => new { m.ChatRoomId, m.SentAt, m.Id })
                .IsDescending(false, true, true);

            modelBuilder.Entity<ChatMessage>()
                .HasOne(m => m.SenderAdmin)
                .WithMany()
                .HasForeignKey(m => m.SenderAdminId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ChatMessage>()
                .HasOne(m => m.Poll)
                .WithMany()
                .HasForeignKey(m => m.PollId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ChatMessageMention>()
                .HasOne(m => m.ChatMessage)
                .WithMany(msg => msg.Mentions)
                .HasForeignKey(m => m.ChatMessageId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChatMessageMention>()
                .HasOne(m => m.MentionedUser)
                .WithMany()
                .HasForeignKey(m => m.MentionedUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Fast "give me my unread mentions" lookups.
            modelBuilder.Entity<ChatMessageMention>()
                .HasIndex(m => new { m.MentionedUserId, m.IsRead });

            modelBuilder.Entity<ChatReport>()
                .HasOne(r => r.ChatMessage)
                .WithMany(msg => msg.Reports)
                .HasForeignKey(r => r.ChatMessageId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ChatReport>()
                .HasOne(r => r.ReportedByUser)
                .WithMany()
                .HasForeignKey(r => r.ReportedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ChatReport>()
                .HasOne(r => r.ResolvedByAdmin)
                .WithMany()
                .HasForeignKey(r => r.ResolvedByAdminId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ChatPoll>()
                .HasOne(p => p.ChatRoom)
                .WithMany(r => r.Polls)
                .HasForeignKey(p => p.ChatRoomId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChatPoll>()
                .HasOne(p => p.CreatedByAdmin)
                .WithMany()
                .HasForeignKey(p => p.CreatedByAdminId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ChatPollOption>()
                .HasOne(o => o.ChatPoll)
                .WithMany(p => p.Options)
                .HasForeignKey(o => o.ChatPollId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChatPollVote>()
                .HasOne(v => v.ChatPollOption)
                .WithMany(o => o.Votes)
                .HasForeignKey(v => v.ChatPollOptionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChatPollVote>()
                .HasOne(v => v.User)
                .WithMany()
                .HasForeignKey(v => v.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Prevents voting the same option twice; "single choice" vs "multiple choice" (whether a
            // user can vote on >1 *different* options of the same poll) is enforced in application code.
            modelBuilder.Entity<ChatPollVote>()
                .HasIndex(v => new { v.ChatPollOptionId, v.UserId })
                .IsUnique();

            // Both FKs point at the same Users table -- Restrict (not Cascade) on both to avoid SQL
            // Server's multiple-cascade-paths error, same reasoning as ChatMessage.User below.
            modelBuilder.Entity<DirectConversation>()
                .HasOne(c => c.UserA)
                .WithMany()
                .HasForeignKey(c => c.UserAId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DirectConversation>()
                .HasOne(c => c.UserB)
                .WithMany()
                .HasForeignKey(c => c.UserBId)
                .OnDelete(DeleteBehavior.Restrict);

            // UserAId is always the smaller Guid (see DirectMessagesController) so a given pair of
            // users can only ever have one conversation row, regardless of who messaged first.
            modelBuilder.Entity<DirectConversation>()
                .HasIndex(c => new { c.UserAId, c.UserBId })
                .IsUnique();

            // Fast "give me my conversations sorted by most recent" lookups.
            modelBuilder.Entity<DirectConversation>()
                .HasIndex(c => c.LastMessageAt);

            modelBuilder.Entity<DirectMessage>()
                .HasOne(m => m.Conversation)
                .WithMany(c => c.Messages)
                .HasForeignKey(m => m.ConversationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DirectMessage>()
                .HasOne(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DirectMessage>()
                .HasOne(m => m.SharedQuestionBankQuestion)
                .WithMany()
                .HasForeignKey(m => m.SharedQuestionBankQuestionId)
                .OnDelete(DeleteBehavior.SetNull);

            // Fast "give me this conversation's messages, newest first" pagination.
            modelBuilder.Entity<DirectMessage>()
                .HasIndex(m => new { m.ConversationId, m.SentAt });

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Fast "give me this user's notifications, newest first" + fast unread-count lookups.
            modelBuilder.Entity<Notification>()
                .HasIndex(n => new { n.UserId, n.CreatedAt });
            modelBuilder.Entity<Notification>()
                .HasIndex(n => new { n.UserId, n.IsRead });

            modelBuilder.Entity<Notification>().Property(n => n.EntityType).HasMaxLength(50);
            modelBuilder.Entity<Notification>().Property(n => n.EntityId).HasMaxLength(64);
            modelBuilder.Entity<Notification>().Property(n => n.DedupKey).HasMaxLength(150);

            // Idempotency: one notification per (user, logical event). Filtered so the many rows with
            // no DedupKey (chat messages) are unaffected.
            modelBuilder.Entity<Notification>()
                .HasIndex(n => new { n.UserId, n.DedupKey })
                .IsUnique()
                .HasFilter("[DedupKey] IS NOT NULL");

            // ---------------- STUDY PARTNER ----------------
            // Several FKs from one table to Users: SQL Server rejects multiple CASCADE paths, and users
            // are deactivated (IsActive), never hard-deleted, so every FK here is NoAction.
            modelBuilder.Entity<StudyPartnerRequest>(e =>
            {
                e.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
                e.HasOne(r => r.Sender).WithMany().HasForeignKey(r => r.SenderUserId).OnDelete(DeleteBehavior.NoAction);
                e.HasOne(r => r.Receiver).WithMany().HasForeignKey(r => r.ReceiverUserId).OnDelete(DeleteBehavior.NoAction);
                // At most ONE pending request per direction; the reverse direction is guarded in code.
                e.HasIndex(r => new { r.SenderUserId, r.ReceiverUserId }).IsUnique().HasFilter("[Status] = 'Pending'");
                e.HasIndex(r => new { r.ReceiverUserId, r.Status });
                e.ToTable(t => t.HasCheckConstraint("CK_StudyPartnerRequests_NotSelf", "[SenderUserId] <> [ReceiverUserId]"));
            });

            modelBuilder.Entity<StudyPartnership>(e =>
            {
                e.HasOne(p => p.UserA).WithMany().HasForeignKey(p => p.UserAId).OnDelete(DeleteBehavior.NoAction);
                e.HasOne(p => p.UserB).WithMany().HasForeignKey(p => p.UserBId).OnDelete(DeleteBehavior.NoAction);
                // One row per pair (code stores them canonically ordered) -- no A-B / B-A duplicates.
                e.HasIndex(p => new { p.UserAId, p.UserBId }).IsUnique();
                e.HasIndex(p => p.UserBId);
                e.ToTable(t => t.HasCheckConstraint("CK_StudyPartnerships_NotSelf", "[UserAId] <> [UserBId]"));
            });

            modelBuilder.Entity<UserBlock>(e =>
            {
                e.HasOne(b => b.Blocker).WithMany().HasForeignKey(b => b.BlockerUserId).OnDelete(DeleteBehavior.NoAction);
                e.HasOne(b => b.Blocked).WithMany().HasForeignKey(b => b.BlockedUserId).OnDelete(DeleteBehavior.NoAction);
                e.HasIndex(b => new { b.BlockerUserId, b.BlockedUserId }).IsUnique();
                e.HasIndex(b => b.BlockedUserId);
                e.ToTable(t => t.HasCheckConstraint("CK_UserBlocks_NotSelf", "[BlockerUserId] <> [BlockedUserId]"));
            });

            modelBuilder.Entity<UserPrivacySettings>(e =>
            {
                e.HasOne(p => p.User).WithOne().HasForeignKey<UserPrivacySettings>(p => p.UserId).OnDelete(DeleteBehavior.Cascade);
                e.Property(p => p.ProfileVisibility).HasConversion<string>().HasMaxLength(20);
                e.Property(p => p.ProgressVisibility).HasConversion<string>().HasMaxLength(20);
                e.Property(p => p.ActivityVisibility).HasConversion<string>().HasMaxLength(20);
            });

            modelBuilder.Entity<StudyPartnerChallenge>(e =>
            {
                e.Property(c => c.Type).HasConversion<string>().HasMaxLength(20);
                e.Property(c => c.Status).HasConversion<string>().HasMaxLength(20);
                e.Property(c => c.CreatorResult).HasPrecision(10, 2);
                e.Property(c => c.PartnerResult).HasPrecision(10, 2);
                e.HasOne(c => c.Creator).WithMany().HasForeignKey(c => c.CreatorUserId).OnDelete(DeleteBehavior.NoAction);
                e.HasOne(c => c.Partner).WithMany().HasForeignKey(c => c.PartnerUserId).OnDelete(DeleteBehavior.NoAction);
                e.HasOne(c => c.Exam).WithMany().HasForeignKey(c => c.ExamId).OnDelete(DeleteBehavior.NoAction);
                e.HasIndex(c => new { c.CreatorUserId, c.Status });
                e.HasIndex(c => new { c.PartnerUserId, c.Status });
                e.ToTable(t => t.HasCheckConstraint("CK_StudyPartnerChallenges_NotSelf", "[CreatorUserId] <> [PartnerUserId]"));
            });

            modelBuilder.Entity<DeviceToken>().Property(d => d.Token).HasMaxLength(450);
            modelBuilder.Entity<DeviceToken>().Property(d => d.Platform).HasMaxLength(20);
            modelBuilder.Entity<DeviceToken>().Property(d => d.AppVersion).HasMaxLength(30);

            // One row per FCM token, ever -- RegisterDevice re-points it to whichever account is now
            // signed in on that device (account switch) instead of accumulating duplicates.
            modelBuilder.Entity<DeviceToken>()
                .HasIndex(d => d.Token)
                .IsUnique();
            modelBuilder.Entity<DeviceToken>()
                .HasIndex(d => new { d.UserId, d.IsActive });

            modelBuilder.Entity<PushSubscription>()
                .HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // A given browser endpoint should only ever be stored once -- re-subscribing (e.g. after
            // clearing site data) just updates the existing row instead of accumulating duplicates.
            modelBuilder.Entity<PushSubscription>()
                .HasIndex(p => p.Endpoint)
                .IsUnique();

            modelBuilder.Entity<BannedWord>()
                .HasOne(w => w.AddedByAdmin)
                .WithMany()
                .HasForeignKey(w => w.AddedByAdminId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BannedWord>()
                .HasIndex(w => w.Word)
                .IsUnique();

            // ---------- Refresh tokens ----------
            // TokenHash uniquely identifies a token for lookup during refresh; the composite index
            // supports "revoke every session for this principal" (password change, deactivation,
            // logout-everywhere) without a table scan.
            modelBuilder.Entity<RefreshToken>()
                .HasIndex(t => t.TokenHash)
                .IsUnique();

            modelBuilder.Entity<RefreshToken>()
                .HasIndex(t => new { t.PrincipalId, t.IsAdmin });

            // ---------- Performance indexes (security/scalability audit) ----------
            // Added against confirmed, measured 25-48s responses / SQL timeouts on these exact
            // endpoints -- not speculative. See Migrations/20260916020000_AddPerformanceIndexes.cs
            // for the full reasoning per index; summarized here:

            // /api/questions (QuestionsController.Search) -- every one of these is an optional
            // equality filter or the default sort column, all previously unindexed.
            modelBuilder.Entity<Question>().HasIndex(q => q.Subject);
            modelBuilder.Entity<Question>().HasIndex(q => q.Topic);
            modelBuilder.Entity<Question>().HasIndex(q => q.Year);
            modelBuilder.Entity<Question>().HasIndex(q => q.DifficultyLevel);
            modelBuilder.Entity<Question>().HasIndex(q => q.ExamName);
            modelBuilder.Entity<Question>().HasIndex(q => q.CreatedAt);

            // Used in EXISTS-style correlated subqueries in QuestionBankController.VisibleQuestions()
            // (run once per QuestionBankQuestion row) and ExamsController's bank-count aggregate --
            // this was an unindexed column driving a per-row table scan in the first case, the single
            // most likely cause of /api/question-bank/search's measured timeouts.
            modelBuilder.Entity<Question>().HasIndex(q => q.MirroredToQuestionBankQuestionId);

            // /api/question-bank/search's base "visible questions" filter is always IsActive == true,
            // and the default sort is always CreatedAt descending -- composite index serves both
            // together rather than needing two separate lookups reconciled in memory.
            modelBuilder.Entity<QuestionBankQuestion>().HasIndex(x => new { x.IsActive, x.CreatedAt });
            modelBuilder.Entity<QuestionBankQuestion>().HasIndex(x => x.Language);

            // NOTE: no new index added for QuestionBankExamMapping's ExamId/Year filters -- both
            // already have their own individual index plus a composite unique index
            // (QuestionBankQuestionId, ExamId, Year), confirmed by reading that entity's existing
            // config. A further (ExamId, Year) index would be redundant write overhead for no real
            // read benefit.

            // /api/admin/papers/pending -- filters on Status alone.
            modelBuilder.Entity<Paper>().HasIndex(p => p.Status);

            // /api/admin/solutions/pending -- filters on IsApproved, sorts by CreatedAt. Composite
            // because this table only grows (approved solutions are never deleted), so an
            // IsApproved-only index would keep getting less selective over time as the approved
            // majority grows relative to the always-small pending minority.
            modelBuilder.Entity<QuestionSolution>().HasIndex(s => new { s.IsApproved, s.CreatedAt });

            // ---------- Seed a few default badges & chat rooms so the app is usable immediately ----------
            // NOTE: HasData requires fixed, hardcoded key values (not Guid.NewGuid()) so that EF can compute
            // a stable migration diff -- these are arbitrary fixed GUIDs, not meaningful data.
            modelBuilder.Entity<Badge>().HasData(
                new Badge { Id = Guid.Parse("8f14e45f-ceea-467e-add1-000000000001"), Name = "10-Second Trick Master", Description = "Submitted a verified shortcut solution", CriteriaDescription = "1 verified shortcut solution" },
                new Badge { Id = Guid.Parse("8f14e45f-ceea-467e-add1-000000000002"), Name = "Top Contributor", Description = "Highly upvoted community solutions", CriteriaDescription = "50+ upvotes across solutions" },
                new Badge { Id = Guid.Parse("8f14e45f-ceea-467e-add1-000000000003"), Name = "100 Day Warrior", Description = "Maintained a 100 day streak", CriteriaDescription = "100 day streak" },
                new Badge { Id = Guid.Parse("8f14e45f-ceea-467e-add1-000000000004"), Name = "Verified Solver", Description = "Solution marked verified by admin", CriteriaDescription = "1 admin-verified solution" }
            );

            // ---------- First Super Admin is no longer seeded here ----------
            // There's no public admin self-registration by design (SRS: only a Super Admin creates
            // other admins), so *some* bootstrap path is still needed on a brand-new database. That
            // used to be a HasData row with a fixed, documented default password -- which meant the
            // same known credential shipped in source control and the README for every deployment.
            // It's now handled at startup instead: see SuperAdminBootstrapService, which creates the
            // first SuperAdmin from the SUPERADMIN_EMAIL/SUPERADMIN_PASSWORD environment variables
            // (only when no SuperAdmin exists yet) and forces a password change on first login via
            // Admin.MustChangePassword. Migration 20260916000000_RemoveDefaultSuperAdminSeed handles
            // any database that already has the old seeded row.

            // Chat rooms are now created automatically per-Exam (see ExamsController.Create and the
            // admin "sync rooms" endpoint for backfilling exams that predate this feature) rather than
            // seeded as fixed placeholder rooms here.

            // ==========================================================================
            // Question Bank (SCORAM_QUESTION_BANK)
            // ==========================================================================

            modelBuilder.Entity<QuestionBankQuestion>().Property(q => q.CorrectOption).HasConversion<string>().HasMaxLength(5);
            // Nullable, unlike Paper.Language above -- see the model's own comment on why (older
            // rows predate this column). Same HasMaxLength(10) as Paper.Language for consistency.
            modelBuilder.Entity<QuestionBankQuestion>().Property(q => q.Language).HasConversion<string>().HasMaxLength(10);
            modelBuilder.Entity<QuestionBankImportJob>().Property(j => j.Format).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<QuestionBankImportJob>().Property(j => j.Status).HasConversion<string>().HasMaxLength(20);

            // A Subject name is unique among ACTIVE subjects only (partial/filtered index) -- a
            // retired ("deactivated") subject's name doesn't permanently block reusing that name.
            // Topic uniqueness is scoped to its Subject (two different subjects can each have a
            // "Basics" topic) via a composite index instead.
            modelBuilder.Entity<QuestionBankSubject>()
                .HasIndex(s => s.Name)
                .IsUnique();

            modelBuilder.Entity<QuestionBankTopic>()
                .HasIndex(t => new { t.SubjectId, t.Name })
                .IsUnique();

            modelBuilder.Entity<QuestionBankTopic>()
                .HasOne(t => t.Subject)
                .WithMany(s => s.Topics)
                .HasForeignKey(t => t.SubjectId)
                .OnDelete(DeleteBehavior.Restrict); // don't let a Subject delete silently orphan/cascade its Topics

            modelBuilder.Entity<QuestionBankQuestion>()
                .HasOne(q => q.Subject)
                .WithMany(s => s.Questions)
                .HasForeignKey(q => q.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<QuestionBankQuestion>()
                .HasOne(q => q.Topic)
                .WithMany(t => t.Questions)
                .HasForeignKey(q => q.TopicId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<QuestionBankQuestion>()
                .HasOne(q => q.CreatedByAdmin)
                .WithMany()
                .HasForeignKey(q => q.CreatedByAdminId)
                .OnDelete(DeleteBehavior.Restrict);

            // Mirrors Question.ImportJobId's Restrict rationale in the Bulk Import section below --
            // avoids SQL Server's "multiple cascade paths" rejection.
            modelBuilder.Entity<QuestionBankQuestion>()
                .HasOne(q => q.ImportJob)
                .WithMany()
                .HasForeignKey(q => q.ImportJobId)
                .OnDelete(DeleteBehavior.Restrict);

            // Non-unique -- powers both the server-side search (LIKE/full-text on this column) and
            // the duplicate-detection check in QuestionBankImportService. A true UNIQUE index isn't
            // used here because normalization is app-level (see NormalizeForDuplicateCheck), not a
            // DB-level guarantee.
            modelBuilder.Entity<QuestionBankQuestion>()
                .HasIndex(q => q.NormalizedQuestionText);

            modelBuilder.Entity<QuestionBankQuestion>()
                .HasIndex(q => new { q.SubjectId, q.TopicId });

            modelBuilder.Entity<QuestionBankExamMapping>()
                .HasOne(m => m.QuestionBankQuestion)
                .WithMany(q => q.ExamMappings)
                .HasForeignKey(m => m.QuestionBankQuestionId)
                .OnDelete(DeleteBehavior.Cascade); // deleting a question takes its exam/year tags with it

            modelBuilder.Entity<QuestionBankExamMapping>()
                .HasOne(m => m.Exam)
                .WithMany()
                .HasForeignKey(m => m.ExamId)
                .OnDelete(DeleteBehavior.Restrict);

            // Restrict, same rationale as Question.ImportJobId/QuestionBankQuestion.ImportJobId just
            // above -- and doubly necessary here, since this mapping already has a Cascade path in
            // from QuestionBankQuestion; a second Cascade path in from ImportJob would be exactly the
            // "multiple cascade paths" conflict those two comments describe. Never actually exercised
            // in normal use (a QuestionBankImportJob row is never deleted -- rollback only flips its
            // Status to RolledBack), so Restrict here is a formality, not a real constraint on usage.
            modelBuilder.Entity<QuestionBankExamMapping>()
                .HasOne(m => m.ImportJob)
                .WithMany()
                .HasForeignKey(m => m.ImportJobId)
                .OnDelete(DeleteBehavior.Restrict);

            // The same question can't be tagged against the same Exam+Year twice (section 6:
            // "one logical question with multiple exam/year mappings", not repeated ones).
            modelBuilder.Entity<QuestionBankExamMapping>()
                .HasIndex(m => new { m.QuestionBankQuestionId, m.ExamId, m.Year })
                .IsUnique();

            // Fast "which years/exams exist at all" lookups for the filter-dropdown endpoints.
            modelBuilder.Entity<QuestionBankExamMapping>()
                .HasIndex(m => m.ExamId);
            modelBuilder.Entity<QuestionBankExamMapping>()
                .HasIndex(m => m.Year);

            // ---- Exam-wise Subject & Topic taxonomy (Models/ExamTaxonomyModels.cs) ----
            // Every FK is Restrict: nothing here may cascade-delete content, and Restrict everywhere also
            // sidesteps SQL Server's "multiple cascade paths" rejection. The one Cascade is a question's own
            // classification rows going away with the question (same as its exam mappings).
            modelBuilder.Entity<ExamSubject>(e =>
            {
                e.HasOne(x => x.Exam).WithMany().HasForeignKey(x => x.ExamId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.BaseSubject).WithMany().HasForeignKey(x => x.BaseSubjectId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.CreatedByAdmin).WithMany().HasForeignKey(x => x.CreatedByAdminId).OnDelete(DeleteBehavior.Restrict);
                // A name is unique among ACTIVE subjects of one exam (an archived one doesn't block reuse).
                e.HasIndex(x => new { x.ExamId, x.Name }).IsUnique().HasFilter("[IsActive] = 1")
                    .HasDatabaseName("UX_ExamSubjects_Exam_Name_Active");
                // One exam subject per (exam, global subject) lineage link.
                e.HasIndex(x => new { x.ExamId, x.BaseSubjectId }).IsUnique().HasFilter("[BaseSubjectId] IS NOT NULL")
                    .HasDatabaseName("UX_ExamSubjects_Exam_Base");
                e.HasIndex(x => x.BaseSubjectId);
                e.HasIndex(x => x.CreatedByAdminId);
            });

            modelBuilder.Entity<ExamTopic>(e =>
            {
                e.HasOne(x => x.ExamSubject).WithMany(s => s.Topics).HasForeignKey(x => x.ExamSubjectId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.BaseTopic).WithMany().HasForeignKey(x => x.BaseTopicId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.CreatedByAdmin).WithMany().HasForeignKey(x => x.CreatedByAdminId).OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(x => new { x.ExamSubjectId, x.Name }).IsUnique().HasFilter("[IsActive] = 1")
                    .HasDatabaseName("UX_ExamTopics_Subject_Name_Active");
                e.HasIndex(x => x.BaseTopicId);
                e.HasIndex(x => x.CreatedByAdminId);
            });

            modelBuilder.Entity<QuestionBankExamClassification>(e =>
            {
                e.HasOne(x => x.QuestionBankQuestion).WithMany().HasForeignKey(x => x.QuestionBankQuestionId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Exam).WithMany().HasForeignKey(x => x.ExamId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.ExamSubject).WithMany().HasForeignKey(x => x.ExamSubjectId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.ExamTopic).WithMany().HasForeignKey(x => x.ExamTopicId).OnDelete(DeleteBehavior.Restrict);
                // The same question has at most ONE classification per exam.
                e.HasIndex(x => new { x.QuestionBankQuestionId, x.ExamId }).IsUnique()
                    .HasDatabaseName("UX_QBExamClassifications_Question_Exam");
                e.HasIndex(x => new { x.ExamId, x.ExamSubjectId });
                e.HasIndex(x => x.ExamSubjectId);
                e.HasIndex(x => x.ExamTopicId);
            });

            modelBuilder.Entity<QuestionBankImportJob>()
                .HasOne(j => j.CreatedByAdmin)
                .WithMany()
                .HasForeignKey(j => j.CreatedByAdminId)
                .OnDelete(DeleteBehavior.Restrict);

            // QuestionSolution / QuestionReport: both QuestionId and QuestionBankQuestionId are now
            // nullable (see QuestionModels.cs) so the same table serves either question type.
            // QuestionId keeps its original Cascade behavior (it was convention-based Cascade before
            // this feature -- deleting a legacy Question already relied on that to also remove its
            // Solutions/Reports; changing it to Restrict here would break that existing delete flow).
            // QuestionBankQuestionId gets the same Cascade for the same reason on the new entity. This
            // is safe from SQL Server's "multiple cascade paths" rejection because Question and
            // QuestionBankQuestion are two unrelated parent tables with no path between them -- that
            // restriction only bites when the SAME parent table reaches a child through more than one
            // route (see AdminTask's two Admin FKs above), which isn't the case here.
            modelBuilder.Entity<QuestionSolution>()
                .HasOne(s => s.Question)
                .WithMany(q => q.Solutions)
                .HasForeignKey(s => s.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<QuestionSolution>()
                .HasOne(s => s.QuestionBankQuestion)
                .WithMany(q => q.Solutions)
                .HasForeignKey(s => s.QuestionBankQuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<QuestionReport>()
                .HasOne(r => r.Question)
                .WithMany(q => q.Reports)
                .HasForeignKey(r => r.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<QuestionReport>()
                .HasOne(r => r.QuestionBankQuestion)
                .WithMany(q => q.Reports)
                .HasForeignKey(r => r.QuestionBankQuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            // ==========================================================================
            // Comments / Discussion threads on Question Bank questions, and per-user voting
            // ==========================================================================

            // QuestionComment: same dual-nullable-FK reuse as Solutions/Reports above, so one comment
            // thread implementation serves both the legacy Question and QuestionBankQuestion.
            modelBuilder.Entity<QuestionComment>()
                .HasOne(c => c.Question)
                .WithMany(q => q.Comments)
                .HasForeignKey(c => c.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<QuestionComment>()
                .HasOne(c => c.QuestionBankQuestion)
                .WithMany(q => q.Comments)
                .HasForeignKey(c => c.QuestionBankQuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            // CommentVote -- one row per (user, comment). Restrict on Comment (not Cascade): a
            // comment's own delete path already collects and removes its votes explicitly wherever
            // needed (see DiscussionsController.RemoveReportedComment's subtree removal), so this
            // avoids a second, implicit cascade route into the same table alongside that.
            modelBuilder.Entity<CommentVote>()
                .HasOne(v => v.Comment)
                .WithMany()
                .HasForeignKey(v => v.CommentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CommentVote>()
                .HasOne(v => v.User)
                .WithMany()
                .HasForeignKey(v => v.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CommentVote>()
                .HasIndex(v => new { v.UserId, v.CommentId })
                .IsUnique();

            // QuestionVote -- Like/Dislike on the question itself (distinct from a CommentVote on one
            // reply within its discussion thread). Same dual-nullable-FK pattern; a filtered unique
            // index per FK since exactly one of QuestionId/QuestionBankQuestionId is ever set (a plain
            // unique index on both columns together wouldn't stop two votes that both leave the OTHER
            // column null from colliding as "equal").
            modelBuilder.Entity<QuestionVote>()
                .HasOne(v => v.Question)
                .WithMany(q => q.Votes)
                .HasForeignKey(v => v.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<QuestionVote>()
                .HasOne(v => v.QuestionBankQuestion)
                .WithMany(q => q.Votes)
                .HasForeignKey(v => v.QuestionBankQuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<QuestionVote>()
                .HasOne(v => v.User)
                .WithMany()
                .HasForeignKey(v => v.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<QuestionVote>()
                .HasIndex(v => new { v.UserId, v.QuestionId })
                .IsUnique()
                .HasFilter("[QuestionId] IS NOT NULL");

            modelBuilder.Entity<QuestionVote>()
                .HasIndex(v => new { v.UserId, v.QuestionBankQuestionId })
                .IsUnique()
                .HasFilter("[QuestionBankQuestionId] IS NOT NULL");

            // ==========================================================================
            // Azure Blob Storage (Documents)
            // ==========================================================================

            modelBuilder.Entity<Document>().Property(d => d.Category).HasConversion<string>().HasMaxLength(20);

            // The blob key must be unique -- two rows should never point at the same object in the
            // container.
            modelBuilder.Entity<Document>()
                .HasIndex(d => d.BlobName)
                .IsUnique();

            // Fast "list this admin's / this student's uploads" + fast "list all PYQ PDFs" style
            // admin lookups.
            modelBuilder.Entity<Document>()
                .HasIndex(d => d.Category);
            modelBuilder.Entity<Document>()
                .HasIndex(d => d.UploadedByUserId);
            modelBuilder.Entity<Document>()
                .HasIndex(d => d.UploadedByAdminId);

            // Restrict (not Cascade) on both -- same reasoning as every other dual-FK entity in this
            // file (QuestionSolution, QuestionComment, ...): deleting a User/Admin should never
            // silently delete file metadata out from under a still-referenced blob. Both FKs point at
            // different tables (User vs Admin), so this doesn't hit SQL Server's "multiple cascade
            // paths into the same table" restriction that forces Restrict elsewhere in this file.
            modelBuilder.Entity<Document>()
                .HasOne(d => d.UploadedByUser)
                .WithMany()
                .HasForeignKey(d => d.UploadedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Document>()
                .HasOne(d => d.UploadedByAdmin)
                .WithMany()
                .HasForeignKey(d => d.UploadedByAdminId)
                .OnDelete(DeleteBehavior.Restrict);

            // ==========================================================================
            // Bookmarks -- one table, five possible targets (see Models/Bookmark.cs)
            // ==========================================================================

            modelBuilder.Entity<Bookmark>()
                .HasOne(b => b.User)
                .WithMany()
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Restrict (not Cascade) on every content-target FK below: Question and QuestionBank
            // Question both already cascade into QuestionComment (Comment), and Paper cascades into
            // Question -- so a direct Cascade here as well would give SQL Server two different
            // cascade paths converging on this same Bookmarks table (one direct, one via Comment),
            // which it refuses at schema-creation time. Same reasoning as the
            // "Restrict cascade deletes where it would create multiple cascade paths" block near the
            // top of this method. In practice this content is soft-deleted (IsActive/Status flags)
            // rather than hard-deleted, so this rarely bites -- and if it ever needs to, the
            // deleting code can remove the relevant Bookmark rows explicitly first.
            modelBuilder.Entity<Bookmark>()
                .HasOne(b => b.Question)
                .WithMany()
                .HasForeignKey(b => b.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Bookmark>()
                .HasOne(b => b.QuestionBankQuestion)
                .WithMany()
                .HasForeignKey(b => b.QuestionBankQuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Bookmark>()
                .HasOne(b => b.Comment)
                .WithMany()
                .HasForeignKey(b => b.CommentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Bookmark>()
                .HasOne(b => b.Paper)
                .WithMany()
                .HasForeignKey(b => b.PaperId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Bookmark>()
                .HasOne(b => b.MockTest)
                .WithMany()
                .HasForeignKey(b => b.MockTestId)
                .OnDelete(DeleteBehavior.Restrict);

            // One bookmark per (user, target) -- a filtered unique index per target column since
            // exactly one of the five is ever set (same reasoning as QuestionVote's filtered indexes
            // above: a plain unique index across all columns together wouldn't stop two DIFFERENT
            // bookmarks that both leave every OTHER column null from colliding as "equal").
            modelBuilder.Entity<Bookmark>()
                .HasIndex(b => new { b.UserId, b.QuestionId })
                .IsUnique()
                .HasFilter("[QuestionId] IS NOT NULL");

            modelBuilder.Entity<Bookmark>()
                .HasIndex(b => new { b.UserId, b.QuestionBankQuestionId })
                .IsUnique()
                .HasFilter("[QuestionBankQuestionId] IS NOT NULL");

            modelBuilder.Entity<Bookmark>()
                .HasIndex(b => new { b.UserId, b.CommentId })
                .IsUnique()
                .HasFilter("[CommentId] IS NOT NULL");

            modelBuilder.Entity<Bookmark>()
                .HasIndex(b => new { b.UserId, b.PaperId })
                .IsUnique()
                .HasFilter("[PaperId] IS NOT NULL");

            modelBuilder.Entity<Bookmark>()
                .HasIndex(b => new { b.UserId, b.MockTestId })
                .IsUnique()
                .HasFilter("[MockTestId] IS NOT NULL");

            // ==========================================================================
            // "My Exams" -- UserExamPreference (see Models/UserExamPreference.cs)
            // ==========================================================================

            modelBuilder.Entity<UserExamPreference>()
                .HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Restrict (not Cascade), same reasoning as every other student-facing Exam FK in this
            // file (PracticeTestTemplate.Exam, etc.): an Exam with real content attached already
            // can't be hard-deleted at all (see ExamsController.Delete's own content check), so this
            // only ever matters for the Exam-genuinely-has-nothing-else-attached case -- and even
            // then, a student's own saved preference shouldn't silently vanish as a side effect of
            // an unrelated admin action elsewhere.
            modelBuilder.Entity<UserExamPreference>()
                .HasOne(p => p.Exam)
                .WithMany()
                .HasForeignKey(p => p.ExamId)
                .OnDelete(DeleteBehavior.Restrict);

            // A student can't select the same exam twice (spec section 35).
            modelBuilder.Entity<UserExamPreference>()
                .HasIndex(p => new { p.UserId, p.ExamId })
                .IsUnique();

            // At most one Primary Exam per student (spec section 5) -- a single-column filtered
            // unique index rather than app-code-only enforcement, same pattern as Bookmark's
            // filtered indexes above: SQL Server allows any number of rows where IsPrimary = 0
            // through this filter, but only ever one per UserId where IsPrimary = 1.
            modelBuilder.Entity<UserExamPreference>()
                .HasIndex(p => p.UserId)
                .IsUnique()
                .HasFilter("[IsPrimary] = 1");


            // ==========================================================================
            // SMART PROGRESS (Mistake Book revision loop + daily study plan)
            // No FK to the question tables on purpose: history must survive a question being deleted.
            // ==========================================================================
            modelBuilder.Entity<RevisionAttempt>(e =>
            {
                e.Property(x => x.SelectedOption).HasConversion<string>().HasMaxLength(5);
                e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(x => new { x.UserId, x.AnsweredAt });
                e.HasIndex(x => new { x.UserId, x.QuestionBankQuestionId });
                e.HasIndex(x => new { x.UserId, x.QuestionId });
                // Idempotency: a retried POST with the same ClientRequestId can never record twice.
                e.HasIndex(x => new { x.UserId, x.ClientRequestId }).IsUnique().HasFilter("[ClientRequestId] IS NOT NULL");
            });

            modelBuilder.Entity<MistakeRevisionItem>(e =>
            {
                e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
                // One revision-state row per (student, question), per question source.
                e.HasIndex(x => new { x.UserId, x.QuestionBankQuestionId }).IsUnique().HasFilter("[QuestionBankQuestionId] IS NOT NULL");
                e.HasIndex(x => new { x.UserId, x.QuestionId }).IsUnique().HasFilter("[QuestionId] IS NOT NULL");
            });

            modelBuilder.Entity<StudyPlanTask>(e =>
            {
                e.Property(x => x.TaskType).HasConversion<string>().HasMaxLength(30);
                e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
                e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
                // Deterministic TaskKey => generating a day's plan twice cannot duplicate tasks.
                e.HasIndex(x => new { x.UserId, x.PlanDate, x.TaskKey }).IsUnique();
            });

            // ==========================================================================
            // USER FEEDBACK (floating Feedback button -> Admin > Feedback)
            // ==========================================================================
            modelBuilder.Entity<UserFeedback>().Property(f => f.FeedbackType).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<UserFeedback>().Property(f => f.Status).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<UserFeedback>().Property(f => f.Platform).HasConversion<string>().HasMaxLength(20);

            // Cascade: feedback is the student's own submission; if the account is ever deleted the
            // feedback goes with it (same as Bookmark / UserExamPreference).
            modelBuilder.Entity<UserFeedback>()
                .HasOne(f => f.User)
                .WithMany()
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // FeedbackNumber is a SQL Server IDENTITY column on a non-key property (the key stays the
            // Guid): [DatabaseGenerated(Identity)] on the model + this model's default identity strategy.
            modelBuilder.Entity<UserFeedback>().HasIndex(f => f.FeedbackNumber).IsUnique();

            // Admin list: filter by status/type/platform, newest first.
            modelBuilder.Entity<UserFeedback>().HasIndex(f => new { f.Status, f.CreatedAt });
            modelBuilder.Entity<UserFeedback>().HasIndex(f => f.UserId);

            // ==========================================================================
            // SUPPORT WORKFLOW (priority / assignment / notes on top of UserFeedback)
            // ==========================================================================
            modelBuilder.Entity<UserFeedback>().Property(f => f.Priority).HasConversion<string>().HasMaxLength(10)
                .HasDefaultValue(ScoramAPI.Enums.FeedbackPriority.Normal);
            modelBuilder.Entity<UserFeedback>()
                .HasOne(f => f.AssignedToAdmin)
                .WithMany()
                .HasForeignKey(f => f.AssignedToAdminId)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<UserFeedback>().HasIndex(f => f.AssignedToAdminId);

            modelBuilder.Entity<FeedbackNote>()
                .HasOne(n => n.Feedback)
                .WithMany(f => f.Notes)
                .HasForeignKey(n => n.FeedbackId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<FeedbackNote>()
                .HasOne(n => n.Admin)
                .WithMany()
                .HasForeignKey(n => n.AdminId)
                // Restrict (not SetNull): Admins -> UserFeedbacks is already SET NULL and UserFeedbacks ->
                // FeedbackNotes is CASCADE, so a second SET NULL path from Admins would be rejected by SQL
                // Server ("multiple cascade paths"). Admin accounts are only ever deactivated, never deleted.
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<FeedbackNote>().HasIndex(n => new { n.FeedbackId, n.CreatedAt });

            // ==========================================================================
            // ADMIN PLATFORM -- app configuration (maintenance / feature flags / app versions)
            // ==========================================================================
            modelBuilder.Entity<AppSetting>().HasKey(a => a.Key);
            modelBuilder.Entity<AppSettingRevision>().HasIndex(r => new { r.Key, r.ChangedAt });
            modelBuilder.Entity<AppSettingRevision>().HasIndex(r => r.BatchId);

            // ==========================================================================
            // STUDENT REVIEWS (public "Rate SCORAM" reviews, moderated) + LANDING CONTENT (admin-managed media/copy)
            // ==========================================================================
            modelBuilder.Entity<StudentReview>().Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
            // Cascade: a review is the student's own submission and goes with the account (same as UserFeedback).
            modelBuilder.Entity<StudentReview>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            // One review per student -- the unique index is also the backstop for double-tap races.
            modelBuilder.Entity<StudentReview>().HasIndex(r => r.UserId).IsUnique();
            // Public listing (Approved, newest first) and the admin queue (by status).
            modelBuilder.Entity<StudentReview>().HasIndex(r => new { r.Status, r.UpdatedAt });
            modelBuilder.Entity<LandingContentItem>().HasKey(i => i.Key);

            // ==========================================================================
            // OUR TEAM -- leadership members (public Our Team page + Admin > Team Management)
            // ==========================================================================
            // Public list: active members in display order (the secondary CreatedAt/Id keys make the order stable).
            modelBuilder.Entity<TeamMember>().HasIndex(m => new { m.IsActive, m.DisplayOrder });
            // A seeded member can exist only once, even if two app instances start at the same moment.
            modelBuilder.Entity<TeamMember>().HasIndex(m => m.SeedKey)
                .IsUnique()
                .HasFilter("[SeedKey] IS NOT NULL");
        }
    }

    // Store: pass the value through as-is -- everywhere in the codebase already writes UTC
    // (DateTime.UtcNow), and SQL Server's datetime2 has no timezone concept to convert to anyway.
    // Read: always stamp Kind = Utc on the way back out of the database, regardless of whatever
    // Unspecified/Local kind EF Core's raw ADO.NET read handed us. This is what makes
    // System.Text.Json emit the trailing "Z" the frontend needs to parse timestamps as UTC.
    public class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
    {
        public UtcDateTimeConverter() : base(
            v => v,
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
        {
        }
    }

    public class NullableUtcDateTimeConverter : ValueConverter<DateTime?, DateTime?>
    {
        public NullableUtcDateTimeConverter() : base(
            v => v,
            v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v)
        {
        }
    }
}