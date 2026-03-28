using LI.Model.BusinessModel.Dossier;
using System.Collections.Generic;

namespace LI.BusinessLayer.Citation
{
	/// <summary>
	/// Citation Acknowledgment Processor Interface
	/// </summary>
	public interface ICitationAcknowledgmentProcessor : IBusinessBase
	{
		#region Methods

		/// <summary>
		/// Processes the citations.
		/// </summary>
		/// <param name="uniqueId">The unique identifier.</param>
		/// <param name="citations">The citations.</param>
		void ProcessCitations(string uniqueId, ICollection<Citations> citations);

		#endregion
	}
}
