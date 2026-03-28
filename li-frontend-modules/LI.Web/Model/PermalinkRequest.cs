using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.ModelBinder;
using System.Web.Mvc;

namespace LI.Web.Model
{
	/// <summary>
	/// Permalink request class
	/// </summary>
	[ModelBinder(typeof(AliasModelBinder))]
	public class PermalinkRequest
	{
		/// <summary>
		/// Gets or sets the publication title identifier.
		/// </summary>
		/// <value>
		/// The publication title identifier.
		/// </value>
		[BindAlias("pubId")]
		public int? PublicationTitleId { get; set; }

		/// <summary>
		/// Gets or sets the is open from personal homepage.
		/// </summary>
		/// <value>
		/// The is open from personal homepage.
		/// </value>
		[BindAlias("isFromPhp")]
		public bool? IsOpenFromPersonalHomepage { get; set; }

		/// <summary>
		/// Gets or sets the dossier note UUID.
		/// </summary>
		/// <value>
		/// The dossier note UUID.
		/// </value>
		[BindAlias("dnId")]
		public string DossierNoteUuid { get; set; }

		/// <summary>
		/// Gets or sets the source identifier.
		/// </summary>
		/// <value>
		/// The source identifier.
		/// </value>
		public string SourceId { get; set; }

		/// <summary>
		/// Gets or sets the source.
		/// </summary>
		/// <value>
		/// The source.
		/// </value>
		public string Source { get; set; }

		/// <summary>
		/// Gets or sets the is browse mode.
		/// </summary>
		/// <value>
		/// The is browse mode.
		/// </value>
		[BindAlias("bm")]
		public bool? IsBrowseMode { get; set; }

		/// <summary>
		/// Gets or sets the without fallback.
		/// </summary>
		/// <value>
		/// The without fallback.
		/// </value>
		[BindAlias("wf")]
		public bool? WithoutFallback { get; set; }

		/// <summary>
		/// Gets or sets the page number.
		/// </summary>
		/// <value>
		/// The page number.
		/// </value>
		[BindAlias("pn")]
		public int PageNumber { get; set; }

		/// <summary>
		/// Gets or sets the annotation identifier.
		/// </summary>
		/// <value>
		/// The annotation identifier.
		/// </value>
		[BindAlias("aid")]
		public string AnnotationId { get; set; }

		/// <summary>
		/// Gets or sets the unique identifier.
		/// </summary>
		/// <value>
		/// The unique identifier.
		/// </value>
		public string UniqueId { get; set; }
	}
}