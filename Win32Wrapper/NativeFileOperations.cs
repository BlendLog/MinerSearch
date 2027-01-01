using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Win32Wrapper
{
    public static class NativeFileOperations
    {
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool MoveFileExW(string lpExistingFileName, string lpNewFileName, uint dwFlags);

        [StructLayout(LayoutKind.Sequential)]
        private struct IO_STATUS_BLOCK
        {
            public IntPtr Status;
            public IntPtr Information;
        }

        [DllImport("ntdll.dll")]
        private static extern int NtQueryEaFile(
            IntPtr fileHandle,
            out IO_STATUS_BLOCK ioStatusBlock,
            [Out] byte[] buffer,
            uint length,
            byte returnSingleEntry,
            IntPtr eaList,
            uint eaListLength,
            IntPtr eaIndex,
            byte restartScan);

        [DllImport("ntdll.dll")]
        private static extern int NtQueryInformationFile(
            IntPtr fileHandle,
            out IO_STATUS_BLOCK ioStatusBlock,
            out uint fileInformation,
            uint length,
            int fileInformationClass);

        private const uint MOVEFILE_DELAY_UNTIL_REBOOT = 0x4;
        private const uint FILE_READ_EA = 0x0008;
        private const uint FILE_SHARE_ALL = 0x0007;
        private const int FILE_EA_INFORMATION = 7;
        private const int MAX_EA_BUFFER_SIZE = 1024 * 1024;
        private const int STATUS_BUFFER_OVERFLOW = unchecked((int)0x80000005);

        public static bool DeleteFileWithRetry(string path, int maxRetries = 3)
        {
            for (int i = 0; i < maxRetries; i++)
            {
                try
                {
                    Native.SetFileAttributes(path, FileAttributes.Normal);

                    if (Native.DeleteFile(path))
                    {
                        return true;
                    }
                    
                    int lastError = Marshal.GetLastWin32Error();
                    if (lastError == 2) // ERROR_FILE_NOT_FOUND
                    {
                        return true;
                    }

                    if (i < maxRetries - 1)
                    {
                        System.Threading.Thread.Sleep(100 * (i + 1));
                    }
                }
                catch (Exception ex) when (!(ex is Win32Exception))
                {
                    // Логировать, но продолжить попытки
                    // Логирование выполняется на стороне вызывающего кода
                    
                    if (i < maxRetries - 1)
                    {
                        System.Threading.Thread.Sleep(100 * (i + 1));
                    }
                }
            }
            
            return false;
        }

        public static bool ScheduleDeleteOnReboot(string path)
        {
            try
            {
                return MoveFileExW(path, null, MOVEFILE_DELAY_UNTIL_REBOOT);
            }
            catch
            {
                return false;
            }
        }

        public static bool HasExtendedAttribute(string path, string eaName)
        {
            if (string.IsNullOrEmpty(path) || string.IsNullOrEmpty(eaName))
                return false;

            string longPath = path.StartsWith(@"\\?\") ? path : @"\\?\" + path;
            IntPtr handle = Native.CreateFile(
                longPath,
                FILE_READ_EA,
                FILE_SHARE_ALL,
                IntPtr.Zero,
                Native.OPEN_EXISTING,
                Native.FILE_FLAG_BACKUP_SEMANTICS,
                IntPtr.Zero);

            if (handle == IntPtr.Zero || handle == new IntPtr(-1))
                return false;

            try
            {
                IO_STATUS_BLOCK infoBlock;
                uint eaSize;
                int infoStatus = NtQueryInformationFile(handle, out infoBlock, out eaSize, 4, FILE_EA_INFORMATION);
                if (infoStatus < 0 || eaSize == 0)
                    return false;

                int bufferSize = (int)Math.Min((long)eaSize + 512, MAX_EA_BUFFER_SIZE);
                byte[] buffer = new byte[bufferSize];
                byte restartScan = 1;

                for (int attempt = 0; attempt < 8; attempt++)
                {
                    IO_STATUS_BLOCK iosb;
                    int status = NtQueryEaFile(handle, out iosb, buffer, (uint)buffer.Length, 0,
                        IntPtr.Zero, 0, IntPtr.Zero, restartScan);
                    restartScan = 0;

                    if (status < 0 && status != STATUS_BUFFER_OVERFLOW)
                        return false;

                    int used = (int)iosb.Information;
                    if (used > buffer.Length)
                        used = buffer.Length;

                    if (ContainsEa(buffer, used, eaName))
                        return true;

                    if (status >= 0)
                        return false;
                }

                return false;
            }
            finally
            {
                Native.CloseHandle(handle);
            }
        }

        private static bool ContainsEa(byte[] buffer, int length, string eaName)
        {
            int offset = 0;
            while (offset + 8 <= length)
            {
                int next = BitConverter.ToInt32(buffer, offset);
                int nameLength = buffer[offset + 5];
                int nameStart = offset + 8;
                int nameEnd = nameStart + nameLength;
                if (nameEnd > length)
                    break;

                string name = Encoding.ASCII.GetString(buffer, nameStart, nameLength);
                if (string.Equals(name, eaName, StringComparison.OrdinalIgnoreCase))
                    return true;

                if (next <= 0 || offset + next > length)
                    break;
                offset += next;
            }

            return false;
        }
    }
}
