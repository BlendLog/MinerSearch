using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using static Win32Wrapper.NativeServiceController;

namespace Win32Wrapper
{
    public class Native
    {
        [DllImport("advapi32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool OpenProcessToken(IntPtr ProcessHandle, uint DesiredAccess, out IntPtr TokenHandle);

        [DllImport("advapi32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetTokenInformation(IntPtr tokenHandle, int tokenInformationClass, IntPtr tokenInformation, int tokenInformationLength, out int returnLength);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern int GetPackageFullName(IntPtr hProcess, ref uint packageFullNameLength, IntPtr packageFullName);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool CloseHandle(IntPtr hObject);

        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool LookupPrivilegeValue(string lpSystemName, string lpName, out LUID lpLuid);

        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool AdjustTokenPrivileges(IntPtr tokenHandle, bool disableAllPrivileges, ref TOKEN_PRIVILEGES newState, uint bufferLength, IntPtr previousState, IntPtr returnLength);

        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool PrivilegeCheck(IntPtr ClientToken, ref PRIVILEGE_SET RequiredPrivileges, out bool pfResult);

        [DllImport("kernel32.dll")]
        public static extern IntPtr OpenThread(ThreadAccess dwDesiredAccess, bool bInheritHandle, uint dwThreadId);

        [DllImport("kernel32.dll")]
        public static extern uint SuspendThread(IntPtr hThread);

        [DllImport("kernel32.dll")]
        public static extern uint ResumeThread(IntPtr hThread);

        [DllImport("ntdll.dll", SetLastError = true)]
        public static extern int NtSetInformationProcess(IntPtr hProcess, int processInformationClass, ref int processInformation, int processInformationLength);

        [DllImport("ntdll.dll")]
        public static extern int NtQueryInformationProcess(IntPtr processHandle, int processInformationClass, ref PROCESS_BASIC_INFORMATION processInformation, int processInformationLength, out int returnLength);

        [DllImport("ntdll.dll")]
        public static extern int NtQueryInformationProcess(IntPtr processHandle, int processInformationClass, ref int processInformation, int processInformationLength, out int returnLength);

        [DllImport("kernel32.dll")]
        public static extern IntPtr OpenProcess(int access, bool inheritHandle, int processId);

        [DllImport("shell32.dll", CharSet = CharSet.Auto)]
        public static extern int SHGetKnownFolderPath(ref Guid id, int flags, IntPtr token, out IntPtr path);

        [DllImport("user32.dll")]
        public static extern int GetSystemMetrics(int nIndex);

        [DllImport("kernel32.dll")]
        public static extern IntPtr CreateToolhelp32Snapshot(uint dwFlags, uint th32ProcessID);

        [DllImport("kernel32.dll")]
        public static extern bool Process32First(IntPtr hSnapshot, ref PROCESSENTRY32 lppe);

        [DllImport("kernel32.dll")]
        public static extern bool Process32Next(IntPtr hSnapshot, ref PROCESSENTRY32 lppe);

        [DllImport("iphlpapi.dll", SetLastError = true)]
        public static extern int GetExtendedTcpTable(IntPtr pTcpTable, ref int dwOutBufLen, bool sort, int ipVersion, TcpTableClass tblClass, int reserved);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr GetStdHandle(int nStdHandle);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern IntPtr LoadIcon(IntPtr hInstance, IntPtr lpIconName);

        [DllImport("user32.dll", EntryPoint = "GetClassLong")]
        public static extern uint GetClassLong32(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "GetClassLongPtr")]
        public static extern IntPtr GetClassLong64(IntPtr hWnd, int nIndex);

        [DllImport("kernel32.dll")]
        public static extern void GetNativeSystemInfo(ref SYSTEM_INFO lpSystemInfo);

        [DllImport("Netapi32.dll", CharSet = CharSet.Unicode)]
        public static extern int NetUserEnum(string servername, int level, int filter, out IntPtr bufptr, int prefmaxlen, out int entriesread, out int totalentries, ref int resume_handle);

        [DllImport("Netapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern int NetUserDel(string serverName, string userName);

        [DllImport("Netapi32.dll", SetLastError = true)]
        public static extern int NetApiBufferFree(IntPtr Buffer);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr GetCurrentProcess();

        [DllImport("kernel32.dll")]
        public static extern IntPtr GetConsoleWindow();

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool AttachConsole(int dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool AllocConsole();

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool FreeConsole();

        [DllImport("kernel32.dll")]
        public static extern uint GetConsoleOutputCP();

        [DllImport("kernel32.dll")]
        public static extern uint GetConsoleCP();

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern uint GetFileType(IntPtr hFile);

        public const int ATTACH_PARENT_PROCESS = -1;
        public const uint FILE_TYPE_UNKNOWN = 0;
        public const uint FILE_TYPE_DISK = 1;
        public const uint FILE_TYPE_CHAR = 2;
        public const uint FILE_TYPE_PIPE = 3;

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        public static extern bool ShowWindowAsync(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        public static extern bool AllowSetForegroundWindow(uint dwProcessId);

        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern bool IsIconic(IntPtr hWnd);

        public const uint ASFW_ANY = 0xFFFFFFFF;
        public const int SW_HIDE = 0;
        public const int SW_SHOW = 5;
        public const int SW_MINIMIZE = 6;
        public const int SW_RESTORE = 9;


        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct USER_INFO_0
        {
            public string Username;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern uint GetFileAttributes(string lpFileName);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetFileAttributesEx(string lpFileName, GET_FILEEX_INFO_LEVELS fInfoLevelId, out WIN32_FILE_ATTRIBUTE_DATA lpFileInformation);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern SafeFileHandle CreateFile(string lpFileName, [MarshalAs(UnmanagedType.U4)] FileAccess dwDesiredAccess, [MarshalAs(UnmanagedType.U4)] FileShare dwShareMode, IntPtr lpSecurityAttributes, [MarshalAs(UnmanagedType.U4)] FileMode dwCreationDisposition, [MarshalAs(UnmanagedType.U4)] FileAttributes dwFlagsAndAttributes, IntPtr hTemplateFile);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern IntPtr CreateFile(string lpFileName, uint dwDesiredAccess, uint dwShareMode, IntPtr lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, IntPtr hTemplateFile);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool DeviceIoControl(IntPtr hDevice, uint dwIoControlCode, IntPtr lpInBuffer, uint nInBufferSize, byte[] lpOutBuffer, uint nOutBufferSize, out uint lpBytesReturned, IntPtr lpOverlapped);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetFileAttributes(string lpFileName, [MarshalAs(UnmanagedType.U4)] FileAttributes dwFileAttributes);

        [StructLayout(LayoutKind.Sequential)]
        public struct WIN32_FILE_ATTRIBUTE_DATA
        {
            public uint dwFileAttributes;
            public System.Runtime.InteropServices.ComTypes.FILETIME ftCreationTime;
            public System.Runtime.InteropServices.ComTypes.FILETIME ftLastAccessTime;
            public System.Runtime.InteropServices.ComTypes.FILETIME ftLastWriteTime;
            public uint nFileSizeHigh;
            public uint nFileSizeLow;
        }

        public enum GET_FILEEX_INFO_LEVELS
        {
            GetFileExInfoStandard,
            GetFileExMaxInfoLevel
        }

        public const uint FILE_ATTRIBUTE_DIRECTORY = 0x00000010;

        public const uint FSCTL_GET_REPARSE_POINT = 0x000900A8;
        public const uint IO_REPARSE_TAG_SYMLINK = 0xA000000C;
        public const uint IO_REPARSE_TAG_MOUNT_POINT = 0xA0000003;
        public const uint IO_REPARSE_TAG_APPEXECLINK = 0x8000001B;

        public const int MAXIMUM_REPARSE_DATA_BUFFER_SIZE = 16 * 1024;


        public const uint GENERIC_READ = 0x80000000;
        public const uint FILE_SHARE_READ = 0x00000001;
        public const uint FILE_SHARE_WRITE = 0x00000002;
        public const uint FILE_SHARE_DELETE = 0x00000004;

        public const uint OPEN_EXISTING = 3;

        public const uint FILE_FLAG_OPEN_REPARSE_POINT = 0x00200000;
        public const uint FILE_FLAG_BACKUP_SEMANTICS = 0x02000000;

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool DeleteFile(string lpFileName);

        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern int SetNamedSecurityInfo(string pObjectName, int objectType, int securityInfo, IntPtr psidOwner, IntPtr psidGroup, IntPtr pDacl, IntPtr pSacl);

        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool InitializeAcl(IntPtr pAcl, int nAclLength, int dwAclRevision);

        public const int SE_FILE_OBJECT = 1;
        public const int OWNER_SECURITY_INFORMATION = 0x00000001;
        public const int DACL_SECURITY_INFORMATION = 0x00000004;
        public const int UNPROTECTED_DACL_SECURITY_INFORMATION = 0x20000000;
        public const int ACL_REVISION = 2;
        public const int ACL_SIZE = 1024;

        [DllImport("psapi.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool EnumProcesses([Out] uint[] processIds, int size, [Out] out int bytesReturned);

        [DllImport("psapi.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool EnumProcessModulesEx(IntPtr hProcess, [Out] IntPtr[] lphModule, uint cb, [Out] out uint lpcbNeeded, uint dwFilterFlag);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, [Out] byte[] lpBuffer, int dwSize, IntPtr lpNumberOfBytesRead);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, [Out] byte[] lpBuffer, int dwSize, out int lpNumberOfBytesRead);

        [DllImport("psapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern uint GetModuleFileNameEx(IntPtr hProcess, IntPtr hModule, [Out] StringBuilder lpFilename, [In][MarshalAs(UnmanagedType.U4)] int nSize);

        [DllImport("psapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern uint GetMappedFileName(
            IntPtr hProcess,
            IntPtr lpv, // Address in the process
            [Out] StringBuilder lpFilename,
            [In][MarshalAs(UnmanagedType.U4)] int nSize
        );

        [DllImport("ntdll.dll")]
        public static extern int NtQuerySystemInformation(
            int SystemInformationClass,
            IntPtr SystemInformation,
            int SystemInformationLength,
            ref int ReturnLength);

        [DllImport("ntdll.dll", CharSet = CharSet.Unicode)]
        public static extern int NtQueryObject(
            IntPtr ObjectHandle,
            int ObjectInformationClass,
            IntPtr ObjectInformation,
            int ObjectInformationLength,
            ref int ReturnLength);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr OpenProcess(uint processAccess, bool bInheritHandle, int processId);

        [StructLayout(LayoutKind.Sequential)]
        public struct SYSTEM_HANDLE_INFORMATION
        {
            public int ProcessId;
            public byte ObjectTypeNumber;
            public byte Flags;
            public ushort Handle;
            public IntPtr Object;
            public uint GrantedAccess;
        }

        public const int SystemHandleInformation = 16;
        public const int ObjectNameInformation = 1;
        public const uint DUPLICATE_SAME_ACCESS = 0x0002;


        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern int LsaOpenPolicy(ref LSA_OBJECT_ATTRIBUTES ObjectAttributes, ref UNICODE_STRING SystemName, int AccessMask, out IntPtr PolicyHandle);

        [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern int LsaAddAccountRights(IntPtr PolicyHandle, IntPtr AccountSid, UNICODE_STRING[] UserRights, int CountOfRights);

        [DllImport("advapi32.dll")]
        public static extern int LsaClose(IntPtr PolicyHandle);

        [DllImport("advapi32.dll")]
        public static extern int LsaNtStatusToWinError(int status);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool LookupAccountName(string lpSystemName, string lpAccountName, IntPtr Sid, ref int cbSid, System.Text.StringBuilder ReferencedDomainName, ref int cchReferencedDomainName, out int peUse);

        [DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern bool LookupAccountSid(string lpSystemName, IntPtr Sid, StringBuilder Name, ref int cchName, StringBuilder ReferencedDomainName, ref int cchReferencedDomainName, out int peUse);

        [DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern bool ConvertStringSidToSid(string StringSid, out IntPtr Sid);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr LocalFree(IntPtr hMem);

        [StructLayout(LayoutKind.Sequential)]
        public struct LSA_OBJECT_ATTRIBUTES
        {
            public int Length;
            public IntPtr RootDirectory;
            public IntPtr ObjectName;
            public int Attributes;
            public IntPtr SecurityDescriptor;
            public IntPtr SecurityQualityOfService;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct UNICODE_STRING
        {
            public ushort Length;
            public ushort MaximumLength;
            public IntPtr Buffer;
        }

        [DllImport("advapi32.dll", CharSet = CharSet.Auto)]
        public static extern int RegOpenKeyEx(IntPtr hKey, string subKey, int ulOptions, int samDesired, out IntPtr hkResult);

        [DllImport("Advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern uint RegOpenKeyEx(IntPtr hKey, string lpSubKey, uint ulOptions, int samDesired, ref IntPtr phkResult);

        [DllImport("Advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern uint RegCreateKeyEx(IntPtr hKey, string lpSubKey, int Reserved, string lpClass, uint dwOptions, int samDesired, IntPtr lpSecurityAttributes, out IntPtr phkResult, out uint lpdwDisposition);


        [DllImport("advapi32.dll", EntryPoint = "RegDeleteTreeW", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern int RegDeleteTree(IntPtr hKey, string lpSubKey);

        public const int HKEY_CLASSES_ROOT = unchecked((int)0x80000000);
        public const int HKEY_CURRENT_USER = unchecked((int)0x80000001);
        public const int HKEY_LOCAL_MACHINE = unchecked((int)0x80000002);

        public const int KEY_READ = 0x20019;
        public const int KEY_WRITE = 0x20006;
        public const int KEY_WOW64_64KEY = 0x0100;
        public const int KEY_ENUMERATE_SUB_KEYS = 0x0008;
        public const int WRITE_OWNER = 0x00080000;
        public const int WRITE_DAC = 0x00040000;
        public const int DELETE = 0x00010000;
        public const int READ_CONTROL = 0x00020000;
        public const int KEY_ALL_ACCESS = 0xF003F;

        [DllImport("Advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern uint RegCloseKey(IntPtr hKey);

        public const int TOKEN_ASSIGN_PRIMARY = 0x1;
        public const int TOKEN_DUPLICATE = 0x2;
        public const int TOKEN_IMPERSONATE = 0x4;
        public const int TOKEN_QUERY_SOURCE = 0x10;
        public const int TOKEN_ADJUST_GROUPS = 0x40;
        public const int TOKEN_ADJUST_DEFAULT = 0x80;

        [DllImport("Advapi32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern uint SetSecurityInfo(IntPtr handle, SE_OBJECT_TYPE ObjectType, uint SecurityInfo,
            IntPtr psidOwner, IntPtr psidGroup, IntPtr pDacl, IntPtr pSacl);

        public enum SE_OBJECT_TYPE
        {
            SE_UNKNOWN_OBJECT_TYPE = 0,
            SE_FILE_OBJECT,
            SE_SERVICE,
            SE_PRINTER,
            SE_REGISTRY_KEY,
            SE_LMSHARE,
            SE_KERNEL_OBJECT,
            SE_WINDOW_OBJECT,
            SE_DS_OBJECT,
            SE_DS_OBJECT_ALL,
            SE_PROVIDER_DEFINED_OBJECT,
            SE_WMIGUID_OBJECT,
            SE_REGISTRY_WOW64_32KEY,
            SE_REGISTRY_WOW64_64KEY,
        }

        public static bool GrantPrivilegeToGroup(string groupName, string privilege)
        {
            IntPtr policyHandle = IntPtr.Zero;
            IntPtr sid = IntPtr.Zero;
            try
            {
                LSA_OBJECT_ATTRIBUTES objectAttributes = new Native.LSA_OBJECT_ATTRIBUTES();
                UNICODE_STRING systemName = new Native.UNICODE_STRING();

                int result = LsaOpenPolicy(ref objectAttributes, ref systemName, POLICY_ALL_ACCESS, out policyHandle);
                if (result != 0)
                {
                    return false;
                }

                int sidSize = 0;
                int domainNameLength = 0;
                int use;
                LookupAccountName(null, groupName, sid, ref sidSize, null, ref domainNameLength, out use);

                sid = Marshal.AllocHGlobal(sidSize);
                var domainName = new System.Text.StringBuilder(domainNameLength);

                if (!LookupAccountName(null, groupName, sid, ref sidSize, domainName, ref domainNameLength, out use))
                {
                    return false;
                }

                UNICODE_STRING[] userRights = new Native.UNICODE_STRING[1];
                userRights[0] = new Native.UNICODE_STRING
                {
                    Buffer = Marshal.StringToHGlobalUni(privilege),
                    Length = (ushort)(privilege.Length * UnicodeEncoding.CharSize),
                    MaximumLength = (ushort)((privilege.Length + 1) * UnicodeEncoding.CharSize)
                };

                result = LsaAddAccountRights(policyHandle, sid, userRights, userRights.Length);
                if (result != 0)
                {
                    return false;
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                if (policyHandle != IntPtr.Zero)
                {
                    _ = LsaClose(policyHandle);
                }

                if (sid != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(sid);
                }
            }
        }

        public const int POLICY_ALL_ACCESS = 0x000F0FFF;
        public const int ERROR_SUCCESS = 0;

        [Flags]
        public enum FILE_ATTRIBUTE
        {
            READONLY = 0x00000001, // Файл только для чтения
            HIDDEN = 0x00000002, // Файл скрыт
            SYSTEM = 0x00000004, // Системный файл
            DIRECTORY = 0x00000010, // Указывает на каталог
            ARCHIVE = 0x00000020, // Файл, требующий архивации
            DEVICE = 0x00000040, // Зарезервировано для системы, не используется
            NORMAL = 0x00000080, // Обычный файл, без других атрибутов
            TEMPORARY = 0x00000100, // Временный файл
            SPARSE_FILE = 0x00000200, // Разреженный файл
            REPARSE_POINT = 0x00000400, // Файл с точкой повторного анализа
            COMPRESSED = 0x00000800, // Сжатый файл
            OFFLINE = 0x00001000, // Файл недоступен, данные только в облаке (например, для OneDrive)
            NOT_CONTENT_INDEXED = 0x00002000, // Файл не индексируется службой поиска
            ENCRYPTED = 0x00004000, // Зашифрованный файл или каталог
            INTEGRITY_STREAM = 0x00008000, // Файл или каталог с потоком целостности
            VIRTUAL = 0x00010000, // Зарезервировано для будущего использования
            NO_SCRUB_DATA = 0x00020000, // Данные файла не подлежат очистке
            RECALL_ON_OPEN = 0x00040000, // Обратный вызов при открытии
            PINNED = 0x00080000, // Файл закреплен для хранения в кэше (OneDrive)
            UNPINNED = 0x00100000, // Файл откреплен, может быть удален из кэша (OneDrive)
            RECALL_ON_DATA_ACCESS = 0x00400000 // Обратный вызов при доступе к данным файла
        }

        [DllImport("ntdll.dll")]
        public static extern int NtCreateThreadEx(
            out IntPtr threadHandle,
            uint desiredAccess,
            IntPtr objectAttributes,
            IntPtr processHandle,
            IntPtr startAddress,
            IntPtr parameter,
            bool createSuspended,
            uint stackZeroBits,
            uint sizeOfStack,
            uint maximumStackSize,
            IntPtr attributeList);

        public enum TcpTableClass
        {
            TCP_TABLE_BASIC_LISTENER,
            TCP_TABLE_BASIC_CONNECTIONS,
            TCP_TABLE_BASIC_ALL,
            TCP_TABLE_OWNER_PID_LISTENER,
            TCP_TABLE_OWNER_PID_CONNECTIONS,
            TCP_TABLE_OWNER_PID_ALL,
            TCP_TABLE_OWNER_MODULE_LISTENER,
            TCP_TABLE_OWNER_MODULE_CONNECTIONS,
            TCP_TABLE_OWNER_MODULE_ALL
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MIB_TCPROW_OWNER_PID
        {
            public uint state;
            public uint localAddr;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] localPort;
            public uint remoteAddr;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] remotePort;
            public int owningPid;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct PROCESS_BASIC_INFORMATION
        {
            public IntPtr Reserved1;
            public IntPtr PebBaseAddress;
            public IntPtr Reserved2_0;
            public IntPtr Reserved2_1;
            public IntPtr UniqueProcessId;
            public IntPtr InheritedFromUniqueProcessId;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct PROCESSENTRY32
        {
            public uint dwSize;
            public uint cntUsage;
            public uint th32ProcessID;
            public IntPtr th32DefaultHeapID;
            public uint th32ModuleID;
            public uint cntThreads;
            public uint th32ParentProcessID;
            public int pcPriClassBase;
            public uint dwFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string szExeFile;
        }

        public enum ThreadAccess : int
        {
            TERMINATE = (0x0001),
            SUSPEND_RESUME = (0x0002),
            GET_CONTEXT = (0x0008),
            SET_CONTEXT = (0x0010),
            SET_INFORMATION = (0x0020),
            QUERY_INFORMATION = (0x0040),
            SET_THREAD_TOKEN = (0x0080),
            IMPERSONATE = (0x0100),
            DIRECT_IMPERSONATION = (0x0200)
        }
        public static Guid FolderDownloads = new Guid("374DE290-123F-4565-9164-39C4925E467B");

        public const int PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;
        public const int PROCESS_QUERY_INFORMATION = 0x0400;
        public const int PROCESS_SET_INFORMATION = 0x0200;
        public const uint PROCESS_CREATE_THREAD = 0x0002;
        public const uint PROCESS_VM_OPERATION = 0x0008;
        public const int PROCESS_VM_READ = 0x0010;
        public const uint PROCESS_VM_WRITE = 0x0020;

        public const uint THREAD_QUERY_INFORMATION = 0x0040;


        public const int OffsetProcessParametersx32 = 0x10;
        public const int OffsetCommandLinex32 = 0x40;
        public const uint TH32CS_SNAPPROCESS = 0x00000002;
        public const int STATUS_SUCCESS = 0;
        public const int ProcessBasicInformation = 0;

        public const uint TOKEN_QUERY = 0x0008;
        public const uint TOKEN_ADJUST_PRIVILEGES = 0x0020;
        public const uint SE_PRIVILEGE_ENABLED = 0x00000002;
        public const int SM_CLEANBOOT = 67;


        public const int SC_MANAGER_CONNECT = 0x0001;
        public const int SC_MANAGER_CREATE_SERVICE = 0x0002;
        public const int SERVICE_QUERY_CONFIG = 0x0001;
        public const int SERVICE_CHANGE_CONFIG = 0x0002;
        public const int SERVICE_START = 0x0010;
        public const int SERVICE_AUTO_START = 0x0002;
        public const int SERVICE_NO_CHANGE = -1;
        public const int SERVICE_QUERY_STATUS = 0x0004;
        public const int SERVICE_STOP = 0x0020;
        public const int SERVICE_STOPPED = 0x00000001;
        public const int SERVICE_RUNNING = 0x00000004;
        public const int SERVICE_DISABLED = 0x00000004;

        public const uint ENABLE_QUICK_EDIT_MODE = 0x0040;
        public const int STD_INPUT_HANDLE = -10;

        public static uint WM_GETICON = 0x007f;
        public static uint WM_SETICON = 0x80;
        public static IntPtr ICON_SMALL2 = new IntPtr(2);
        public static IntPtr IDI_APPLICATION = new IntPtr(0x7F00);
        public static int GCL_HICON = -14;

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct LUID
        {
            public uint LowPart;
            public int HighPart;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct LUID_AND_ATTRIBUTES
        {
            public LUID Luid;
            public uint Attributes;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct TOKEN_PRIVILEGES
        {
            public uint PrivilegeCount;
            public LUID_AND_ATTRIBUTES Privilege;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct PRIVILEGE_SET
        {
            public uint PrivilegeCount;
            public uint Control;
            public LUID_AND_ATTRIBUTES Privilege;
        }

        public static IntPtr GetClassLongPtr(IntPtr hWnd, int nIndex)
        {
            if (IntPtr.Size == 4)
                return new IntPtr((long)GetClassLong32(hWnd, nIndex));
            else
                return GetClassLong64(hWnd, nIndex);
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SYSTEM_INFO
        {
            public ushort wProcessorArchitecture;
            public ushort wReserved;
            public uint dwPageSize;
            public IntPtr lpMinimumApplicationAddress;
            public IntPtr lpMaximumApplicationAddress;
            public UIntPtr dwActiveProcessorMask;
            public uint dwNumberOfProcessors;
            public uint dwProcessorType;
            public uint dwAllocationGranularity;
            public ushort wProcessorLevel;
            public ushort wProcessorRevision;
        }

        public const uint R77_SIGNATURE = 0x7277;
        public const uint R77_SERVICE_SIGNATURE = 0x7273;
        public const uint R77_HELPER_SIGNATURE = 0x7268;

        // --- Определение монитора и его DPI (для адаптивного стартового размера GUI) ---
        [StructLayout(LayoutKind.Sequential)]
        public struct MONITOR_POINT
        {
            public int X;
            public int Y;
        }

        public const uint MONITOR_DEFAULTTONEAREST = 2;
        public const int MDT_EFFECTIVE_DPI = 0;

        [DllImport("user32.dll")]
        public static extern IntPtr MonitorFromPoint(MONITOR_POINT pt, uint dwFlags);

        [DllImport("Shcore.dll")]
        public static extern int GetDpiForMonitor(IntPtr hmonitor, int dpiType, out uint dpiX, out uint dpiY);


        public const int R77_HEADER_OFFSET = 0x28;
        public const int R77_HEADER_OFFSET_LEGACY = 0x40;

        public const int MaxProcesses = 10000;
        public const int MaxModules = 10000;

        [StructLayout(LayoutKind.Sequential)]
        public struct R77_PROCESS
        {
            public int Signature;
            public uint ProcessId;
            public ulong DetachAddress;
        }
    }

    // https://github.com/DavidXanatos/priv10/blob/master/MiscHelpers/API/ServiceHelper.cs
    public static class ServiceHelper
    {
        private const int ERROR_INSUFFICIENT_BUFFER = 0x0000007a;
        private const uint SERVICE_NO_CHANGE = 0xFFFFFFFF;
        private const int SC_STATUS_PROCESS_INFO = 0;

        #region OpenSCManager
        [DllImport("advapi32.dll", EntryPoint = "OpenSCManagerW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
        static extern IntPtr OpenSCManager(string machineName, string databaseName, ScmAccessRights dwDesiredAccess);
        #endregion

        #region OpenService
        [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        static extern IntPtr OpenService(IntPtr hSCManager, string lpServiceName, ServiceAccessRights dwDesiredAccess);
        #endregion

        #region CloseServiceHandle
        [DllImport("advapi32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool CloseServiceHandle(IntPtr hSCObject);
        #endregion

        #region QueryServiceConfig
        [StructLayout(LayoutKind.Sequential)]
        public class ServiceConfigInfo
        {
            [MarshalAs(UnmanagedType.U4)]
            public UInt32 ServiceType;
            [MarshalAs(UnmanagedType.U4)]
            public UInt32 StartType;
            [MarshalAs(UnmanagedType.U4)]
            public UInt32 ErrorControl;
            [MarshalAs(UnmanagedType.LPWStr)]
            public String BinaryPathName;
            [MarshalAs(UnmanagedType.LPWStr)]
            public String LoadOrderGroup;
            [MarshalAs(UnmanagedType.U4)]
            public UInt32 TagID;
            [MarshalAs(UnmanagedType.LPWStr)]
            public String Dependencies;
            [MarshalAs(UnmanagedType.LPWStr)]
            public String ServiceStartName;
            [MarshalAs(UnmanagedType.LPWStr)]
            public String DisplayName;
        }

        [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        static extern int QueryServiceConfig(IntPtr service, IntPtr queryServiceConfig, int bufferSize, ref int bytesNeeded);
        #endregion


        #region ChangeServiceConfig
        [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern bool ChangeServiceConfig(IntPtr hService, UInt32 dwServiceType, ServiceBootFlag dwStartType, UInt32 dwErrorControl, string lpBinaryPathName, string lpLoadOrderGroup, IntPtr lpdwTagId, string lpDependencies, string lpServiceStartName, string lpPassword, string lpDisplayName);
        #endregion

        #region QueryServiceStatus
        [StructLayout(LayoutKind.Sequential)]
        public class SERVICE_STATUS
        {
            public int dwServiceType = 0;
            public ServiceState dwCurrentState = 0;
            public int dwControlsAccepted = 0;
            public int dwWin32ExitCode = 0;
            public int dwServiceSpecificExitCode = 0;
            public int dwCheckPoint = 0;
            public int dwWaitHint = 0;
        }

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern int QueryServiceStatus(IntPtr hService, SERVICE_STATUS lpServiceStatus);
        #endregion

        #region QueryServiceStatusEx
        [StructLayout(LayoutKind.Sequential)]
        public sealed class SERVICE_STATUS_PROCESS
        {
            [MarshalAs(UnmanagedType.U4)]
            public uint dwServiceType;
            [MarshalAs(UnmanagedType.U4)]
            public uint dwCurrentState;
            [MarshalAs(UnmanagedType.U4)]
            public uint dwControlsAccepted;
            [MarshalAs(UnmanagedType.U4)]
            public uint dwWin32ExitCode;
            [MarshalAs(UnmanagedType.U4)]
            public uint dwServiceSpecificExitCode;
            [MarshalAs(UnmanagedType.U4)]
            public uint dwCheckPoint;
            [MarshalAs(UnmanagedType.U4)]
            public uint dwWaitHint;
            [MarshalAs(UnmanagedType.U4)]
            public uint dwProcessId;
            [MarshalAs(UnmanagedType.U4)]
            public uint dwServiceFlags;
        }

        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool QueryServiceStatusEx(IntPtr hService, int infoLevel, IntPtr lpBuffer, uint cbBufSize, out uint pcbBytesNeeded);
        #endregion

        #region DeleteService
        [DllImport("advapi32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool DeleteService(IntPtr hService);
        #endregion

        #region ControlService
        [DllImport("advapi32.dll")]
        private static extern int ControlService(IntPtr hService, ServiceControl dwControl, SERVICE_STATUS lpServiceStatus);
        #endregion

        #region StartService
        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern int StartService(IntPtr hService, int dwNumServiceArgs, int lpServiceArgVectors);
        #endregion

        public static bool ServiceIsInstalled(string serviceName)
        {
            IntPtr scm = OpenSCManager(ScmAccessRights.Connect);

            try
            {
                IntPtr service = OpenService(scm, serviceName, ServiceAccessRights.QueryStatus);

                if (service == IntPtr.Zero)
                    return false;

                CloseServiceHandle(service);
                return true;
            }
            finally
            {
                CloseServiceHandle(scm);
            }
        }

        public static void ChangeStartMode(string serviceName, ServiceBootFlag mode)
        {
            IntPtr scm = OpenSCManager(ScmAccessRights.Connect | ScmAccessRights.EnumerateService);

            try
            {
                IntPtr service = OpenService(scm, serviceName, ServiceAccessRights.QueryConfig | ServiceAccessRights.ChangeConfig);
                if (service == IntPtr.Zero)
                    throw new ApplicationException("Could not open service.");

                try
                {
                    if (!ChangeServiceConfig(service, SERVICE_NO_CHANGE, mode, SERVICE_NO_CHANGE, null, null, IntPtr.Zero, null, null, null, null))
                        throw new ApplicationException("Could not configure service " + Marshal.GetLastWin32Error());
                }
                finally
                {
                    CloseServiceHandle(service);
                }
            }
            finally
            {
                CloseServiceHandle(scm);
            }
        }

        public static ServiceConfigInfo GetServiceInfo(string serviceName)
        {
            IntPtr scm = OpenSCManager(ScmAccessRights.Connect | ScmAccessRights.EnumerateService);

            try
            {
                IntPtr service = OpenService(scm, serviceName, ServiceAccessRights.QueryConfig | ServiceAccessRights.ChangeConfig);
                if (service == IntPtr.Zero)
                    throw new ApplicationException("Could not open service.");

                try
                {
                    int bytesNeeded = 0;
                    if (QueryServiceConfig(service, IntPtr.Zero, 0, ref bytesNeeded) == 0 && bytesNeeded == 0)
                        throw new ApplicationException("Could not query service configuration" + Marshal.GetLastWin32Error());

                    IntPtr qscPtr = Marshal.AllocCoTaskMem(bytesNeeded);
                    try
                    {
                        if (QueryServiceConfig(service, qscPtr, bytesNeeded, ref bytesNeeded) == 0)
                            throw new ApplicationException("Could not query service configuration" + Marshal.GetLastWin32Error());

                        return (ServiceConfigInfo)Marshal.PtrToStructure(qscPtr, typeof(ServiceConfigInfo));
                    }
                    finally
                    {
                        Marshal.FreeCoTaskMem(qscPtr);
                    }
                }
                finally
                {
                    CloseServiceHandle(service);
                }
            }
            finally
            {
                CloseServiceHandle(scm);
            }
        }

        public static ServiceStartMode ConvertStartType(uint startType)
        {
            switch (startType)
            {
                case 2:
                    return ServiceStartMode.Automatic;

                case 3:
                    return ServiceStartMode.Manual;

                case 4:
                    return ServiceStartMode.Disabled;

                default:
                    return ServiceStartMode.Manual;
            }
        }

        public static ServiceStartMode GetStartTypeFromRegistry(string serviceName)
        {
            try
            {
                string keyPath = $@"SYSTEM\CurrentControlSet\Services\{serviceName}";

                using (var key = Registry.LocalMachine.OpenSubKey(keyPath))
                {
                    if (key == null)
                        return ServiceStartMode.Manual;

                    object value = key.GetValue("Start");
                    if (value == null)
                        return ServiceStartMode.Manual;

                    int start = (int)value;
                    return ConvertStartType((uint)start);
                }
            }
            catch
            {
                return ServiceStartMode.Manual;
            }
        }

        public static string GetImagePathFromRegistry(string serviceName)
        {
            try
            {
                string keyPath = $@"SYSTEM\CurrentControlSet\Services\{serviceName}";

                using (var key = Registry.LocalMachine.OpenSubKey(keyPath))
                {
                    if (key == null)
                        return string.Empty;

                    object value = key.GetValue("ImagePath");
                    if (value == null)
                        return string.Empty;

                    string raw = value.ToString();

                    return Environment.ExpandEnvironmentVariables(raw);
                }
            }
            catch
            {
                return string.Empty;
            }
        }

        public static List<string> GetAllServiceNamesFromRegistry()
        {
            var serviceNames = new List<string>();

            try
            {
                using (var servicesKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services"))
                {
                    if (servicesKey != null)
                    {
                        foreach (string subKeyName in servicesKey.GetSubKeyNames())
                        {
                            serviceNames.Add(subKeyName);
                        }
                    }
                }
            }
            catch
            {
            }

            return serviceNames;
        }

        public static string GetImagePathFromRegistryDirect(string serviceName)
        {
            try
            {
                string keyPath = $@"SYSTEM\CurrentControlSet\Services\{serviceName}";

                using (var key = Registry.LocalMachine.OpenSubKey(keyPath))
                {
                    if (key == null)
                        return string.Empty;

                    object value = key.GetValue("ImagePath");
                    if (value == null)
                        return string.Empty;

                    return value.ToString();
                }
            }
            catch
            {
                return string.Empty;
            }
        }

        public static ServiceStartMode GetStartTypeFromRegistryDirect(string serviceName)
        {
            try
            {
                string keyPath = $@"SYSTEM\CurrentControlSet\Services\{serviceName}";

                using (var key = Registry.LocalMachine.OpenSubKey(keyPath))
                {
                    if (key == null)
                        return ServiceStartMode.Manual;

                    object value = key.GetValue("Start");
                    if (value == null)
                        return ServiceStartMode.Manual;

                    return (ServiceStartMode)(int)value;
                }
            }
            catch
            {
                return ServiceStartMode.Manual;
            }
        }

        public static bool StartService(string serviceName)
        {
            IntPtr scm = OpenSCManager(ScmAccessRights.Connect);

            bool ret = false;
            try
            {
                IntPtr service = OpenService(scm, serviceName, ServiceAccessRights.QueryStatus | ServiceAccessRights.Start);
                if (service == IntPtr.Zero)
                    throw new ApplicationException("Could not open service.");

                try
                {
                    StartService(service);
                    ret = true;
                }
                finally
                {
                    CloseServiceHandle(service);
                }
            }
            finally
            {
                CloseServiceHandle(scm);
            }
            return ret;
        }

        private static void StartService(IntPtr service)
        {

            StartService(service, 0, 0);

            var changedStatus = WaitForServiceStatus(service, ServiceState.StartPending, ServiceState.Running);
            if (!changedStatus)
                throw new ApplicationException("Unable to start service");
        }

        private static void StopService(IntPtr service, CancellationToken token)
        {
            SERVICE_STATUS status = new SERVICE_STATUS();
            ControlService(service, ServiceControl.Stop, status);
            var changedStatus = WaitForServiceStatus(service, ServiceState.StopPending, ServiceState.Stopped, token);
            if (!changedStatus)
                throw new ApplicationException("Unable to stop service");
        }

        public static void Uninstall(string serviceName, CancellationToken token = default(CancellationToken))
        {
            token.ThrowIfCancellationRequested();

            IntPtr scm = OpenSCManager(ScmAccessRights.AllAccess);

            try
            {
                IntPtr service = OpenService(scm, serviceName, ServiceAccessRights.AllAccess);
                if (service == IntPtr.Zero)
                    throw new ApplicationException("Service not installed.");

                try
                {
                    StopService(service, token);

                    if (!DeleteService(service))
                        throw new ApplicationException("Could not delete service " + Marshal.GetLastWin32Error());
                }
                finally
                {
                    CloseServiceHandle(service);
                }
            }
            finally
            {
                CloseServiceHandle(scm);
            }
        }

        /// <summary>
        /// Deletes a service without trying to stop it: if the service process is still running,
        /// SCM completes the deletion when it stops.
        /// Returns false if the service was not found or could not be deleted.
        /// </summary>
        public static bool TryDelete(string serviceName)
        {
            IntPtr scm = OpenSCManager(ScmAccessRights.AllAccess);

            try
            {
                IntPtr service = OpenService(scm, serviceName, ServiceAccessRights.AllAccess);
                if (service == IntPtr.Zero)
                    return false;

                try
                {
                    return DeleteService(service);
                }
                finally
                {
                    CloseServiceHandle(service);
                }
            }
            finally
            {
                CloseServiceHandle(scm);
            }
        }

        public static ServiceState GetServiceState(string serviceName)
        {
            SERVICE_STATUS_PROCESS ssp = GetServiceStatus(serviceName);
            if (ssp == null)
                return ServiceState.NotFound;
            return (ServiceState)ssp.dwCurrentState;
        }

        public static SERVICE_STATUS_PROCESS GetServiceStatus(string serviceName)
        {
            IntPtr scm = OpenSCManager(ScmAccessRights.Connect);
            IntPtr zero = IntPtr.Zero;
            IntPtr service = IntPtr.Zero;

            try
            {
                service = OpenService(scm, serviceName, ServiceAccessRights.QueryStatus);

                UInt32 dwBytesAlloc = 0;
                UInt32 dwBytesNeeded = 36;
                do
                {
                    dwBytesAlloc = dwBytesNeeded;
                    // Allocate required buffer and call again.
                    zero = Marshal.AllocHGlobal((int)dwBytesAlloc);
                    if (QueryServiceStatusEx(service, SC_STATUS_PROCESS_INFO, zero, dwBytesAlloc, out dwBytesNeeded))
                    {
                        var ssp = new SERVICE_STATUS_PROCESS();
                        Marshal.PtrToStructure(zero, ssp);
                        return ssp;
                    }
                    // retry with new size info
                } while (Marshal.GetLastWin32Error() == ERROR_INSUFFICIENT_BUFFER && dwBytesAlloc < dwBytesNeeded);
            }
            finally
            {
                if (zero != IntPtr.Zero)
                    Marshal.FreeHGlobal(zero);
                if (service != IntPtr.Zero)
                    CloseServiceHandle(service);
                CloseServiceHandle(scm);
            }
            return null;
        }

        private static bool WaitForServiceStatus(IntPtr service, ServiceState waitStatus, ServiceState desiredStatus, CancellationToken token = default(CancellationToken))
        {
            SERVICE_STATUS status = new SERVICE_STATUS();

            QueryServiceStatus(service, status);
            if (status.dwCurrentState == desiredStatus) return true;

            int dwStartTickCount = Environment.TickCount;
            int dwOldCheckPoint = status.dwCheckPoint;

            while (status.dwCurrentState == waitStatus)
            {
                token.ThrowIfCancellationRequested();

                int dwWaitTime = status.dwWaitHint / 10;

                if (dwWaitTime < 1000) dwWaitTime = 1000;
                else if (dwWaitTime > 10000) dwWaitTime = 10000;

                if (token.WaitHandle.WaitOne(dwWaitTime))
                    token.ThrowIfCancellationRequested();

                // Check the status again.

                if (QueryServiceStatus(service, status) == 0) break;

                if (status.dwCheckPoint > dwOldCheckPoint)
                {
                    // The service is making progress.
                    dwStartTickCount = Environment.TickCount;
                    dwOldCheckPoint = status.dwCheckPoint;
                }
                else
                {
                    if (Environment.TickCount - dwStartTickCount > status.dwWaitHint)
                    {
                        // No progress made within the wait hint
                        break;
                    }
                }
            }
            return (status.dwCurrentState == desiredStatus);
        }

        private static IntPtr OpenSCManager(ScmAccessRights rights)
        {
            IntPtr scm = OpenSCManager(null, null, rights);
            if (scm == IntPtr.Zero)
                throw new ApplicationException("Could not connect to service control manager.");

            return scm;
        }

        public enum ServiceState
        {
            Unknown = -1, // The state cannot be (has not been) retrieved.
            NotFound = 0, // The service is not known on the host server.
            Stopped = 1,
            StartPending = 2,
            StopPending = 3,
            Running = 4,
            ContinuePending = 5,
            PausePending = 6,
            Paused = 7
        }

        [Flags]
        public enum ScmAccessRights
        {
            Connect = 0x0001,
            CreateService = 0x0002,
            EnumerateService = 0x0004,
            Lock = 0x0008,
            QueryLockStatus = 0x0010,
            ModifyBootConfig = 0x0020,
            StandardRightsRequired = 0xF0000,
            AllAccess = (StandardRightsRequired | Connect | CreateService |
                         EnumerateService | Lock | QueryLockStatus | ModifyBootConfig)
        }

        [Flags]
        public enum ServiceAccessRights
        {
            QueryConfig = 0x1,
            ChangeConfig = 0x2,
            QueryStatus = 0x4,
            EnumerateDependants = 0x8,
            Start = 0x10,
            Stop = 0x20,
            PauseContinue = 0x40,
            Interrogate = 0x80,
            UserDefinedControl = 0x100,
            Delete = 0x00010000,
            StandardRightsRequired = 0xF0000,
            ReadControl = 0x00020000,
            WriteDac = 0x00040000,
            AllAccess = (StandardRightsRequired | QueryConfig | ChangeConfig |
                         QueryStatus | EnumerateDependants | Start | Stop | PauseContinue |
                         Interrogate | UserDefinedControl | ReadControl | WriteDac)
        }

        [Flags]
        public enum SecurityInfos : uint
        {
            Owner = 0x00000001,
            Group = 0x00000002,
            DiscretionaryAcl = 0x00000004,
            SystemAcl = 0x00000008
        }

        public enum ServiceBootFlag
        {
            Start = 0x00000000,
            SystemStart = 0x00000001,
            AutoStart = 0x00000002,
            DemandStart = 0x00000003,
            Disabled = 0x00000004
        }

        public enum ServiceControl
        {
            Stop = 0x00000001,
            Pause = 0x00000002,
            Continue = 0x00000003,
            Interrogate = 0x00000004,
            Shutdown = 0x00000005,
            ParamChange = 0x00000006,
            NetBindAdd = 0x00000007,
            NetBindRemove = 0x00000008,
            NetBindEnable = 0x00000009,
            NetBindDisable = 0x0000000A
        }

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool ConvertStringSecurityDescriptorToSecurityDescriptor(
            string StringSecurityDescriptor,
            uint StringSDRevision,
            out IntPtr SecurityDescriptor,
            out uint SecurityDescriptorSize);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr LocalFree(IntPtr hMem);

        [DllImport("advapi32.dll", SetLastError = true)]
        static extern bool SetServiceObjectSecurity(
            IntPtr hService,
            SecurityInfos dwSecurityInformation,
            IntPtr lpSecurityDescriptor);

        public static bool ResetSDDL(string serviceName)
        {
            const string SDDL_DEFAULT_STRING = "D:(A;;CCLCSWRPWPDTLOCRRC;;;SY)(A;;CCDCLCSWRPWPDTLOCRSDRCWDWO;;;BA)(A;;CCDCLCSWRPWPDTLOCRSDRCWD;;;WD)(A;;CCLCSWLOCRRC;;;IU)(A;;CCLCSWLOCRRC;;;SU)S:(AU;FA;CCDCLCSWRPWPDTLOCRSDRCWDWO;;;WD)";
            return SetSddl(serviceName, SDDL_DEFAULT_STRING);
        }

        public static bool SetSddl(string serviceName, string sddl)
        {
            if (string.IsNullOrWhiteSpace(serviceName))
                return false;

            if (string.IsNullOrWhiteSpace(sddl))
                return false;

            IntPtr scmHandle = IntPtr.Zero;
            IntPtr serviceHandle = IntPtr.Zero;
            IntPtr securityDescriptor = IntPtr.Zero;

            try
            {
                if (!ConvertStringSecurityDescriptorToSecurityDescriptor(sddl, 1, out securityDescriptor, out _))
                {
                    return false;
                }

                scmHandle = OpenSCManager(
                    null,
                    null,
                    ScmAccessRights.Connect);

                if (scmHandle == IntPtr.Zero)
                    return false;

                serviceHandle = OpenService(
                    scmHandle,
                    serviceName,
                    ServiceAccessRights.WriteDac |
                    ServiceAccessRights.ReadControl);

                if (serviceHandle == IntPtr.Zero)
                    return false;

                return SetServiceObjectSecurity(
                    serviceHandle,
                    SecurityInfos.DiscretionaryAcl,
                    securityDescriptor);
            }
            finally
            {
                if (securityDescriptor != IntPtr.Zero)
                    LocalFree(securityDescriptor);

                if (serviceHandle != IntPtr.Zero)
                    CloseServiceHandle(serviceHandle);

                if (scmHandle != IntPtr.Zero)
                    CloseServiceHandle(scmHandle);
            }
        }

        #region CreateService
        [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern IntPtr CreateService(
            IntPtr hSCManager,
            string lpServiceName,
            string lpDisplayName,
            int dwDesiredAccess,
            int dwServiceType,
            int dwStartType,
            int dwErrorControl,
            string lpBinaryPathName,
            string lpLoadOrderGroup,
            IntPtr lpdwTagId,
            string lpDependencies,
            string lpServiceStartName,
            string lpPassword);
        #endregion

        #region QueryServiceObjectSecurity
        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern bool QueryServiceObjectSecurity(
            IntPtr hService,
            SecurityInfos dwSecurityInformation,
            IntPtr lpSecurityDescriptor,
            int cbBufSize,
            out int pcbBytesNeeded);
        #endregion

        #region ConvertSecurityDescriptorToString
        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool ConvertSecurityDescriptorToStringSecurityDescriptor(
            IntPtr SecurityDescriptor,
            uint RequestedStringSDRevision,
            SecurityInfos SecurityInformation,
            out IntPtr StringSecurityDescriptor,
            out uint StringSecurityDescriptorLen);
        #endregion

        public const int SERVICE_WIN32_OWN_PROCESS = 0x00000010;
        public const int SERVICE_WIN32_SHARE_PROCESS = 0x00000020;
        public const int SERVICE_ERROR_NORMAL = 0x00000001;
        public const int SERVICE_ERROR_IGNORE = 0x00000000;

        public static IntPtr CreateServiceEntry(
            string serviceName,
            string displayName,
            int serviceType,
            int startType,
            string binaryPathName,
            string serviceStartName,
            string dependencies,
            string loadOrderGroup)
        {
            IntPtr scm = OpenSCManager(ScmAccessRights.Connect | ScmAccessRights.CreateService);
            if (scm == IntPtr.Zero)
                return IntPtr.Zero;

            try
            {
                IntPtr svc = CreateService(
                    scm,
                    serviceName,
                    displayName,
                    (int)ServiceAccessRights.AllAccess,
                    serviceType,
                    startType,
                    SERVICE_ERROR_NORMAL,
                    binaryPathName,
                    loadOrderGroup,
                    IntPtr.Zero,
                    dependencies,
                    serviceStartName,
                    null);

                return svc;
            }
            finally
            {
                CloseServiceHandle(scm);
            }
        }

        public static string GetServiceSddl(string serviceName)
        {
            IntPtr scm = OpenSCManager(ScmAccessRights.Connect);
            if (scm == IntPtr.Zero) return null;

            try
            {
                IntPtr svc = OpenService(scm, serviceName, ServiceAccessRights.ReadControl);
                if (svc == IntPtr.Zero) return null;

                try
                {
                    int bytesNeeded = 0;
                    QueryServiceObjectSecurity(svc, SecurityInfos.DiscretionaryAcl, IntPtr.Zero, 0, out bytesNeeded);

                    if (bytesNeeded <= 0) return null;

                    IntPtr pSD = Marshal.AllocHGlobal(bytesNeeded);
                    try
                    {
                        if (!QueryServiceObjectSecurity(svc, SecurityInfos.DiscretionaryAcl, pSD, bytesNeeded, out bytesNeeded))
                            return null;

                        IntPtr pStringSD = IntPtr.Zero;
                        uint stringLen = 0;

                        if (ConvertSecurityDescriptorToStringSecurityDescriptor(pSD, 1, SecurityInfos.DiscretionaryAcl, out pStringSD, out stringLen))
                        {
                            if (pStringSD == IntPtr.Zero) return null;
                            try
                            {
                                return Marshal.PtrToStringUni(pStringSD);
                            }
                            finally
                            {
                                LocalFree(pStringSD);
                            }
                        }
                        return null;
                    }
                    finally
                    {
                        Marshal.FreeHGlobal(pSD);
                    }
                }
                finally
                {
                    CloseServiceHandle(svc);
                }
            }
            finally
            {
                CloseServiceHandle(scm);
            }
        }
    }

    public static class NativeServiceController
    {

        const int SERVICE_NO_CHANGE = -1;
        const int SERVICE_QUERY_CONFIG = 0x0001;
        const int SERVICE_CHANGE_CONFIG = 0x0002;

        const int SERVICE_AUTO_START = 0x00000002;
        const int SERVICE_DEMAND_START = 0x00000003;
        const int SERVICE_DISABLED = 0x00000004;

        public enum ServiceStartMode
        {
            Automatic = SERVICE_AUTO_START,
            Manual = SERVICE_DEMAND_START,
            Disabled = SERVICE_DISABLED
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct QUERY_SERVICE_CONFIG
        {
            public uint dwServiceType;
            public uint dwStartType;
            public uint dwErrorControl;
            public IntPtr lpBinaryPathName;
            public IntPtr lpLoadOrderGroup;
            public uint dwTagId;
            public IntPtr lpDependencies;
            public IntPtr lpServiceStartName;
            public IntPtr lpDisplayName;
        }

        const int SC_MANAGER_CONNECT = 0x0001;
        const int SERVICE_QUERY_STATUS = 0x0004;
        const int SERVICE_STOPPED = 0x00000001;

        [StructLayout(LayoutKind.Sequential)]
        private struct SERVICE_STATUS_PROCESS
        {
            public int dwServiceType;
            public int dwCurrentState;
            public int dwControlsAccepted;
            public int dwWin32ExitCode;
            public int dwServiceSpecificExitCode;
            public int dwCheckPoint;
            public int dwWaitHint;
            public int dwProcessId;
            public int dwServiceFlags;
        }


        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern IntPtr OpenSCManager(string lpMachineName, string lpDatabaseName, int dwDesiredAccess);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern IntPtr OpenService(IntPtr hSCManager, string lpServiceName, int dwDesiredAccess);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool QueryServiceConfig(IntPtr hService, IntPtr lpServiceConfig, int cbBufSize, out int pcbBytesNeeded);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool QueryServiceStatusEx(IntPtr hService, int InfoLevel, IntPtr lpBuffer, int cbBufSize, out int pcbBytesNeeded);

        [DllImport("kernel32.dll")]
        private static extern IntPtr LocalAlloc(uint uFlags, UIntPtr uBytes);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr LocalFree(IntPtr hMem);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool ChangeServiceConfig(
            IntPtr hService,
            int dwServiceType,
            int dwStartType,
            int dwErrorControl,
            string lpBinaryPathName,
            string lpLoadOrderGroup,
            IntPtr lpdwTagId,
            string lpDependencies,
            string lpServiceStartName,
            string lpPassword,
            string lpDisplayName);

        [DllImport("advapi32.dll", SetLastError = true)]
        static extern bool CloseServiceHandle(IntPtr hSCObject);

        public static void SetServiceStartType(string serviceName, ServiceStartMode startMode)
        {
            IntPtr scManager = OpenSCManager(null, null, SERVICE_CHANGE_CONFIG);
            if (scManager == IntPtr.Zero)
            {
                throw new Win32Exception(Marshal.GetLastWin32Error(), "SetServiceStartType(): Cannot open SCManager");
            }

            IntPtr serviceHandle = OpenService(scManager, serviceName, SERVICE_CHANGE_CONFIG);
            if (serviceHandle == IntPtr.Zero)
            {
                CloseServiceHandle(scManager);
                throw new Win32Exception(Marshal.GetLastWin32Error(), "SetServiceStartType(): Cannot open service");
            }

            if (!ChangeServiceConfig(
                serviceHandle,
                SERVICE_NO_CHANGE,
                (int)startMode,
                SERVICE_NO_CHANGE,
                null,
                null,
                IntPtr.Zero,
                null,
                null,
                null,
                null))
            {
                CloseServiceHandle(serviceHandle);
                CloseServiceHandle(scManager);
                throw new Win32Exception(Marshal.GetLastWin32Error(), "SetServiceStartType(): Error on getting service config");
            }

            CloseServiceHandle(serviceHandle);
            CloseServiceHandle(scManager);
        }

        public static ServiceStartMode GetServiceStartType(string serviceName)
        {
            IntPtr scManager = IntPtr.Zero;
            IntPtr serviceHandle = IntPtr.Zero;
            IntPtr buffer = IntPtr.Zero;

            try
            {
                scManager = OpenSCManager(null, null, SC_MANAGER_CONNECT);
                if (scManager == IntPtr.Zero)
                    throw new Win32Exception(Marshal.GetLastWin32Error());

                serviceHandle = OpenService(scManager, serviceName, SERVICE_QUERY_CONFIG);
                if (serviceHandle == IntPtr.Zero)
                    throw new Win32Exception(Marshal.GetLastWin32Error());

                if (!QueryServiceConfig(serviceHandle, IntPtr.Zero, 0, out int bytesNeeded))
                {
                    int err = Marshal.GetLastWin32Error();
                    if (err != 122) // ERROR_INSUFFICIENT_BUFFER
                        throw new Win32Exception(err);
                }

                buffer = Marshal.AllocHGlobal(bytesNeeded);

                if (!QueryServiceConfig(serviceHandle, buffer, bytesNeeded, out _))
                {
                    return (ServiceStartMode)ServiceHelper.GetStartTypeFromRegistry(serviceName);
                }

                QUERY_SERVICE_CONFIG config =
                    Marshal.PtrToStructure<QUERY_SERVICE_CONFIG>(buffer);

                return (ServiceStartMode)ServiceHelper.ConvertStartType(config.dwStartType);
            }
            catch
            {
                return (ServiceStartMode)ServiceHelper.GetStartTypeFromRegistry(serviceName);
            }
            finally
            {
                if (buffer != IntPtr.Zero)
                    Marshal.FreeHGlobal(buffer);

                if (serviceHandle != IntPtr.Zero)
                    CloseServiceHandle(serviceHandle);

                if (scManager != IntPtr.Zero)
                    CloseServiceHandle(scManager);
            }
        }

        public static int GetServiceId(string serviceName)
        {
            IntPtr scManager = OpenSCManager(null, null, SERVICE_QUERY_STATUS);
            if (scManager == IntPtr.Zero)
            {
                throw new Win32Exception(Marshal.GetLastWin32Error(), "GetServiceId(): can't open scmanager");
            }

            IntPtr serviceHandle = OpenService(scManager, serviceName, SERVICE_QUERY_STATUS);
            if (serviceHandle == IntPtr.Zero)
            {
                CloseServiceHandle(scManager);
                throw new Win32Exception(Marshal.GetLastWin32Error(), "GetServiceId(): can't open svc");
            }

            int bufferSize = Marshal.SizeOf(typeof(SERVICE_STATUS_PROCESS));
            IntPtr buffer = Marshal.AllocHGlobal(bufferSize);

            if (!QueryServiceStatusEx(serviceHandle, 0, buffer, bufferSize, out int bytesNeeded))
            {
                Marshal.FreeHGlobal(buffer);
                CloseServiceHandle(serviceHandle);
                CloseServiceHandle(scManager);
                throw new Win32Exception(Marshal.GetLastWin32Error(), "GetServiceId(): can't query svc status");
            }

            SERVICE_STATUS_PROCESS status = Marshal.PtrToStructure<SERVICE_STATUS_PROCESS>(buffer);
            int processId = status.dwProcessId;

            Marshal.FreeHGlobal(buffer);
            CloseServiceHandle(serviceHandle);
            CloseServiceHandle(scManager);

            return processId;
        }
    }
}
