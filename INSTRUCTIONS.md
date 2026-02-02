# ZED-SIEM Integration Project - Development Instructions

## Project Overview

**Goal:** Build an industry-standard SIEM (Security Information and Event Management) integration for an ASP.NET Core Razor Pages portfolio website (zaynedoc.dev). Security events flow via Serilog structured logging from the portfolio app to this ZED-SIEM application.

**Architecture Pattern:** Polyrepo (separate repositories)
```
C:\Users\Divexi\source\repos\
??? WebApp_Portfolio\         # Portfolio website (Phase 1 COMPLETE)
??? ZED-SIEM\                 # This repository (Phase 2 & 3)
??? zaynedoc-deployment\      # Future: Docker Compose orchestration
```

**Why Separate Repos:**
- Independent deployment pipelines
- Clean portfolio showcase for employers/GitHub
- ZED-SIEM can be reused with other applications
- Industry-standard microservices approach

---

## ? PHASE 1 COMPLETE - Portfolio App (WebApp_Portfolio)

### What Was Implemented:

**Core Security Event System:**
- `Models\SecurityEvent.cs` - Event model with enums for EventType and Severity
- `Configuration\SiemSettings.cs` - Configuration class for SIEM connection

**Logging Services:**
- `Services\ISecurityEventLogger.cs` - Interface for security event logging
- `Services\SecurityEventLogger.cs` - Uses ILogger<T> with Serilog structured logging
- `Services\SiemHttpClient.cs` - Custom IHttpClient for Serilog HTTP Sink with API key auth

**Login Cooldown System:**
- `Services\ILoginCooldownService.cs` - Interface
- `Services\LoginCooldownService.cs` - Progressive delays: 3 fails=30s, 4=1min, 5+=5min

**Identity Pages with Security Logging:**
- Login.cshtml.cs - Login success/failure/cooldown events
- LoginWith2fa.cshtml.cs - 2FA success/failure events
- ChangePassword.cshtml.cs - Password changed events
- Disable2fa.cshtml.cs - 2FA disabled events
- EnableAuthenticator.cshtml.cs - 2FA enabled events
- GenerateRecoveryCodes.cshtml.cs - Recovery codes generated events

**Admin Pages with Action Logging:**
- Blog: Create, Edit, Delete
- Projects: Create, Edit, Delete
- Skills: Create, Edit, Delete

### Portfolio App Configuration (appsettings.json):
```json
"Siem": {
  "Enabled": false,
  "EndpointUrl": "",
  "ApiKey": "",
  "ApiKeyHeaderName": "X-API-Key",
  "TimeoutSeconds": 30,
  "RetryAttempts": 3,
  "RetryDelayMilliseconds": 1000,
  "EnableBatching": false,
  "BatchSize": 10,
  "BatchFlushIntervalSeconds": 30,
  "MinimumSeverity": "Info",
  "FallbackToLocalLogging": true
}
```

### Serilog HTTP Sink Configuration (Program.cs):
```csharp
var loggerConfig = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "WebApp_Portfolio")
    .Enrich.WithProperty("MachineName", Environment.MachineName);

// HTTP sink for SIEM (when enabled)
if (siemSettings.Enabled && !string.IsNullOrEmpty(siemSettings.EndpointUrl))
{
    loggerConfig.WriteTo.Http(
        requestUri: siemSettings.EndpointUrl,
        httpClient: new SiemHttpClient(...));
}

// Console + rolling file logging
loggerConfig.WriteTo.Console()
    .WriteTo.File("logs/security-.log", rollingInterval: RollingInterval.Day);
```

### Security Event Model (for reference):
```csharp
public class SecurityEvent
{
    public string EventType { get; set; }      // LoginSuccess, LoginFailure, etc.
    public string Severity { get; set; }       // Info, Warning, Error, Critical
    public string? UserEmail { get; set; }
    public string? IpAddress { get; set; }
    public string? RequestPath { get; set; }
    public string Description { get; set; }
    public bool Success { get; set; }
    public DateTime Timestamp { get; set; }
    public Dictionary<string, object>? Metadata { get; set; }
}

public enum EventType
{
    LoginSuccess, LoginFailure, LoginCooldown,
    TwoFactorSuccess, TwoFactorFailure,
    TwoFactorEnabled, TwoFactorDisabled,
    PasswordChanged, RecoveryCodesGenerated,
    BlogCreated, BlogUpdated, BlogDeleted,
    ProjectCreated, ProjectUpdated, ProjectDeleted,
    SkillCreated, SkillUpdated, SkillDeleted
}

public enum Severity
{
    Info, Warning, Error, Critical
}
```

---

## ?? PHASE 2 - ZED-SIEM Log Ingestion API (THIS REPOSITORY)

### Objective:
Create the API endpoint to receive logs from Serilog HTTP Sink and store them in the database.

### Tasks:

#### 2.1 Create Log Ingestion Endpoint

```
POST /api/v1/logs/ingest
Content-Type: application/json
X-API-Key: {your-api-key}

Body: Array of Serilog CLEF (Compact Log Event Format) events
```

#### 2.2 API Key Authentication Middleware
- Validate `X-API-Key` header against configured API keys
- Return 401 Unauthorized if missing/invalid
- Log authentication attempts (meta: SIEM logging its own security events)

#### 2.3 Request Validation
- Validate JSON structure
- Rate limiting (recommended: 100 requests/minute per API key)
- Request size limits (recommended: 1MB max)

#### 2.4 Parse Serilog CLEF Format

Serilog HTTP Sink sends events in CLEF (Compact Log Event Format):
```json
{
  "@t": "2025-02-02T10:30:00.000Z",
  "@l": "Information",
  "@mt": "SecurityEvent: {EventType}",
  "EventType": "LoginFailure",
  "Severity": "Warning",
  "UserEmail": "test@example.com",
  "IpAddress": "192.168.1.100",
  "RequestPath": "/Identity/Account/Login",
  "Description": "Failed login attempt",
  "Success": false,
  "Application": "WebApp_Portfolio",
  "MachineName": "PROD-SERVER-01"
}
```

**CLEF Field Mapping:**
| CLEF Field | Description | Map To |
|------------|-------------|--------|
| `@t` | Timestamp (ISO 8601) | `timestamp` |
| `@l` | Log Level | `level` |
| `@mt` | Message Template | `message_template` |
| `@m` | Rendered Message | `message` |
| `@x` | Exception | `exception` |
| `*` | Custom Properties | Extract individually + store in `metadata` |

#### 2.5 Database Schema (PostgreSQL)

```sql
-- Main security logs table
CREATE TABLE security_logs (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    timestamp TIMESTAMPTZ NOT NULL,
    level VARCHAR(20) NOT NULL,
    message_template TEXT,
    message TEXT,
    
    -- Extracted security event fields
    event_type VARCHAR(50),
    severity VARCHAR(20),
    user_email VARCHAR(255),
    ip_address VARCHAR(45),
    request_path VARCHAR(500),
    description TEXT,
    success BOOLEAN,
    
    -- Source information
    source_application VARCHAR(100),
    machine_name VARCHAR(100),
    
    -- Flexible storage
    metadata JSONB,
    raw_event JSONB NOT NULL,
    
    -- Audit
    created_at TIMESTAMPTZ DEFAULT NOW(),
    
    -- Exception info (if any)
    exception TEXT
);

-- Performance indexes
CREATE INDEX idx_security_logs_timestamp ON security_logs(timestamp DESC);
CREATE INDEX idx_security_logs_event_type ON security_logs(event_type);
CREATE INDEX idx_security_logs_user_email ON security_logs(user_email);
CREATE INDEX idx_security_logs_severity ON security_logs(severity);
CREATE INDEX idx_security_logs_ip_address ON security_logs(ip_address);
CREATE INDEX idx_security_logs_source ON security_logs(source_application);

-- GIN index for JSONB queries
CREATE INDEX idx_security_logs_metadata ON security_logs USING GIN (metadata);
```

```sql
-- API Keys table for authentication
CREATE TABLE api_keys (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    key_hash VARCHAR(128) NOT NULL,  -- Store hashed, not plaintext
    name VARCHAR(100) NOT NULL,
    description TEXT,
    source_application VARCHAR(100),
    permissions JSONB DEFAULT '["logs:write"]',
    rate_limit_per_minute INT DEFAULT 100,
    is_active BOOLEAN DEFAULT true,
    created_at TIMESTAMPTZ DEFAULT NOW(),
    last_used_at TIMESTAMPTZ,
    expires_at TIMESTAMPTZ
);

CREATE UNIQUE INDEX idx_api_keys_hash ON api_keys(key_hash);
```

#### 2.6 Event Storage Service

```csharp
public interface ILogIngestionService
{
    Task<int> IngestLogsAsync(IEnumerable<ClefEvent> events, string sourceApplication);
}
```

- Batch insert for performance (use `COPY` or multi-value INSERT)
- Transaction handling
- Error logging for failed inserts
- Return count of successfully ingested events

#### 2.7 Response Format

**Success (200 OK):**
```json
{
  "success": true,
  "ingested": 15,
  "failed": 0,
  "message": "Successfully ingested 15 events"
}
```

**Partial Success (207 Multi-Status):**
```json
{
  "success": true,
  "ingested": 13,
  "failed": 2,
  "message": "Ingested 13 events, 2 failed validation",
  "errors": [
    { "index": 3, "error": "Missing required field: @t" },
    { "index": 7, "error": "Invalid timestamp format" }
  ]
}
```

**Authentication Failed (401):**
```json
{
  "success": false,
  "error": "Invalid or missing API key"
}
```

### Phase 2 Deliverables Checklist:
- [ ] `POST /api/v1/logs/ingest` endpoint implemented
- [ ] API key validation middleware
- [ ] CLEF parser service
- [ ] Database migrations for `security_logs` and `api_keys` tables
- [ ] `ILogIngestionService` implementation
- [ ] Unit tests for CLEF parsing
- [ ] Integration test with sample Serilog output
- [ ] Can query stored events via database

---

## ?? PHASE 3 - Detection Engine & Alerting

### Objective:
Process incoming events in real-time and generate alerts based on configurable detection rules.

### Tasks:

#### 3.1 Detection Rules Schema

```sql
CREATE TABLE detection_rules (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name VARCHAR(200) NOT NULL,
    description TEXT,
    
    -- Matching criteria
    event_types VARCHAR(50)[] NOT NULL,  -- Array of event types to match
    condition_json JSONB NOT NULL,        -- Complex conditions
    
    -- Time-based detection
    time_window_minutes INT,              -- For threshold-based rules
    threshold_count INT,                  -- Trigger after N events
    group_by_fields VARCHAR(50)[],        -- Group by user, IP, etc.
    
    -- Alert configuration
    severity VARCHAR(20) NOT NULL,
    alert_title_template TEXT NOT NULL,
    alert_description_template TEXT,
    
    -- State
    enabled BOOLEAN DEFAULT true,
    created_at TIMESTAMPTZ DEFAULT NOW(),
    updated_at TIMESTAMPTZ DEFAULT NOW()
);
```

#### 3.2 Example Detection Rules

```json
// Brute Force Detection
{
  "name": "Brute Force Login Attempt",
  "event_types": ["LoginFailure"],
  "condition_json": {},
  "time_window_minutes": 5,
  "threshold_count": 5,
  "group_by_fields": ["ip_address"],
  "severity": "High",
  "alert_title_template": "Brute Force Detected from {ip_address}",
  "alert_description_template": "{count} failed login attempts in {time_window} minutes"
}

// Impossible Travel
{
  "name": "Impossible Travel",
  "event_types": ["LoginSuccess"],
  "condition_json": {
    "type": "geo_distance",
    "max_speed_kmh": 1000
  },
  "time_window_minutes": 60,
  "threshold_count": 2,
  "group_by_fields": ["user_email"],
  "severity": "Critical"
}

// Admin Action After Hours
{
  "name": "After Hours Admin Activity",
  "event_types": ["BlogCreated", "BlogUpdated", "BlogDeleted", "ProjectCreated", "ProjectUpdated", "ProjectDeleted"],
  "condition_json": {
    "type": "time_of_day",
    "outside_hours": { "start": "09:00", "end": "18:00" },
    "timezone": "America/New_York"
  },
  "severity": "Medium"
}
```

#### 3.3 Alerts Schema

```sql
CREATE TABLE alerts (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    rule_id UUID REFERENCES detection_rules(id),
    
    -- Alert details
    title VARCHAR(500) NOT NULL,
    description TEXT,
    severity VARCHAR(20) NOT NULL,
    
    -- Context
    triggered_by_events UUID[],           -- References to security_logs.id
    context_json JSONB,                   -- Additional context data
    
    -- State management
    status VARCHAR(20) DEFAULT 'open',    -- open, acknowledged, resolved, false_positive
    assigned_to VARCHAR(255),
    
    -- Timestamps
    triggered_at TIMESTAMPTZ DEFAULT NOW(),
    acknowledged_at TIMESTAMPTZ,
    resolved_at TIMESTAMPTZ,
    
    -- Notes
    resolution_notes TEXT
);

CREATE INDEX idx_alerts_status ON alerts(status);
CREATE INDEX idx_alerts_severity ON alerts(severity);
CREATE INDEX idx_alerts_triggered_at ON alerts(triggered_at DESC);
```

#### 3.4 Detection Engine Service

```csharp
public interface IDetectionEngine
{
    Task ProcessEventAsync(SecurityLogEntity log);
    Task<IEnumerable<Alert>> EvaluateRulesAsync(SecurityLogEntity log);
}
```

- Process events as they're ingested (or via background job)
- Maintain sliding window state (Redis recommended for production)
- Generate alerts when rules match

#### 3.5 Alert Notification Channels

```sql
CREATE TABLE notification_channels (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name VARCHAR(100) NOT NULL,
    type VARCHAR(50) NOT NULL,  -- email, slack, webhook, discord
    config_json JSONB NOT NULL,
    enabled BOOLEAN DEFAULT true
);

CREATE TABLE rule_notifications (
    rule_id UUID REFERENCES detection_rules(id),
    channel_id UUID REFERENCES notification_channels(id),
    PRIMARY KEY (rule_id, channel_id)
);
```

### Phase 3 Deliverables Checklist:
- [ ] Detection rules CRUD API
- [ ] Detection engine service
- [ ] Alerts table and API
- [ ] At least 3 built-in detection rules
- [ ] Alert dashboard UI (optional for MVP)
- [ ] Email notification channel
- [ ] Webhook notification channel

---

## ?? PHASE 4 - Dashboard & Visualization (Future)

- Real-time event stream (SignalR/WebSocket)
- Event search and filtering
- Alert management UI
- Detection rule builder UI
- Security metrics and charts
- User management

---

## Testing the Integration

### 1. Start ZED-SIEM API
```bash
cd ZED-SIEM
dotnet run
```

### 2. Configure Portfolio App
Update `WebApp_Portfolio/appsettings.Development.json`:
```json
"Siem": {
  "Enabled": true,
  "EndpointUrl": "https://localhost:5001/api/v1/logs/ingest",
  "ApiKey": "your-generated-api-key",
  "ApiKeyHeaderName": "X-API-Key"
}
```

### 3. Test with curl
```bash
curl -X POST https://localhost:5001/api/v1/logs/ingest \
  -H "Content-Type: application/json" \
  -H "X-API-Key: your-api-key" \
  -d '[{"@t":"2025-01-15T10:30:00Z","@l":"Information","@mt":"SecurityEvent: {EventType}","EventType":"LoginSuccess","UserEmail":"test@example.com"}]'
```

### 4. Trigger Real Events
- Start portfolio app
- Attempt login (success/failure)
- Check ZED-SIEM database for ingested events

---

## Repository Links

- **Portfolio App**: https://github.com/zaynedoc/WebApp_Portfolio
- **ZED-SIEM**: (this repository)

---

## Notes for Development

1. **Database**: PostgreSQL recommended for JSONB support and performance
2. **Caching**: Consider Redis for detection engine state (sliding windows)
3. **Queue**: For high-volume, consider message queue (RabbitMQ) between ingestion and detection
4. **Testing**: Use Serilog's `TestCorrelator` package for integration tests
5. **Security**: Hash API keys, use HTTPS, implement rate limiting

---

*Last Updated: Phase 1 Complete, Ready for Phase 2*
