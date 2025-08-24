15.VideojetControl:
This program is a Windows application written in C# designed to communicate with VideoJet 1580+ printers via TCP/IP.
It provides tools to manage print jobs, edit job fields, monitor printer status, and open printer interfaces through shortcuts.
The system supports up to 9 printers simultaneously, with configurable IP and port settings.



Features:
- **Multi-Printer Connection**  
  - Supports up to 9 VideoJet printers.  
  - Configurable IP and Port settings via the settings tab.  

- **Job Management**  
  - Retrieve and list jobs from the printer (`GJL`).  
  - Display job fields (`GJF`).  
  - Edit specific fields (`DD`, `MON`, `YEAR`).  
  - Field format validation:  
    - `DD` → 01–30  
    - `MON` → JAN–DEC  
    - `YEAR` → 4-digit year  

- **Variable Loading & Job Sending**  
  - Prepare job variables using syntax:  
    ```
    SLA|[JOB]|DD=DD/MON/YEAR | DD=DD/MON/YEAR <CR>
    ```
  - Select which printers to send jobs to.  
  - Send jobs in parallel or sequentially.  

- **Printer Status Monitoring**  
  - Query printer status using `SST` command.  
  - Display printer status with color codes:  
    - 🔴 Shutdown (0)  
    - 🔵 Starting up (1)  
    - 🟡 Shutting down (2)  
    - 🟢 Running (3)  
    - ⚪ Offline (4)  

- **Printer Screen Access**  
  - Open via Google Chrome shortcut.  
  - Open via RealVNC shortcut.  
  - Open `.html` site (1580+ only).  

- **TCP/IP Communication Log**  
  - Logs all TCP/IP commands and responses.  
  - Useful for debugging and monitoring communication.



System Requirements:
- Windows 10+
- .NET Framework 4.8 Runtime
- Visual Studio 2022 (with .NET desktop development workload)



Installation:



Dependencies:



Notes:
