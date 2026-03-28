using LI.Model.BusinessModel.Company;

namespace LI.BusinessLayer.Company.Cleanup
{
    /// <summary>
    /// Interface for the comapmy status report provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ICompanyStatusReportProvider : IBusinessBase
    {
        /// <summary>
        /// Users the clean up report file.
        /// </summary>
        /// <param name="emailNotification">The email notification.</param>
        /// <returns></returns>
        byte[] CleanUpReportFile(CleanupEmailNotification emailNotification);
    }
}
