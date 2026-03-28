using LI.Model.BusinessModel.HelpCenter.Email;
using System.Data;

namespace LI.BusinessLayer.HelpCenter.Email
{
    /// <summary>
    /// Interface for help center html generator class
    /// </summary>
    public interface IHelpCenterHtmlGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Generates the specified help center details.
        /// </summary>
        /// <param name="helpCenterDetails">The help center details.</param>
        /// <returns></returns>
        EmailHtmlProvider Generate(DataSet helpCenterDetails);

        #endregion
    }
}
