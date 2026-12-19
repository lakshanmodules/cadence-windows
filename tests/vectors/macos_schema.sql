-- macOS Cadence cadence.db schema (pinned at ashwingopalsamy/Cadence b720f224d4eee5b8f86fed16e295df8359684be5)
-- This is the canonical schema that the Windows port must match table-for-table, column-for-column.

CREATE TABLE IF NOT EXISTS schema_version (
    version INTEGER PRIMARY KEY
);

CREATE TABLE IF NOT EXISTS ledger (
    id INTEGER PRIMARY KEY,
    day TEXT NOT NULL,
    prev_hash INTEGER NOT NULL,
    event_hash INTEGER NOT NULL,
    occurred_at INTEGER NOT NULL,
    actor_id TEXT,
    actor_type TEXT,
    actor_name TEXT,
    type TEXT NOT NULL,
    payload_json TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS idx_ledger_day ON ledger(day);
CREATE INDEX IF NOT EXISTS idx_ledger_occurred_at ON ledger(occurred_at);
CREATE INDEX IF NOT EXISTS idx_ledger_type ON ledger(type);

CREATE TABLE IF NOT EXISTS plan_tasks (
    id TEXT PRIMARY KEY,
    day TEXT NOT NULL,
    description TEXT NOT NULL,
    ticket TEXT,
    status TEXT NOT NULL DEFAULT 'open',
    reason TEXT,
    slip_reason TEXT,
    created_at INTEGER NOT NULL
);

CREATE INDEX IF NOT EXISTS idx_plan_tasks_day ON plan_tasks(day);

CREATE TABLE IF NOT EXISTS presence_spans (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    day TEXT NOT NULL,
    started_at INTEGER NOT NULL,
    ended_at INTEGER NOT NULL,
    source TEXT NOT NULL DEFAULT ''
);

CREATE INDEX IF NOT EXISTS idx_presence_spans_day ON presence_spans(day);
