using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// excel generator class
    /// </summary>
    public interface IExcelGenerator : IBusinessBase
    {
        /// <summary>
        /// Exports the specified users.
        /// </summary>
        /// <param name="users">users.</param>
        /// <returns>
        /// Byte array of user details
        /// </returns>
        byte[] Export(List<UserData> users);
    }
}
