# Miner Search

[Русский](README.ru.md) | English | [Chinese](README.cn.md) | [Español](README.es.md)

This program is designed to find and destroy hidden miners.
It is an auxiliary tool for searching suspicious files, directories, processes, etc. and is NOT an antivirus.

> [!CAUTION]
> ### Antivirus may mistakenly treat this application as malware. Please do not create issues about this.

## Update news is now on Telegram!
## https://t.me/MinerSearch_blog
## ⬇ ![Download latest version](https://github.com/BlendLog/MinerSearch/releases/latest)
### NET Framework 4.8 is required

![GitHub Downloads (all assets, latest release)](https://img.shields.io/github/downloads/BlendLog/MinerSearch/latest/total?logoColor=AA00F0&color=Navy)

> [!CAUTION]
> ### Windows 7 is outdated. MinerSearch development for this OS has been discontinued.

Version v1.5.0.0

- Completely new interface: a main window with Scan, Results, Quarantine, Settings and About sections
- Three scan modes — quick, full and selective; the selective mode exposes stages, depth, folder and additional options
- Stage-based progress with the current object, live threat counters and a Stop button that ends the scan correctly
- Unknown-threat review inside the main window: per-item actions, continue with recommended ones or skip all
- Quarantine in the main window: files, scheduled tasks, services and registry entries with restore and delete
- Settings (language, statistics, automatic decisions, EULA) and an About page with the device ID
- Reboot button on the Results page when some objects are scheduled for deletion after a reboot
- Improved detection of COM component hijacking
- Added content analysis of PowerShell scripts launched by scheduled tasks
- Extended startup, scheduled-task and service checks — fewer misses when malware masquerades as system components
- Updated lists of known malicious directories and files
- Improved executable and digital signature checks, including non-standard builds
- More reliable cleanup: closing holder processes with critical-process protection, ACL reset and reboot-pending deletion
- Fewer false positives on legitimate services and scheduled tasks
- Correct statuses for skipped and neutralized objects in the results table
- A separate log per scan; profile paths and account names are removed before the log is uploaded

--------------------------------------------

## How to use

Completely unzip the archive with the program into a separate folder and run MinerSearch.exe. Administrator rights are required for full functionality.

The main window has five sections: Scan, Results, Quarantine, Settings and About. The Scan page offers three modes: quick, full (all local drives) and selective, where you can choose the folder, depth and scan stages. During a scan the page shows the current stage, the current object and threat counters; the Stop button interrupts the scan and correctly finalizes already suspended processes.

If unknown threats are found, the Threat Review page opens in the same window. For each item you can select an action (Cure, Quarantine, Delete, Terminate, Disable, Skip) or set a single action for all items. "Apply" applies the selected actions, "Continue with recommended" restores the actions chosen by the analyzers, and "Skip all" leaves every object untouched. Automatic decision acceptance can be enabled in Settings or with the -norev parameter.

The Results page shows the summary and the list of objects; from there you can open the log, the reports folder and the quarantine, and reboot the computer when needed. Quarantine stores files, scheduled tasks, services and registry entries: they can be restored (files to the original location or to a chosen folder) or deleted. The About page shows the version and the device ID.

----------------
How to switch language in the app?

Open Settings and choose the language in the "Interface language" list. The choice is saved to language.cfg next to the executable; the file can also be edited manually (RU or EN).

----------------

The application also supports additional launch parameters (listed below). To use them, you should:
1) Run the command line (cmd) as administrator
2) Hold Shift and right-click on the application - select "Copy as path"
3) Paste the path into the command line and add the necessary parameters* after a space

Additional launch parameters (usually not required):

| Short Option | Long Option | Description |
|:---|:---|:---|
| `-h` | `--help` | Show this help message |
| `-a` | `--accept-eula` | Accept the End-User License Agreement (EULA) |
| `-nl` | `--no-logs` | Do not write logs to a file |
| `-nwmi` | `--no-scan-wmi` | Do not check WMI integrity and/or event subscriptions |
| `-nr` | `--no-runtime` | Do not scan processes (only directories, files, registry keys, etc.) |
| `-nse` | `--no-services` | Skip scanning services |
| `-nst` | `--no-scan-tasks` | Skip scanning scheduler tasks |
| `-nsu` | `--no-scan-users` | Skip scanning user profiles |
| `-nss` | `--no-signature-scan` | Skip signature scanning of files |
| `-nsr` | `--no-scan-registry` | Skip scanning system registry |
| `-nrc` | `--no-rootkit-check` | Do not check for rootkit presence |
| `-nch` | `--no-check-hosts` | Skip checking the hosts file |
| `-nfw` | `--no-firewall` | Skip scanning firewall rules |
| `-nfs` | `--no-file-system` | Skip scanning system-wide files and directories |
| `-nshs` | `--no-shell-startup` | Skip scanning shell startup entries |
| `-cm` | `--console-mode` | Activate console mode without dialog boxes |
| `-p` | `--pause` | Pause before cleanup |
| `-ret` | `--remove-empty-tasks` | Remove task from Task Scheduler if its application file does not exist |
| `-so` | `--scan-only` | Display malicious or suspicious objects, but do not perform treatment |
| `-fs` | `--full-scan` | Add all other local drives for signature scanning |
| `-f` | `--force` | Used to suppress confirmation prompts for potentially dangerous functions |
| `-s` | `--select` | Scan only the selected directory, including subdirectories |
| `-s=` | `--select= <path>` | Same as `--select (-s)`. Where `<path>` specifies the directory path to scan |
| `-si` | `--silent` | Enables silent (background) mode without dialog boxes. The application switches to background mode, messages are not displayed, but are still written to the log. Incompatible with `--select` or `--winpemode` parameters. |
| `-d=` | `--depth=<num>` | Where `<num>` is the maximum search depth level. Example usage: `-d=5` (default is 8, maximum is 16) |
| `-v` | `--verbose` | Outputs detailed information about processes to the console, and also disables the filter for lines with files not recognized as malicious. May increase log file size. |
| `-w` | `--winpemode` | Starts scanning in WinPE mode (without scanning processes, registry, firewall rules, services, scheduler tasks) |
| `-q` | `--open-quarantine` | Open the Quarantine section of the main window (console list with `-cm`) |
| `-res=` | `--restore= <list>` | Restore items (files, tasks, services, registry entries) from quarantine in console mode (e.g., `-res= 1,2,3`). Requires `-f`. Use `-q -cm` to view the list. |
| `-del=` | `--delete= <list>` | Delete items from quarantine in console mode (e.g., `-del= 1,2,3`). Use `-q -cm` to view the list. |
| `-norev` | `--no-review-interact` | Skip the Threat Review page; recommended actions are applied automatically to unknown threats |

* Not necessarily in strict order
----------------------------

Symbols in logs

| Hint | Description |
|-----------|----------|
|    [!] | Minor warning |
|   [!!] | Warning worth paying attention to |
|  [!!!] | Threat detected |
| [!!!!] | Rootkit detected |
|  [Reg] | Scanning registry key(s) |
|    [+] | Successful completion of action (treatment, removal, etc.) |
|    [x] | Error |
|  [xxx] | Critical error: for example, when running in a sandbox |
|    [#] | Status |
|    [.] | Description |
|    [_] | Unblocking directory and deleting if empty |
|    [i] | Info |
|    [$] | Scan elapsed time |

----------------------------

## Screenshots
Three scan modes and scan stage selection
<img width="1400" height="900" alt="scan" src="https://github.com/user-attachments/assets/a497bb6d-ef8d-426e-b059-7ea6e701cd54" />

Scan results: found and neutralized objects
<img width="1400" height="900" alt="results" src="https://github.com/user-attachments/assets/b3bc0b72-8981-42fd-823d-53487092006c" />
