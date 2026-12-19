# Database backups

Full backup of the TicketHub database (`Market2026`), made with `BACKUP DATABASE`, zipped.
It contains the schema with the migration history, the seeded demo accounts and the demo events.

## Restore

1. Unzip the archive. You get one `.bak` file.
2. In SQL Server Management Studio: right click on Databases, Restore Database, Device, choose the `.bak` file, OK.
   Or with T-SQL (replace the path):

```sql
RESTORE DATABASE [Market2026]
FROM DISK = N'C:\path\to\Market2026.bak'
WITH REPLACE;
```

3. Set the connection string with user-secrets (see the main README, "Configuration and secrets") and run the backend.

The demo accounts are listed in the main README.