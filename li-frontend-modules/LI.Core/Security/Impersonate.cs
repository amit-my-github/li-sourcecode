using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace LI.Core.Security
{
    /// <summary>
    /// Impersonate class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class Impersonate : IImpersonate
    {
        #region "Variables and Constants"

        /// <summary>
        /// The logo N32 logon interactive
        /// </summary>
        private const int LogOn32LogOnInteractive = 2;

        /// <summary>
        /// The logo N32 provider default
        /// </summary>
        private const int LogOn32ProviderDefault = 0;

        /// <summary>
        /// The logo N32 logon new credentials
        /// </summary>
        private const int LogOn32LogOnNewCredentials = 9;

        /// <param name="lpxzUserName">The LPXZ username.</param>
        /// <param name="lpszDomain">The LPSZ domain.</param>
        /// <param name="lpszPassword">The lpszpassword.</param>
        /// <param name="dwLogOnType">Type of the dw logon.</param>
        /// <param name="dwLogOnProvider">The dw logon provider.</param>
        /// <param name="phToken">The ph token.</param>
        /// <returns>
        /// Returns Int64
        /// </returns>
        [SuppressMessage("Microsoft.Interoperability", "CA1401:PInvokesShouldNotBeVisible")]
        [SuppressMessage("Microsoft.Interoperability", "CA1400:PInvokeEntryPointsShouldExist")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "dw")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "lpsz")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "lpxz")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "ph")]
        [SuppressMessage("Microsoft.Globalization", "CA2101:SpecifyMarshalingForPInvokeStringArguments", MessageId = "1")]
        [SuppressMessage("Microsoft.Globalization", "CA2101:SpecifyMarshalingForPInvokeStringArguments", MessageId = "2")]
        [SuppressMessage("Microsoft.Globalization", "CA2101:SpecifyMarshalingForPInvokeStringArguments", MessageId = "0")]
        [SuppressMessage("Microsoft.Design", "CA1060:MovePInvokesToNativeMethodsClass")]
        [DllImport("advapi32.dll")]
        private static extern long LogonUserA(string lpxzUserName,
                                            string lpszDomain,
                                            string lpszPassword,
                                            int dwLogOnType,
                                            int dwLogOnProvider,
                                            out IntPtr phToken);
        /// <summary>
        /// Duplicates the token.
        /// </summary>
        /// <param name="existingTokenHandle">The existing token handle.</param>
        /// <param name="impersonationLevel">The impersonation level.</param>
        /// <param name="duplicateTokenHandle">The duplicate token handle.</param>
        /// <returns>
        /// Returns Int64
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1060:MovePInvokesToNativeMethodsClass")]
        [SuppressMessage("Microsoft.Interoperability", "CA1401:PInvokesShouldNotBeVisible")]
        [SuppressMessage("Microsoft.Portability", "CA1901:PInvokeDeclarationsShouldBePortable", MessageId = "return")]
        [DllImport("advapi32.dll")]
        private static extern long DuplicateToken(IntPtr existingTokenHandle,
                                            int impersonationLevel,
                                            out IntPtr duplicateTokenHandle);
        /// <summary>
        /// Reverts to self.
        /// </summary>
        /// <returns>
        /// Returns Int64
        /// </returns>
        [SuppressMessage("Microsoft.Interoperability", "CA1401:PInvokesShouldNotBeVisible")]
        [SuppressMessage("Microsoft.Design", "CA1060:MovePInvokesToNativeMethodsClass")]
        [SuppressMessage("Microsoft.Portability", "CA1901:PInvokeDeclarationsShouldBePortable", MessageId = "return")]
        [DllImport("advapi32.dll")]
        private static extern long RevertToSelf();

        //Declare Auto Function CloseHandle Lib "Kernel32.dll" (ByVal handle As IntPtr) As Long        
        /// <summary>
        /// Closes the handle.
        /// </summary>
        /// <param name="handle">The handle.</param>
        /// <returns>
        /// Returns Int64
        /// </returns>
        [SuppressMessage("Microsoft.Interoperability", "CA1401:PInvokesShouldNotBeVisible")]
        [SuppressMessage("Microsoft.Design", "CA1060:MovePInvokesToNativeMethodsClass")]
        [DllImport("Kernel32.dll")]
        private static extern long CloseHandle(IntPtr handle);

        /// <summary>
        /// The impersonation context
        /// </summary>
        [SuppressMessage("Microsoft.Usage", "CA2211:NonConstantFieldsShouldNotBeVisible")]
        private WindowsImpersonationContext _impersonationContext;
        #endregion

        #region methods        
        /// <summary>
        /// Impersonates the valid user.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="domain">The domain.</param>
        /// <param name="password">The password.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public bool ImpersonateValidUser(string userName, string domain, string password)
        {
            var token = IntPtr.Zero;
            var tokenDuplicate = IntPtr.Zero;
            var impersonateValidUser = false;
            if (Convert.ToBoolean(RevertToSelf()))
            {
                WindowsIdentity tempWindowsIdentity;
                if (LogonUserA(userName, domain, password, LogOn32LogOnInteractive, LogOn32ProviderDefault, out token) != 0)
                {
                    if (DuplicateToken(token, 2, out tokenDuplicate) == 0)
                    {
                        tempWindowsIdentity = new WindowsIdentity(tokenDuplicate);
                        _impersonationContext = tempWindowsIdentity.Impersonate();
                        if (_impersonationContext != null)
                        {
                            impersonateValidUser = true;
                        }
                    }
                }
                else if (LogonUserA(userName, domain, password, LogOn32LogOnNewCredentials, LogOn32ProviderDefault, out token) != 0 && DuplicateToken(token, 2, out tokenDuplicate) == 0)
                {
                    tempWindowsIdentity = new WindowsIdentity(tokenDuplicate);
                    _impersonationContext = tempWindowsIdentity.Impersonate();
                    if (_impersonationContext != null)
                    {
                        impersonateValidUser = true;
                    }
                }
            }
            if (!tokenDuplicate.Equals(IntPtr.Zero))
            {
                CloseHandle(tokenDuplicate);
            }
            if (token.Equals(IntPtr.Zero))
            {
                CloseHandle(token);
            }

            return impersonateValidUser;
        }

        /// <summary>
        /// Reverts impersonation
        /// </summary>
        /// <remarks></remarks>
        public void UndoImpersonation()
        {
            _impersonationContext.Undo();
        }
        #endregion
    }
}
