-- a) list PENDING transfers older than 1 hour, with customer and recipient names;
SELECT  customers.name AS Sender, recipients.name AS Receiver, transfers.status
FROM transfers
INNER JOIN customers ON transfers.customer_id = customers.id
INNER JOIN recipients ON transfers.recipient_id = recipients.id
WHERE status = 'PENDING' AND ((JULIANDAY(DATETIME('now', 'localtime')) - JULIANDAY(created_at)) * 86400) > 3600;

 
-- SELECT ((JULIANDAY(DATETIME('now', 'localtime')) - JULIANDAY(created_at)) * 86400) / 60 FROM transfers;

-- (b) show the total amount and total fees per customer for this month, highest first; 
SELECT customer_id, SUM(amount) AS "Total Amount", SUM(fee) AS "TOTAL FEES"
FROM transfers
GROUP BY customer_id
ORDER BY "Total Amount" DESC;

-- (c) list customers who have never sent a transfer.
SELECT id
FROM customers
WHERE id NOT IN (SELECT customer_id FROM transfers);