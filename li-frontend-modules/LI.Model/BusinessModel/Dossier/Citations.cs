using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
	/// <summary>
	/// Citations class
	/// </summary>
	public class Citations
	{
		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="Citations"/> class.
		/// </summary>
		public Citations()
		{ 
			Text = new List<string>();
		}

		#endregion

		#region Properties

		/// <summary>
		/// Gets or sets the text.
		/// </summary>
		/// <value>
		/// The text.
		/// </value>
		public ICollection<string> Text { get; private set; }

		/// <summary>
		/// Gets or sets the document identifier.
		/// </summary>
		/// <value>
		/// The document identifier.
		/// </value>
		public string DocumentId { get; set; }

		/// <summary>
		/// Gets or sets the citation.
		/// </summary>
		/// <value>
		/// The citation.
		/// </value>
		public string Citation { get; set; }

		#endregion

	}
}