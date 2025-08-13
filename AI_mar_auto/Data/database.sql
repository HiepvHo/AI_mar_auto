IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'AI_MarketingAuto')
BEGIN
    CREATE DATABASE [AI_MarketingAuto];
END
GO

USE [AI_MarketingAuto];
GO

-- =============================================
-- 1. ASP.NET IDENTITY TABLES
-- =============================================

-- AspNetRoles
CREATE TABLE [dbo].[AspNetRoles] (
    [Id] NVARCHAR(450) NOT NULL PRIMARY KEY,
    [Name] NVARCHAR(256) NULL,
    [NormalizedName] NVARCHAR(256) NULL,
    [ConcurrencyStamp] NVARCHAR(MAX) NULL
);

-- AspNetUsers (Extended with custom fields)
CREATE TABLE [dbo].[AspNetUsers] (
    [Id] NVARCHAR(450) NOT NULL PRIMARY KEY,
    [UserName] NVARCHAR(256) NULL,
    [NormalizedUserName] NVARCHAR(256) NULL,
    [Email] NVARCHAR(256) NULL,
    [NormalizedEmail] NVARCHAR(256) NULL,
    [EmailConfirmed] BIT NOT NULL DEFAULT 0,
    [PasswordHash] NVARCHAR(MAX) NULL,
    [SecurityStamp] NVARCHAR(MAX) NULL,
    [ConcurrencyStamp] NVARCHAR(MAX) NULL,
    [PhoneNumber] NVARCHAR(MAX) NULL,
    [PhoneNumberConfirmed] BIT NOT NULL DEFAULT 0,
    [TwoFactorEnabled] BIT NOT NULL DEFAULT 0,
    [LockoutEnd] DATETIMEOFFSET(7) NULL,
    [LockoutEnabled] BIT NOT NULL DEFAULT 0,
    [AccessFailedCount] INT NOT NULL DEFAULT 0,
    
    -- Custom fields for AI Marketing Automation
    [CompanyName] NVARCHAR(200) NULL,
    [CreatedAt] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
    [IsActive] BIT NOT NULL DEFAULT 1,
    [LastLoginAt] DATETIME2(7) NULL
);

-- AspNetUserRoles
CREATE TABLE [dbo].[AspNetUserRoles] (
    [UserId] NVARCHAR(450) NOT NULL,
    [RoleId] NVARCHAR(450) NOT NULL,
    PRIMARY KEY ([UserId], [RoleId]),
    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE,
    FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles]([Id]) ON DELETE CASCADE
);

-- AspNetUserClaims
CREATE TABLE [dbo].[AspNetUserClaims] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [UserId] NVARCHAR(450) NOT NULL,
    [ClaimType] NVARCHAR(MAX) NULL,
    [ClaimValue] NVARCHAR(MAX) NULL,
    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE
);

-- AspNetUserLogins
CREATE TABLE [dbo].[AspNetUserLogins] (
    [LoginProvider] NVARCHAR(128) NOT NULL,
    [ProviderKey] NVARCHAR(128) NOT NULL,
    [ProviderDisplayName] NVARCHAR(MAX) NULL,
    [UserId] NVARCHAR(450) NOT NULL,
    PRIMARY KEY ([LoginProvider], [ProviderKey]),
    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE
);

-- AspNetUserTokens
CREATE TABLE [dbo].[AspNetUserTokens] (
    [UserId] NVARCHAR(450) NOT NULL,
    [LoginProvider] NVARCHAR(128) NOT NULL,
    [Name] NVARCHAR(128) NOT NULL,
    [Value] NVARCHAR(MAX) NULL,
    PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE
);

-- AspNetRoleClaims
CREATE TABLE [dbo].[AspNetRoleClaims] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [RoleId] NVARCHAR(450) NOT NULL,
    [ClaimType] NVARCHAR(MAX) NULL,
    [ClaimValue] NVARCHAR(MAX) NULL,
    FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles]([Id]) ON DELETE CASCADE
);

-- =============================================
-- 2. CORE APPLICATION TABLES
-- =============================================

-- Contacts Table
CREATE TABLE [dbo].[Contacts] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Email] NVARCHAR(255) NOT NULL,
    [FirstName] NVARCHAR(100) NULL,
    [LastName] NVARCHAR(100) NULL,
    [Company] NVARCHAR(200) NULL,
    [Phone] NVARCHAR(20) NULL,
    [Tags] NVARCHAR(MAX) NULL, -- JSON array of tags
    [CreatedAt] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2(7) NULL,
    
    -- Engagement tracking
    [TotalEmailsReceived] INT NOT NULL DEFAULT 0,
    [TotalOpens] INT NOT NULL DEFAULT 0,
    [TotalClicks] INT NOT NULL DEFAULT 0,
    [LastEngagement] DATETIME2(7) NULL,
    
    -- Status flags
    [IsSubscribed] BIT NOT NULL DEFAULT 1,
    [IsActive] BIT NOT NULL DEFAULT 1,
    
    -- Foreign key
    [UserId] NVARCHAR(450) NOT NULL,
    
    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE
);

-- Campaigns Table
CREATE TABLE [dbo].[Campaigns] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(500) NULL,
    [Subject] NVARCHAR(300) NOT NULL,
    [HtmlContent] NTEXT NULL,
    [PlainTextContent] NTEXT NULL,
    [Status] INT NOT NULL DEFAULT 0, -- 0=Draft, 1=Scheduled, 2=Running, 3=Paused, 4=Completed, 5=Cancelled
    
    -- Scheduling
    [ScheduledAt] DATETIME2(7) NULL,
    [SentAt] DATETIME2(7) NULL,
    [CreatedAt] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2(7) NULL,
    
    -- AI features
    [AiGeneratedContent] NTEXT NULL,
    [PredictedOpenRate] DECIMAL(5,2) NULL,
    [OptimalSendTime] DATETIME2(7) NULL,
    [AiPrompt] NVARCHAR(MAX) NULL,
    [IsAiGenerated] BIT NOT NULL DEFAULT 0,
    
    -- Statistics
    [TotalRecipients] INT NOT NULL DEFAULT 0,
    [SentCount] INT NOT NULL DEFAULT 0,
    [DeliveredCount] INT NOT NULL DEFAULT 0,
    [OpenedCount] INT NOT NULL DEFAULT 0,
    [ClickedCount] INT NOT NULL DEFAULT 0,
    [UnsubscribedCount] INT NOT NULL DEFAULT 0,
    [BounceCount] INT NOT NULL DEFAULT 0,
    
    -- Email settings
    [FromEmail] NVARCHAR(MAX) NULL,
    [FromName] NVARCHAR(MAX) NULL,
    [ReplyToEmail] NVARCHAR(MAX) NULL,
    
    -- Foreign key
    [UserId] NVARCHAR(450) NOT NULL,
    
    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE
);

-- EmailTemplates Table
CREATE TABLE [dbo].[EmailTemplates] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(500) NULL,
    [HtmlContent] NTEXT NOT NULL,
    [PreviewImage] NVARCHAR(500) NULL, -- URL or path to preview image
    [Category] NVARCHAR(100) NULL,
    [IsAiGenerated] BIT NOT NULL DEFAULT 0,
    [AiPrompt] NVARCHAR(MAX) NULL, -- Original prompt used to generate this template
    [CreatedAt] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2(7) NULL,
    
    -- Usage statistics
    [UsageCount] INT NOT NULL DEFAULT 0,
    [LastUsedAt] DATETIME2(7) NULL,
    
    -- Template settings
    [IsPublic] BIT NOT NULL DEFAULT 0, -- Can be shared with other users
    [IsActive] BIT NOT NULL DEFAULT 1,
    
    -- Foreign key
    [UserId] NVARCHAR(450) NOT NULL,
    
    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE
);

-- ContactSegments Table
CREATE TABLE [dbo].[ContactSegments] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(500) NULL,
    [Criteria] NTEXT NOT NULL, -- JSON criteria for filtering
    [IsAiGenerated] BIT NOT NULL DEFAULT 0,
    [AiPrompt] NVARCHAR(MAX) NULL, -- Original prompt used to generate this segment
    [ContactCount] INT NOT NULL DEFAULT 0, -- Cached count for performance
    [CreatedAt] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2(7) NULL,
    [LastCalculatedAt] DATETIME2(7) NULL,
    
    -- Segment settings
    [IsActive] BIT NOT NULL DEFAULT 1,
    [AutoUpdate] BIT NOT NULL DEFAULT 1, -- Automatically recalculate contacts
    
    -- Foreign key
    [UserId] NVARCHAR(450) NOT NULL,
    
    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE
);

-- =============================================
-- 3. JUNCTION TABLES (Many-to-Many)
-- =============================================

-- CampaignContacts Table (Campaign ↔ Contact)
CREATE TABLE [dbo].[CampaignContacts] (
    [CampaignId] INT NOT NULL,
    [ContactId] INT NOT NULL,
    
    -- Tracking timestamps
    [AddedAt] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
    [SentAt] DATETIME2(7) NULL,
    [OpenedAt] DATETIME2(7) NULL,
    [ClickedAt] DATETIME2(7) NULL,
    [UnsubscribedAt] DATETIME2(7) NULL,
    [BouncedAt] DATETIME2(7) NULL,
    
    -- Status flags
    [IsSent] BIT NOT NULL DEFAULT 0,
    [IsOpened] BIT NOT NULL DEFAULT 0,
    [IsClicked] BIT NOT NULL DEFAULT 0,
    [IsUnsubscribed] BIT NOT NULL DEFAULT 0,
    [IsBounced] BIT NOT NULL DEFAULT 0,
    
    -- Engagement metrics
    [OpenCount] INT NOT NULL DEFAULT 0, -- Multiple opens
    [ClickCount] INT NOT NULL DEFAULT 0, -- Multiple clicks
    
    -- Error tracking
    [ErrorMessage] NVARCHAR(MAX) NULL,
    [BounceReason] NVARCHAR(MAX) NULL,
    
    PRIMARY KEY ([CampaignId], [ContactId]),
    FOREIGN KEY ([CampaignId]) REFERENCES [Campaigns]([Id]) ON DELETE CASCADE,
    FOREIGN KEY ([ContactId]) REFERENCES [Contacts]([Id]) ON DELETE NO ACTION
);

-- ContactSegmentMembers Table (ContactSegment ↔ Contact)
CREATE TABLE [dbo].[ContactSegmentMembers] (
    [ContactSegmentId] INT NOT NULL,
    [ContactId] INT NOT NULL,
    [AddedAt] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
    [IsActive] BIT NOT NULL DEFAULT 1,
    
    PRIMARY KEY ([ContactSegmentId], [ContactId]),
    FOREIGN KEY ([ContactSegmentId]) REFERENCES [ContactSegments]([Id]) ON DELETE CASCADE,
    FOREIGN KEY ([ContactId]) REFERENCES [Contacts]([Id]) ON DELETE NO ACTION
);

-- =============================================
-- 4. TRACKING & ANALYTICS TABLES
-- =============================================

-- EmailTrackings Table
CREATE TABLE [dbo].[EmailTrackings] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Type] INT NOT NULL, -- 0=Sent, 1=Delivered, 2=Open, 3=Click, 4=Unsubscribe, 5=Bounce, 6=SpamReport, 7=Deferred
    [EventData] NVARCHAR(255) NULL, -- JSON data for additional event info
    [Timestamp] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
    
    -- Event details
    [UserAgent] NVARCHAR(500) NULL,
    [IpAddress] NVARCHAR(45) NULL,
    [ClickUrl] NVARCHAR(500) NULL, -- For click events
    [BounceReason] NVARCHAR(200) NULL, -- For bounce events
    
    -- External tracking
    [MessageId] NVARCHAR(100) NULL, -- SendGrid message ID
    [EventId] NVARCHAR(100) NULL, -- Unique event ID
    
    -- Foreign keys (nullable for flexibility)
    [CampaignId] INT NULL,
    [ContactId] INT NULL,
    
    FOREIGN KEY ([CampaignId]) REFERENCES [Campaigns]([Id]) ON DELETE NO ACTION,
    FOREIGN KEY ([ContactId]) REFERENCES [Contacts]([Id]) ON DELETE NO ACTION
);

-- =============================================
-- 5. INDEXES FOR PERFORMANCE
-- =============================================

-- AspNetUsers Indexes
CREATE UNIQUE NONCLUSTERED INDEX [UserNameIndex] ON [AspNetUsers]([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
CREATE NONCLUSTERED INDEX [EmailIndex] ON [AspNetUsers]([NormalizedEmail]);

-- Contacts Indexes
CREATE UNIQUE NONCLUSTERED INDEX [IX_Contacts_Email] ON [Contacts]([Email]);
CREATE NONCLUSTERED INDEX [IX_Contacts_UserId] ON [Contacts]([UserId]);
CREATE NONCLUSTERED INDEX [IX_Contacts_LastEngagement] ON [Contacts]([LastEngagement]);
CREATE NONCLUSTERED INDEX [IX_Contacts_IsActive_IsSubscribed] ON [Contacts]([IsActive], [IsSubscribed]);

-- Campaigns Indexes
CREATE NONCLUSTERED INDEX [IX_Campaigns_UserId] ON [Campaigns]([UserId]);
CREATE NONCLUSTERED INDEX [IX_Campaigns_Status] ON [Campaigns]([Status]);
CREATE NONCLUSTERED INDEX [IX_Campaigns_ScheduledAt] ON [Campaigns]([ScheduledAt]);
CREATE NONCLUSTERED INDEX [IX_Campaigns_CreatedAt] ON [Campaigns]([CreatedAt]);

-- EmailTemplates Indexes
CREATE NONCLUSTERED INDEX [IX_EmailTemplates_UserId] ON [EmailTemplates]([UserId]);
CREATE NONCLUSTERED INDEX [IX_EmailTemplates_Category] ON [EmailTemplates]([Category]);
CREATE NONCLUSTERED INDEX [IX_EmailTemplates_IsActive] ON [EmailTemplates]([IsActive]);

-- ContactSegments Indexes
CREATE NONCLUSTERED INDEX [IX_ContactSegments_UserId] ON [ContactSegments]([UserId]);
CREATE NONCLUSTERED INDEX [IX_ContactSegments_IsActive] ON [ContactSegments]([IsActive]);

-- EmailTrackings Indexes
CREATE NONCLUSTERED INDEX [IX_EmailTrackings_MessageId] ON [EmailTrackings]([MessageId]);
CREATE NONCLUSTERED INDEX [IX_EmailTrackings_Type] ON [EmailTrackings]([Type]);
CREATE NONCLUSTERED INDEX [IX_EmailTrackings_Timestamp] ON [EmailTrackings]([Timestamp]);
CREATE NONCLUSTERED INDEX [IX_EmailTrackings_CampaignId] ON [EmailTrackings]([CampaignId]);
CREATE NONCLUSTERED INDEX [IX_EmailTrackings_ContactId] ON [EmailTrackings]([ContactId]);

-- CampaignContacts Indexes
CREATE NONCLUSTERED INDEX [IX_CampaignContacts_ContactId] ON [CampaignContacts]([ContactId]);
CREATE NONCLUSTERED INDEX [IX_CampaignContacts_SentAt] ON [CampaignContacts]([SentAt]);

-- =============================================
-- 6. SAMPLE DATA INSERTION
-- =============================================

-- Insert sample user (password: Admin123!)
INSERT INTO [AspNetUsers] ([Id], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed], [PasswordHash], [SecurityStamp], [ConcurrencyStamp], [CompanyName], [IsActive])
VALUES (
    NEWID(),
    'admin@example.com',
    'ADMIN@EXAMPLE.COM',
    'admin@example.com',
    'ADMIN@EXAMPLE.COM',
    1,
    'AQAAAAEAACcQAAAAEJ8bk/VjE8S8xHnHvT8sZKJNH8mVJ3XJpzaOjTKq8jfZq+YGdXFjZnNgfEg+tHdaXw==', -- Admin123!
    NEWID(),
    NEWID(),
    'Sample Marketing Corp',
    1
);

DECLARE @UserId NVARCHAR(450) = (SELECT TOP 1 Id FROM AspNetUsers WHERE Email = 'admin@example.com');

-- Insert sample contacts
INSERT INTO [Contacts] ([Email], [FirstName], [LastName], [Company], [Phone], [Tags], [UserId], [TotalEmailsReceived], [TotalOpens], [TotalClicks], [LastEngagement])
VALUES 
    ('john.doe@example.com', 'John', 'Doe', 'Tech Solutions Inc', '+1-555-0101', '["prospect", "tech"]', @UserId, 5, 3, 1, DATEADD(day, -2, GETUTCDATE())),
    ('jane.smith@example.com', 'Jane', 'Smith', 'Marketing Pros', '+1-555-0102', '["customer", "premium"]', @UserId, 10, 8, 4, DATEADD(day, -1, GETUTCDATE())),
    ('bob.wilson@example.com', 'Bob', 'Wilson', 'StartupXYZ', '+1-555-0103', '["lead", "startup"]', @UserId, 2, 1, 0, DATEADD(day, -7, GETUTCDATE())),
    ('alice.brown@example.com', 'Alice', 'Brown', 'Enterprise Corp', '+1-555-0104', '["enterprise", "decision-maker"]', @UserId, 15, 12, 6, DATEADD(hour, -6, GETUTCDATE())),
    ('mike.johnson@example.com', 'Mike', 'Johnson', 'Local Business', '+1-555-0105', '["small-business", "local"]', @UserId, 3, 2, 1, DATEADD(day, -3, GETUTCDATE()));

-- Insert sample email templates
INSERT INTO [EmailTemplates] ([Name], [Description], [HtmlContent], [Category], [IsAiGenerated], [UserId], [UsageCount], [LastUsedAt])
VALUES 
    ('Welcome Email', 'Welcome new subscribers', '<h2>Welcome to our community!</h2><p>Hi [FirstName],</p><p>Thank you for joining us. We''re excited to have you on board!</p><p>Best regards,<br/>The Team</p>', 'Onboarding', 0, @UserId, 5, DATEADD(day, -2, GETUTCDATE())),
    ('Product Launch', 'Announce new product launch', '<h2>🚀 New Product Launch!</h2><p>Hi [FirstName],</p><p>We''re thrilled to announce our latest product that will revolutionize your workflow.</p>', 'Product', 1, @UserId, 2, DATEADD(day, -1, GETUTCDATE())),
    ('Newsletter Template', 'Monthly newsletter template', '<h2>Monthly Newsletter</h2><p>Hi [FirstName],</p><p>Here''s what''s happening this month:</p>', 'Newsletter', 0, @UserId, 8, DATEADD(day, -10, GETUTCDATE()));

-- Insert sample campaigns
INSERT INTO [Campaigns] ([Name], [Description], [Subject], [HtmlContent], [Status], [SentAt], [TotalRecipients], [SentCount], [DeliveredCount], [OpenedCount], [ClickedCount], [FromEmail], [FromName], [UserId], [IsAiGenerated])
VALUES 
    ('Welcome Campaign', 'Onboarding series for new subscribers', 'Welcome to our community!', '<h2>Welcome to our community!</h2><p>Hi [FirstName],</p><p>Thank you for joining us. We''re excited to have you on board!</p>', 4, DATEADD(day, -5, GETUTCDATE()), 3, 3, 3, 2, 1, 'noreply@example.com', 'Marketing Team', @UserId, 0),
    ('Product Announcement', 'New product launch campaign', '🚀 Exciting News: Our New Product is Here!', '<h2>🚀 New Product Launch!</h2><p>Hi [FirstName],</p><p>We''re thrilled to announce our latest product that will revolutionize your workflow.</p>', 4, DATEADD(day, -3, GETUTCDATE()), 5, 5, 5, 4, 2, 'noreply@example.com', 'Marketing Team', @UserId, 1),
    ('Monthly Newsletter', 'Regular monthly newsletter', 'Your Monthly Update - March 2024', '<h2>Monthly Newsletter</h2><p>Hi [FirstName],</p><p>Here''s what''s happening this month:</p>', 2, NULL, 0, 0, 0, 0, 0, 'newsletter@example.com', 'Newsletter Team', @UserId, 0);

-- Insert sample contact segments
INSERT INTO [ContactSegments] ([Name], [Description], [Criteria], [ContactCount], [UserId], [AutoUpdate])
VALUES 
    ('High Engagement', 'Contacts with high email engagement', '{"min_open_rate": 0.5, "min_click_rate": 0.2}', 2, @UserId, 1),
    ('Enterprise Customers', 'Large enterprise contacts', '{"company_type": "enterprise", "tags": ["enterprise", "decision-maker"]}', 1, @UserId, 1),
    ('Recent Signups', 'Contacts added in last 30 days', '{"created_within_days": 30}', 5, @UserId, 1);

PRINT 'Database schema created successfully!';
PRINT 'Sample data inserted successfully!';

-- =============================================
-- 7. USEFUL VIEWS FOR REPORTING
-- =============================================

-- Campaign Performance View
CREATE VIEW [dbo].[vw_CampaignPerformance] AS
SELECT 
    c.Id,
    c.Name,
    c.Subject,
    c.Status,
    c.SentAt,
    c.TotalRecipients,
    c.SentCount,
    c.OpenedCount,
    c.ClickedCount,
    c.UnsubscribedCount,
    c.BounceCount,
    CASE 
        WHEN c.SentCount > 0 THEN CAST(c.OpenedCount AS FLOAT) / c.SentCount * 100
        ELSE 0 
    END AS OpenRate,
    CASE 
        WHEN c.SentCount > 0 THEN CAST(c.ClickedCount AS FLOAT) / c.SentCount * 100
        ELSE 0 
    END AS ClickRate,
    CASE 
        WHEN c.SentCount > 0 THEN CAST(c.BounceCount AS FLOAT) / c.SentCount * 100
        ELSE 0 
    END AS BounceRate,
    u.Email AS UserEmail,
    u.CompanyName
FROM Campaigns c
INNER JOIN AspNetUsers u ON c.UserId = u.Id;

-- Contact Engagement View
CREATE VIEW [dbo].[vw_ContactEngagement] AS
SELECT 
    c.Id,
    c.Email,
    c.FirstName,
    c.LastName,
    c.Company,
    c.TotalEmailsReceived,
    c.TotalOpens,
    c.TotalClicks,
    c.LastEngagement,
    c.IsSubscribed,
    c.IsActive,
    CASE 
        WHEN c.TotalEmailsReceived > 0 THEN CAST(c.TotalOpens AS FLOAT) / c.TotalEmailsReceived * 100
        ELSE 0 
    END AS OpenRate,
    CASE 
        WHEN c.TotalEmailsReceived > 0 THEN CAST(c.TotalClicks AS FLOAT) / c.TotalEmailsReceived * 100
        ELSE 0 
    END AS ClickRate,
    u.Email AS UserEmail,
    u.CompanyName
FROM Contacts c
INNER JOIN AspNetUsers u ON c.UserId = u.Id;

PRINT 'Views created successfully!';
PRINT 'AI Marketing Automation Database setup completed!';