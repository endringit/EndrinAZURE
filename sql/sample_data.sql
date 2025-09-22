-- Exempeldata
INSERT INTO Visitors (Name, Email, Company) VALUES
('Anna Andersson', 'anna@example.com', 'Exempel AB'),
('Björn Berg', 'bjorn@example.com', 'Acme');

INSERT INTO Visits (VisitorId, HostEmail, Purpose)
SELECT Id, 'vard@example.com', 'Kundmöte' FROM Visitors WHERE Email='anna@example.com';
