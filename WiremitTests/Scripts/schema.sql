CREATE TABLE IF NOT EXISTS customers(
    id INTEGER PRIMARY KEY, 
    name TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS recipients(
    id INTEGER PRIMARY KEY, 
    name TEXT NOT NULL,
    customer_id INTEGER UNIQUE REFERENCES customers(id)
);
CREATE TABLE IF NOT EXISTS transfers(
    id TEXT PRIMARY KEY, 
    customer_id INTEGER REFERENCES customers(id), 
    recipient_id INTEGER REFERENCES recipients(id), 
    amount REAL CHECK(amount >= 10 AND amount <= 1000),
    fee REAL,
    -- fee REAL CHECK(fee = amount * 0.03 OR fee = 2),
    total REAL,
    status TEXT CHECK (status IN ('PENDING', 'PAID', 'FAILED', 'CANCELLED')),
    created_at TEXT
);

INSERT INTO customers
                VALUES (1, 'Nyasha'),
                       (2, 'Rutendo'),
                       (3, 'Anesu'),
                       (4, 'Jo');

INSERT INTO recipients
                VALUES (1, 'Jane', 1),
                       (2, 'John', 2),
                       (3, 'Jim', 3),
                       (4, 'Sean', 4);

 