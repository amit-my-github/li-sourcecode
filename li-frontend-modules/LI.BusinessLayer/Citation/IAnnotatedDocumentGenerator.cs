using LI.Model.BusinessModel.Dossier;
using System.Collections.Generic;

namespace LI.BusinessLayer.Citation
{
	/// <summary>
	/// Interface for the i annotated document generator.
	/// </summary>
	/// <seealso cref="IBusinessBase" />
	public interface IAnnotatedDocumentGenerator : IBusinessBase
	{
		#region Methods

		/// <summary>
		/// Uploads the annotated file.
		/// </summary>
		/// <param name="uniqueId">The unique identifier.</param>
		/// <param name="citations">The citations.</param>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns whether the file has been uploaded or not.
		/// </returns>
		bool Upload(string uniqueId, ICollection<Citations> citations, int userId);

		#endregion
	}
}
