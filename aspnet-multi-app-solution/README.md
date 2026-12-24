# Harbor Desk

Harbor Desk is a .NET Framework 4.7.2 ASP.NET Web Forms suite for a fictional warehouse called Pier & Ledger. One Visual Studio solution holds eight web apps plus a shared class library.

## Apps

| App | Project | Path |
| --- | --- | --- |
| Portal | `src/HarborDesk.Portal` | `/Default.aspx` |
| Inventory | `src/HarborDesk.Inventory` | `/inventory/Default.aspx` |
| Orders | `src/HarborDesk.Orders` | `/orders/Default.aspx` |
| Support | `src/HarborDesk.Support` | `/support/Default.aspx` |
| Shipping | `src/HarborDesk.Shipping` | `/shipping/Default.aspx` |
| Vendors | `src/HarborDesk.Vendors` | `/vendors/Default.aspx` |
| Crew | `src/HarborDesk.Crew` | `/crew/Default.aspx` |
| Reports | `src/HarborDesk.Reports` | `/reports/Default.aspx` |

`src/HarborDesk.Core` holds HTML encoding, suite links, and the write guard used by the forms.

The apps keep sample rows in memory so they run without SQL Server. `database/schema.sql` and `database/seed.sql` describe the same warehouse tables.

## Open in Visual Studio

1. Open `HarborDesk.sln` on Windows with .NET Framework 4.7.2 targeting pack.
2. Build the solution.
3. Set any of the eight web projects as the startup project, or start them together.

## Run locally with Mono

```bash
sudo apt-get install mono-devel mono-xsp4
msbuild HarborDesk.sln
bash scripts/run-suite.sh
```

Then open `http://127.0.0.1:43147/Default.aspx`.

On Windows, IIS or IIS Express can host each web project from its folder after a build.
