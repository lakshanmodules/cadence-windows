namespace Cadence.Core.Store;

/// <summary>
/// Schema v1, verbatim from macOS Cadence Store.Schema.
/// Seven tables, two triggers, five indexes. Applied under BEGIN IMMEDIATE.
/// </summary>
public static class Schema
{
    public const int CurrentVersion = 1;

    public static readonly string[] MigrationSql = new[]
    {
        @"
CREATE TABLE IF NOT EXISTS meta (
    key TEXT PRIMARY KEY,
    value TEXT NOT NULL
);

INSERT OR IGNORE INTO meta (key, value) VALUES ('user_version', '1');

CREATE TABLE IF NOT EXISTS events (
    seq INTEGER PRIMARY KEY,
    id TEXT NOT NULL UNIQUE,
    v INTEGER NOT NULL DEFAULT 1,
    at TEXT NOT NULL,
    actor TEXT NOT NULL,
    type TEXT NOT NULL,
    subject TEXT,
    day TEXT NOT NULL DEFAULT '',
    kind TEXT NOT NULL DEFAULT '',
    origin TEXT NOT NULL DEFAULT '',
    data TEXT NOT NULL,
    data_digest TEXT NOT NULL,
    prev TEXT NOT NULL,
    hash TEXT NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS days (
    date TEXT PRIMARY KEY,
    tz TEXT,
    kind TEXT,
    label TEXT,
    first_activity TEXT,
    last_activity TEXT,
    focus TEXT,
    note TEXT,
    on_call TEXT,
    sealed_at TEXT,
    seal_event TEXT,
    updated_seq INTEGER
);

CREATE TABLE IF NOT EXISTS entries (
    id TEXT PRIMARY KEY,
    day TEXT NOT NULL,
    at TEXT NOT NULL,
    actor TEXT NOT NULL,
    type TEXT NOT NULL,
    subject TEXT,
    data TEXT NOT NULL,
    data_digest TEXT NOT NULL,
    origin TEXT NOT NULL,
    export TEXT NOT NULL DEFAULT 'include',
    event_seq INTEGER NOT NULL,
    FOREIGN KEY (event_seq) REFERENCES events(seq)
);

CREATE TABLE IF NOT EXISTS plan_tasks (
    id TEXT PRIMARY KEY,
    day TEXT NOT NULL,
    position INTEGER NOT NULL,
    title TEXT NOT NULL,
    origin TEXT NOT NULL,
    status TEXT NOT NULL DEFAULT 'open',
    reason TEXT,
    reason_note TEXT,
    carried_from TEXT,
    planned_at TEXT,
    resolved_at TEXT,
    resolved_by TEXT,
    slip_reason TEXT,
    event_seq INTEGER NOT NULL,
    FOREIGN KEY (event_seq) REFERENCES events(seq)
);

CREATE TABLE IF NOT EXISTS presence_spans (
    id INTEGER PRIMARY KEY,
    day TEXT NOT NULL,
    start_at TEXT NOT NULL,
    end_at TEXT NOT NULL,
    source TEXT NOT NULL,
    event_seq INTEGER NOT NULL,
    FOREIGN KEY (event_seq) REFERENCES events(seq)
);

CREATE TABLE IF NOT EXISTS genai_sessions (
    id INTEGER PRIMARY KEY,
    day TEXT NOT NULL,
    session_id TEXT NOT NULL,
    started_at TEXT NOT NULL,
    ended_at TEXT,
    model TEXT,
    cost_usd REAL,
    event_seq INTEGER NOT NULL,
    FOREIGN KEY (event_seq) REFERENCES events(seq)
);

CREATE TABLE IF NOT EXISTS genai_usage (
    day TEXT NOT NULL,
    tool TEXT NOT NULL,
    model TEXT NOT NULL,
    source TEXT NOT NULL,
    count INTEGER NOT NULL DEFAULT 0,
    event_seq INTEGER NOT NULL,
    PRIMARY KEY (day, tool, model, source),
    FOREIGN KEY (event_seq) REFERENCES events(seq)
);

-- Triggers: refuse UPDATE/DELETE on events (append-only ledger)
CREATE TRIGGER IF NOT EXISTS events_no_update
BEFORE UPDATE ON events
BEGIN
    SELECT RAISE(ABORT, 'events is append-only');
END;

CREATE TRIGGER IF NOT EXISTS events_no_delete
BEFORE DELETE ON events
BEGIN
    SELECT RAISE(ABORT, 'events is append-only');
END;

-- Indexes
CREATE INDEX IF NOT EXISTS idx_events_id ON events(id);
CREATE INDEX IF NOT EXISTS idx_events_hash ON events(hash);
CREATE INDEX IF NOT EXISTS idx_events_prev ON events(prev);
CREATE INDEX IF NOT EXISTS idx_entries_day ON entries(day);
CREATE INDEX IF NOT EXISTS idx_plan_tasks_day ON plan_tasks(day);
"
    };
}
