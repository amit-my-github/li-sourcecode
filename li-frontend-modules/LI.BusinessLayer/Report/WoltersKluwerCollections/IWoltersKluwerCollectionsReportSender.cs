using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;

namespace LI.BusinessLayer.Report.WoltersKluwerCollections
{
	/// <summary>
	/// Interface for the wolters kluwer collections report sender.
	/// </summary>
	/// <seealso cref="IBusinessBase" />
	public interface IWoltersKluwerCollectionsReportSender : IBusinessBase
	{
		#region Methods

		/// <summary>
		/// Exports the specified wolters kluwer collections report request.
		/// </summary>
		/// <param name="woltersKluwerCollectionsReportRequest">The wolters kluwer collections report request.</param>
		void Export(WoltersKluwerCollectionsReportRequest woltersKluwerCollectionsReportRequest);

		/// <summary>
		/// Sends the specified wolters kluwer collections report request.
		/// </summary>
		/// <param name="woltersKluwerCollectionsReportRequest">The wolters kluwer collections report request.</param>
		void Send(WoltersKluwerCollectionsReportRequest woltersKluwerCollectionsReportRequest);

		#endregion
	}
}
