using System;
using System.Runtime.InteropServices;
using System.Security.Principal;

public class AuthHelper
{
    public const int LOGON32_LOGON_INTERACTIVE = 2;
    public const int LOGON32_PROVIDER_DEFAULT = 0;

    [DllImport("advapi32.dll")]
    public static extern int LogonUserA(String lpszUserName,
        String lpszDomain,
        String lpszPassword,
        int dwLogonType,
        int dwLogonProvider,
        ref IntPtr phToken);
    [DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    public static extern int DuplicateToken(IntPtr hToken,
        int impersonationLevel,
        ref IntPtr hNewToken);

    [DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    public static extern bool RevertToSelf();

    [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
    public static extern bool CloseHandle(IntPtr handle);

    public static WindowsIdentity GetWindowsIdentityForUser(String userName, String password, String domain)
    {
        WindowsIdentity result = null;

        IntPtr token = IntPtr.Zero;
        IntPtr tokenDuplicate = IntPtr.Zero;

        if (RevertToSelf())
            if (LogonUserA(userName, domain, password, LOGON32_LOGON_INTERACTIVE, LOGON32_PROVIDER_DEFAULT, ref token) != 0)
                if (DuplicateToken(token, 2, ref tokenDuplicate) != 0)
                {
                    result = new WindowsIdentity(tokenDuplicate);
                    if (result != null) return result;
                }

        if (token != IntPtr.Zero) CloseHandle(token);
        if (tokenDuplicate != IntPtr.Zero) CloseHandle(tokenDuplicate);

        return result;
    }
}