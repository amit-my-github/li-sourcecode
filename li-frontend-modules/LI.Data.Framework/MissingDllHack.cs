using System.Data.Entity.SqlServer;

namespace LI.Data.Framework
{
    /// <summary>
    /// Missing DLL hack class
    /// </summary>
    internal static class MissingDllHack
    {
        //The Entity Framework provider type 'System.Data.Entity.SqlServer.SqlProviderServices, EntityFramework.SqlServer' registered in the application config file for
        //the ADO.NET provider with invariant name 'System.Data.SqlClient' could not be loaded. Make sure that the assembly-qualified name is used and that the assembly is available
        //to the running application.See http://go.microsoft.com/fwlink/?LinkId=260882 for more information.

        // ReSharper disable once UnusedMember.Local
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields")]
        private static readonly SqlProviderServices Instance = SqlProviderServices.Instance;
    }
}
