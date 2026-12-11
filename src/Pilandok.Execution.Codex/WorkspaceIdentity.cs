using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace Pilandok.Execution.Codex;

/// <summary>
/// Directory identity. Identity is the object identity the operating system
/// assigns to a directory, not its path text: on Windows the volume serial
/// number plus the file index, on Linux the device id plus the inode number.
/// Two different directories at the same path therefore produce different
/// identities, which is what makes substitution detectable.
/// </summary>
internal static class WorkspaceIdentity
{
    /// <summary>
    /// Gets whether this runtime can establish a stable directory identity.
    /// Unsupported runtimes must refuse admission rather than silently weaken
    /// the execution contract.
    /// </summary>
    public static bool IsSupported =>
        OperatingSystem.IsWindows() || (OperatingSystem.IsLinux() && IntPtr.Size == 8);

    /// <summary>
    /// Gets the identity token for an existing file, or null when the file
    /// does not exist or the platform cannot establish identity. Uses the
    /// same volume-serial-plus-file-index (Windows) and dev-plus-inode
    /// (Linux) object identity as directories.
    /// </summary>
    public static string? TryGetFile(string file)
    {
        if (!File.Exists(file))
        {
            return null;
        }

        try
        {
            if (OperatingSystem.IsWindows())
            {
                return TryGetWindows(file);
            }

            return OperatingSystem.IsLinux() && IntPtr.Size == 8 ? TryGetLinux(file) : null;
        }
        catch (Exception exception) when (
            exception is DllNotFoundException or EntryPointNotFoundException or NotSupportedException)
        {
            return null;
        }
    }

    /// <summary>
    /// Gets the identity token for an existing directory, or null when the
    /// directory does not exist or the platform cannot establish identity.
    /// </summary>
    public static string? TryGet(string directory)
    {
        if (!Directory.Exists(directory))
        {
            return null;
        }

        try
        {
            if (OperatingSystem.IsWindows())
            {
                return TryGetWindows(directory);
            }

            return OperatingSystem.IsLinux() && IntPtr.Size == 8 ? TryGetLinux(directory) : null;
        }
        catch (Exception exception) when (
            exception is DllNotFoundException or EntryPointNotFoundException or NotSupportedException)
        {
            return null;
        }
    }

    private static string? TryGetWindows(string directory)
    {
        using var handle = CreateFileW(
            directory,
            FileReadAttributes,
            ShareReadWriteDelete,
            IntPtr.Zero,
            OpenExisting,
            FileFlagBackupSemantics,
            IntPtr.Zero);
        if (handle.IsInvalid || !GetFileInformationByHandle(handle, out var information))
        {
            return null;
        }

        var index = ((ulong)information.FileIndexHigh << 32) | information.FileIndexLow;
        return $"win32:{information.VolumeSerialNumber:x8}:{index:x16}";
    }

    private static string? TryGetLinux(string directory)
    {
        // The first sixteen bytes of struct stat are st_dev followed by st_ino
        // on linux-x64 and linux-arm64, for both glibc and musl. Only those two
        // fields are read; the remainder of the structure is platform-specific
        // and deliberately ignored.
        var buffer = new byte[256];
        if (Stat(directory, buffer) != 0)
        {
            return null;
        }

        var device = BitConverter.ToUInt64(buffer, 0);
        var inode = BitConverter.ToUInt64(buffer, 8);
        return $"unix:{device:x16}:{inode:x16}";
    }

    private const uint FileReadAttributes = 0x0000_0080;
    private const uint ShareReadWriteDelete = 0x0000_0007;
    private const uint OpenExisting = 3;
    private const uint FileFlagBackupSemantics = 0x0200_0000;

    [StructLayout(LayoutKind.Sequential)]
    private struct ByHandleFileInformation
    {
        public uint FileAttributes;
        public uint CreationTimeLow;
        public uint CreationTimeHigh;
        public uint LastAccessTimeLow;
        public uint LastAccessTimeHigh;
        public uint LastWriteTimeLow;
        public uint LastWriteTimeHigh;
        public uint VolumeSerialNumber;
        public uint FileSizeHigh;
        public uint FileSizeLow;
        public uint NumberOfLinks;
        public uint FileIndexHigh;
        public uint FileIndexLow;
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern SafeFileHandle CreateFileW(
        string fileName,
        uint desiredAccess,
        uint shareMode,
        IntPtr securityAttributes,
        uint creationDisposition,
        uint flagsAndAttributes,
        IntPtr templateFile);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetFileInformationByHandle(
        SafeFileHandle file,
        out ByHandleFileInformation information);

    [DllImport("libc", EntryPoint = "stat", SetLastError = true, CharSet = CharSet.Ansi)]
    private static extern int Stat([MarshalAs(UnmanagedType.LPUTF8Str)] string path, [Out] byte[] buffer);
}
