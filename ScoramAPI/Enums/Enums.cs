namespace ScoramAPI.Enums
{
    public enum AdminRole
    {
        SuperAdmin,
        Admin
    }

    public enum DifficultyLevel
    {
        Easy,
        Medium,
        Hard
    }

    public enum OptionLetter
    {
        A,
        B,
        C,
        D
    }

    public enum SolutionType
    {
        OfficialAdmin,
        TeacherVerified,
        Community,
        Shortcut,
        Alternative
    }

    public enum ReportType
    {
        WrongAnswer,
        WrongQuestionStatement,
        IncorrectExplanation,
        TypingMistake,
        Duplicate,
        // Added for the Question Bank "Report Question" feature (SCORAM_QUESTION_BANK) -- kept in
        // the same shared enum as the original four so legacy PYQ questions and Question Bank
        // questions report through one consistent set of reasons instead of two parallel lists.
        WrongOption,
        IncorrectExamYear,
        Other
    }

    public enum ReportStatus
    {
        Pending,
        UnderReview,
        Resolved,
        Rejected
    }

    public enum MockTestType
    {
        FullMockTest,
        SubjectQuiz,
        TopicPractice,
        DailyQuiz
    }

    // SCORAM_TESTS: Practice Tests + Mock Tests share one attempt/result backbone
    // (StudentTestResult/StudentAnswer) -- this tells the two apart.
    public enum TestKind
    {
        Practice,
        Mock,
        // Previous Year Paper Practice: a real previous-year exam paper (Models/Paper.cs), attempted
        // through this same shared engine. A paper's questions come from Question.PaperId (existing
        // PYQ upload flow) UNION PaperQuestionBankLink (existing Question Bank questions mapped onto
        // this paper) -- see StudentTestResult.PaperId and Controllers/StudentPapersController.Start.
        PreviousYearPaper,
        // Weak Topics Quiz (Phase 1 of the "Quizzes" feature) -- short (5-20 question), zero-config,
        // auto-generated from the student's OWN wrong-answer history across every other TestKind (see
        // TestAttemptService.SelectWeakTopicQuestionsAsync). Deliberately not a Paper/MockTest/
        // PracticeTestTemplate row -- there's nothing an admin curates and nothing to "regenerate with
        // the same filters" the way Practice Tests work, it's recomputed fresh every time from
        // whatever the student is currently weak at. Falls back to a general mixed pool when a
        // student doesn't have enough graded history yet, so the feature is never a dead end for a
        // brand-new student.
        Quiz
    }

    // Lifecycle of a single student's attempt. Rows now exist from the moment a test is STARTED
    // (not just at submission, as before) so answers can be auto-saved and an interrupted attempt
    // can be resumed instead of losing all progress on a dropped connection.
    public enum TestAttemptStatus
    {
        InProgress,
        Submitted,
        AutoSubmitted,
        Expired
    }

    // Admin-facing lifecycle for a MockTest or PracticeTestTemplate -- Draft is only visible to
    // admins, Published is what students can see/start, Archived hides it from new attempts without
    // deleting it (deleting would corrupt historical attempts' references).
    public enum TestPublishStatus
    {
        Draft,
        Published,
        Archived
    }

    // When a student can see their score/answer review for a Mock Test attempt (MockTest.ResultReleaseMode).
    // Stored as a string column, so adding members later never renumbers anything.
    public enum ResultReleaseMode
    {
        // Default -- result is visible the moment the attempt is submitted (the behavior every Mock Test had
        // before this setting existed).
        Instant = 0,
        // N minutes after the student's own submission (MockTest.ResultDelayMinutes).
        AfterDelay = 1,
        // A fixed date/time for everybody (MockTest.ResultReleaseAt) -- e.g. "results on Sunday 6 PM".
        OnDate = 2,
        // When the test's availability window closes (MockTest.EndAt) -- so nobody sees answers while others can still attempt.
        AfterWindowEnds = 3
    }

    // What a TestImportJob (bulk upload of Mock Tests / Practice Test templates) created.
    public enum TestImportKind
    {
        MockTest = 0,
        PracticeTemplate = 1
    }

    public enum UserLevel
    {
        Beginner,
        Intermediate,
        Expert,
        Master
    }

    public enum ReferralStatus
    {
        Pending,
        Joined,
        Rewarded
    }

    public enum SyllabusStatus
    {
        NotStarted,
        InProgress,
        Completed
    }

    public enum CurrentAffairsCategory
    {
        National,
        International,
        Sports,
        Awards,
        GovernmentSchemes
    }

    public enum TypingLanguage
    {
        Hindi,
        English
    }

    public enum ExamEventType
    {
        ExamDate,
        ApplicationDeadline,
        AdmitCard,
        Result
    }

    public enum AdminTaskStatus
    {
        Pending,
        InProgress,
        Completed
    }

    // SRS extension: PYQ papers now go through a review pipeline before students can see them.
    public enum PaperStatus
    {
        Draft,          // admin is still adding/editing questions
        PendingReview,  // admin submitted it, but doesn't have Publish permission themself
        Published       // visible to students
    }

    // Granular, per-admin capabilities (replaces "any Admin can do anything an Admin can do").
    // Deliberately a flat enum (not fixed boolean columns on Admin) so new capabilities can be added
    // later by adding an enum value, not a schema migration -- see AdminPermissionGrant.
    public enum AdminPermission
    {
        UploadPaper,
        EditPaper,
        DeletePaper,
        PublishPaper,
        Audit,
        // Group Chat moderation -- deliberately separate permissions rather than one big
        // "ModerateChat" flag, so e.g. an admin trusted to post exam notices doesn't automatically
        // also get the ability to remove students or read reported messages.
        RemoveGroupMembers,
        CreatePolls,
        PostNotices,
        ToggleChatLock,
        HandleChatReports,
        ManageBannedWords,
        ModerateSolutions,
        ModerateDiscussions,
        // Question Bank (SCORAM_QUESTION_BANK): separate from UploadPaper/EditPaper/DeletePaper on
        // purpose -- an admin trusted to manage the individual-question search bank (add/edit/delete/
        // bulk-import questions, manage Subjects/Topics) doesn't automatically also get the PYQ paper
        // upload/publish workflow, and vice versa.
        ManageQuestionBank,
        // Covers the "Report Question" review queue for BOTH legacy PYQ questions and Question Bank
        // questions (they share the QuestionReport table -- see Models/QuestionModels.cs). Kept
        // separate from ModerateSolutions since reviewing "this question is wrong" reports is a
        // different responsibility than approving alternative solving methods.
        ModerateQuestionReports,
        // SCORAM_TESTS: create/edit/publish/schedule Mock Tests and Practice Test templates, and
        // view student attempts/results. Separate from ManageQuestionBank -- an admin trusted to
        // curate the question pool doesn't automatically get to assemble/schedule graded tests from
        // it, and vice versa.
        ManageTests,
        // Create/edit/delete Chat Rooms themselves (standalone groups not tied to an Exam, e.g.
        // "Daily Doubt Room", plus renaming/deleting any room). Separate from the existing
        // moderation permissions (ToggleChatLock, RemoveGroupMembers, etc.), which govern day-to-day
        // moderation of a room that already exists, not the room's own lifecycle.
        ManageChatRooms,
        // Subject Management (admin > Subjects): rename/activate/merge/reassign/delete the Question
        // Bank Subjects that every PYQ/PYP/Practice/Mock/Quiz filter and dropdown is built from.
        // Separate from ManageQuestionBank on purpose -- an admin trusted to add/edit questions
        // (and to add or retire a Subject from the existing Subjects & Topics screen) doesn't
        // automatically get to merge/reassign/delete master data, which rewrites every piece of
        // content tagged with it in one go. Stored as a string (see AdminPermissionGrant), so
        // adding a value needs no migration.
        ManageSubjects,
        // User Feedback (admin > Feedback): view the feedback students submit from the floating
        // feedback button, and move it through New -> In Review -> Resolved/Rejected. Separate from
        // every moderation permission -- it's product feedback, not content moderation.
        ManageFeedback,
        // ---- ADMIN PLATFORM EXPANSION (appended; stored by NAME, column is nvarchar(30), no migration) ----
        // Analytics beyond the always-visible content KPIs: user growth, learning activity, community
        // and moderation metrics. SuperAdmin holds it implicitly.
        ViewAnalytics,
        // Download CSV/Excel reports. Separate from ViewAnalytics so seeing a number never implies being
        // able to take the underlying rows out of the system.
        ExportReports,
        // Student account administration: search, view profile/status history, suspend/reactivate,
        // end student sessions. Never grants access to password hashes, tokens or OTP data.
        ManageUsers,
        // Runtime app configuration: maintenance mode, feature flags, minimum/recommended app versions.
        // Changing a minimum supported version or maintenance mode additionally requires SuperAdmin.
        ManageAppConfig,
        // Student Reviews (admin > Student Reviews): approve / reject / hide / remove the public "Rate SCORAM"
        // reviews students submit on the website. Stored by NAME (nvarchar(30)), no migration needed.
        ModerateReviews,
        // Landing page content (admin > Landing Page): replace the landing-page logo / feature / founder images
        // and edit the Smart Progress section. Stored by NAME, no migration needed.
        ManageLandingContent,
        // Team Management (admin > Team Management): add / edit / reorder / activate / delete the leadership members
        // shown on the public "Our Team" page, including their photos. Stored by NAME (nvarchar(30)), no migration
        // needed. Not granted automatically to any existing Admin -- a Super Admin grants it (SuperAdmin holds it implicitly).
        ManageTeam
    }

    // Deliberately a small fixed set, per product decision -- not the free-text Language field
    // question uploads originally used. Adding another value later is a one-line enum addition.
    // Bilingual = a paper whose questions carry both Hindi and English text together (as in the
    // real printed paper). Appended last so existing numeric values never shift; the column is
    // stored as a string (HasConversion<string>, MaxLength 10 -- "Bilingual" is 9 chars), so no
    // migration is needed.
    public enum PaperLanguage
    {
        Hindi,
        English,
        Bilingual
    }

    public enum ChatRoomPostPermission
    {
        AllMembers,
        AdminOnly
    }

    public enum ChatMessageType
    {
        Text,
        Image,
        Document,
        Poll,
        Notice,   // admin-posted announcement, shown highlighted/pinned in the room
        // A student re-sharing a Scoram Question Bank question into the room. See
        // ChatMessage.SharedQuestionBankQuestionId.
        QuestionShare,
        // A student re-sharing a PYP Paper / Practice Test / Mock Test into the room. See
        // ChatMessage.SharedContentType/SharedContentId and ChatController.ShareContent. Kept
        // separate from QuestionShare (rather than folding Question in here too) so the existing
        // QuestionShare wiring -- SharedQuestionBankQuestionId's live FK+Include, QuestionExists --
        // never has to change.
        ContentShare
    }

    // Separate from ChatMessageType on purpose -- direct messages are a different table with no
    // admin/Poll/Notice concepts, and need Audio (voice notes) which room chat doesn't support.
    public enum DirectMessageType
    {
        Text,
        Image,
        Document,
        Audio,
        // A student re-sharing a Scoram Question Bank question into the DM. See
        // DirectMessage.SharedQuestionBankQuestionId.
        QuestionShare,
        // A student re-sharing a PYP Paper / Practice Test / Mock Test into the DM. See
        // DirectMessage.SharedContentType/SharedContentId and
        // DirectMessagesController.ShareContent. Same reasoning as ChatMessageType.ContentShare.
        ContentShare
    }

    // What kind of Scoram content a ChatMessage/DirectMessage's SharedContentId points at, when
    // MessageType/DirectMessageType is ContentShare. Question Bank questions are NOT part of this
    // enum -- those keep using the older, separate QuestionShare message type and
    // SharedQuestionBankQuestionId field (a real FK with a live "still exists" check), left as-is.
    public enum SharedContentType
    {
        PypPaper,
        Test,
        MockTest
    }

    public enum ChatReportStatus
    {
        Pending,
        ActionTaken,
        Dismissed
    }

    public enum NotificationType
    {
        Mention,
        DirectMessage,
        // Someone challenged this student to a Quiz -- see QuizChallengesController.Create.
        // String-backed column is already nvarchar(20) (see ScoramDbContext), and "QuizChallenge"
        // fits within that, so this needed no migration of its own.
        QuizChallenge,

        // ---- PUSH NOTIFICATION SYSTEM (AddPushNotificationMetadata migration widens the column to
        // nvarchar(40)). APPEND ONLY: Type is stored by NAME (HasConversion<string>), so reordering is
        // harmless, but renaming a value would orphan existing rows. Keep names <= 40 chars.
        // Mirrored by NotificationType handling in the Flutter app (core/services/notification_router.dart)
        // -- an unknown name there falls back to "open the Notifications screen", never a crash.

        // A reply to a student's discussion comment (distinct from Mention, which is an explicit @username).
        DiscussionReply,

        // New content published by an admin, fanned out only to students whose My Exams contain the
        // content's exam (see NotificationFanOutService).
        NewTest,
        NewMockTest,
        NewPYP,

        // RESERVED -- no producer yet. Quizzes carry no ExamId (they are intentionally global content,
        // see MyExamScopeService), so they cannot follow the My Exams rule; wire this once product
        // decides who a new Quiz should notify.
        NewQuiz,

        // RESERVED -- Gamification badge/achievement unlocked. No producer wired yet.
        Achievement,

        // Admin broadcast (AdminNotificationsController).
        SystemAnnouncement,

        // RESERVED -- the Study Partner feature does not exist in this codebase yet. These exist so
        // the Flutter router and the DB column are ready when it lands; nothing emits them today.
        StudyPartnerRequest,
        StudyPartnerAccepted,

        // STUDY PARTNER challenges (Controllers/StudyPartnersController.cs). Names <= 40 chars.
        StudyPartnerChallenge,
        StudyPartnerChallengeAccepted,
        StudyPartnerChallengeCompleted
    }

    // ---- STUDY PARTNER -------------------------------------------------------------------------
    // All stored by NAME (HasConversion<string>) like NotificationType, so values may be reordered
    // but never renamed.

    /// <summary>Who may see a piece of a student's study data.</summary>
    public enum VisibilityLevel
    {
        Everyone,
        StudyPartnersOnly,
        OnlyMe
    }

    public enum StudyPartnerRequestStatus
    {
        Pending,
        Accepted,
        Rejected,
        Cancelled
    }

    public enum StudyChallengeType
    {
        /// <summary>Who answers more questions in the window (must reach QuestionCount to qualify).</summary>
        Practice,
        /// <summary>Best accuracy over the window (needs at least QuestionCount answered to qualify).</summary>
        Accuracy,
        /// <summary>Fastest single attempt that answers at least QuestionCount questions.</summary>
        Speed,
        /// <summary>Most distinct study days in the window (must reach TargetDays to qualify).</summary>
        Streak
    }

    public enum StudyChallengeStatus
    {
        Pending,
        /// <summary>Accepted but the start date is still in the future.</summary>
        Accepted,
        InProgress,
        Completed,
        Rejected,
        Expired,
        Cancelled
    }

    public enum ImportFileFormat
    {
        Csv,
        Excel,
        Json,
        // A SCORAM-BULK-UPLOAD.zip package (questions.json + images/ + optional metadata.json) --
        // see Services/BulkUploadZipService.cs. Appended at the end rather than inserted
        // alphabetically so ImportJob.Format (stored as a plain int, no HasConversion) keeps every
        // existing row's numeric value stable.
        Zip
    }

    public enum ImportJobStatus
    {
        PendingReview = 0,
        Committed = 1,
        RolledBack = 2,
        Failed = 3,
        // Added later, hence out of "logical" order and explicitly numbered -- this enum has no
        // HasConversion<string>() in ScoramDbContext, so it's stored as a plain int, and inserting a
        // new member anywhere but the end (or without an explicit value) would silently renumber
        // Committed/RolledBack/Failed and corrupt every already-committed job's stored status.
        // Set on a job between Commit's upfront validation and the background worker actually
        // finishing the write -- see BulkImportCommitService/BulkImportCommitWorker.
        Processing = 4
    }

    // AZURE BLOB STORAGE (Documents) -- which virtual folder inside the private "uploads" container
    // a Document belongs to (Services/AzureBlobService.cs maps each value to its folder name, e.g.
    // QuestionImage -> "question-images"). Kept as its own small enum rather than reusing an existing
    // one (e.g. ChatMessageType) since this is a storage-layer concept, not a messaging one -- new
    // categories (Notice, MockTestPdf, ...) can be added later without touching unrelated enums.
    public enum DocumentCategory
    {
        QuestionImage,
        PyqPdf,
        ExamPdf,
        ProfileImage
    }

    // USER FEEDBACK -- what the student picked in the feedback form.
    public enum FeedbackType
    {
        Suggestion,
        Improvement,
        BugReport,
        ContentIssue,
        UiUx,
        Other
    }

    // Admin triage workflow for a piece of feedback. New is the default on submit.
    public enum FeedbackStatus
    {
        New,
        InReview,
        Resolved,
        Rejected
    }

    // SUPPORT WORKFLOW -- triage priority of a feedback item / support ticket. Stored by NAME.
    public enum FeedbackPriority
    {
        Low,
        Normal,
        High,
        Urgent
    }

    // Which client the feedback was sent from.
    public enum FeedbackPlatform
    {
        Web,
        Flutter,
        Other
    }
}
