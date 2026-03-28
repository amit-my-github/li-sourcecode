using LI.Model.BusinessModel.Dossier;
using System.Collections.Generic;
using System.Net;

namespace LI.BusinessLayer.Citation
{
	/// <summary>
	/// Interface for the PDF annotator.
	/// </summary>
	/// <seealso cref="IBusinessBase" />
	public interface IPdfAnnotator : IBusinessBase
	{
		#region Method

		/// <summary>
		/// Generates the highlighted text PDF.
		/// </summary>
		/// <param name="citations">The citations.</param>
		/// <param name="fileData">The file data.</param>
		/// <returns>
		/// Returns bytes of highlighted text Pdf
		/// </returns>
		/// <exception cref="WebException"></exception>
		byte[] GenerateHighlightedTextPdf(ICollection<Citations> citations, byte[] fileData);

		#endregion
	}
}
