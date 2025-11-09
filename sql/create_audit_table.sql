-- Run on your LocalDB instance (adjust DB name if needed)
IF DB_ID('AuditDb') IS NULL
BEGIN
    CREATE DATABASE AuditDb;
END
GO
USE AuditDb;
GO
CREATE TABLE dbo.AuditLogs
(
    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    CorrelationId UNIQUEIDENTIFIER NOT NULL,
    UserId NVARCHAR(128) NULL,
    UserName NVARCHAR(256) NULL,
    [Timestamp] DATETIMEOFFSET NOT NULL,
    HttpMethod NVARCHAR(10) NOT NULL,
    [Route] NVARCHAR(512) NULL,
    [Controller] NVARCHAR(256) NULL,
    [Action] NVARCHAR(256) NULL,
    [Module] NVARCHAR(256) NULL,
    [EntityName] NVARCHAR(256) NULL,
    EntityId NVARCHAR(128) NULL,
    [Operation] NVARCHAR(32) NOT NULL,
    StatusCode INT NULL,
    ClientIp NVARCHAR(64) NULL,
    RequestBody NVARCHAR(MAX) NULL,
    ResponseBody NVARCHAR(MAX) NULL,
    BeforeState NVARCHAR(MAX) NULL,
    AfterState NVARCHAR(MAX) NULL
);
CREATE INDEX IX_AuditLogs_Timestamp ON dbo.AuditLogs([Timestamp]);
CREATE INDEX IX_AuditLogs_UserId ON dbo.AuditLogs([UserId]);
GO
