using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

namespace AutoNumber.Infrastructure;

/// <summary>
/// AutoNumber's entry in Explorer's "Senden an" menu: a shortcut in the user's SendTo folder.
/// The app manages it itself instead of the installer, because it belongs to the Windows user
/// (the installer may run under an administrator account) and because it then also works for the
/// ZIP version. The shortcut itself is the setting, so nothing is stored in settings.json. The
/// uninstaller deletes it, see <c>[UninstallDelete]</c> in setup.iss.
/// </summary>
public static class SendToShortcut
{
    private static string ShortcutPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.SendTo), "AutoNumber.lnk");

    public static bool Exists => File.Exists(ShortcutPath);

    /// <summary>
    /// Creates or removes the shortcut. One that starts another existing copy of AutoNumber is
    /// left alone. Returns null on success, otherwise a user-facing message.
    /// </summary>
    public static string? Apply(bool enabled)
    {
        try
        {
            if (!enabled)
            {
                if (Exists)
                {
                    File.Delete(ShortcutPath);
                    AppLog.Info("SendTo: shortcut removed");
                }
            }
            else if (!Exists || !File.Exists(ReadTarget()))
            {
                Create(Environment.ProcessPath!);
                AppLog.Info($"SendTo: shortcut to '{Environment.ProcessPath}' created");
            }

            return null;
        }
        catch (Exception ex)
        {
            AppLog.Error($"SendTo: '{ShortcutPath}' could not be changed", ex);
            return $"Der Eintrag im Menü \"Senden an\" konnte nicht geändert werden:\n\n{ex.Message}";
        }
    }

    /// <summary>Points the shortcut to this program if its target is gone, e.g. after moving the ZIP version.</summary>
    public static void RepairIfBroken()
    {
        if (Exists)
        {
            Apply(enabled: true);
        }
    }

    private static string ReadTarget()
    {
        var link = (IShellLinkW)new ShellLink();
        ((IPersistFile)link).Load(ShortcutPath, 0);

        var target = new StringBuilder(1024);
        link.GetPath(target, target.Capacity, IntPtr.Zero, 0);
        return target.ToString();
    }

    private static void Create(string target)
    {
        var link = (IShellLinkW)new ShellLink();
        link.SetPath(target);
        link.SetWorkingDirectory(Path.GetDirectoryName(target)!);
        link.SetDescription("Bild mit AutoNumber öffnen");
        ((IPersistFile)link).Save(ShortcutPath, true);
    }

    [ComImport, Guid("00021401-0000-0000-C000-000000000046")]
    private class ShellLink;

    // All methods up to the last one used, in vtable order
    [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("000214F9-0000-0000-C000-000000000046")]
    private interface IShellLinkW
    {
        void GetPath([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder file, int maxPath, IntPtr findData, uint flags);
        void GetIDList(out IntPtr idList);
        void SetIDList(IntPtr idList);
        void GetDescription([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder name, int maxName);
        void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string name);
        void GetWorkingDirectory([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder dir, int maxPath);
        void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string dir);
        void GetArguments([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder args, int maxPath);
        void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string args);
        void GetHotkey(out short hotkey);
        void SetHotkey(short hotkey);
        void GetShowCmd(out int showCmd);
        void SetShowCmd(int showCmd);
        void GetIconLocation([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder iconPath, int maxPath, out int icon);
        void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string iconPath, int icon);
        void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string path, uint reserved);
        void Resolve(IntPtr hwnd, uint flags);
        void SetPath([MarshalAs(UnmanagedType.LPWStr)] string file);
    }
}
