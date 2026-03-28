using LI.BusinessLayer.Document.Data;
using System.Collections.Generic;

namespace LI.BusinessLayer.Document.Decaf
{
	/// <summary>
	/// An interface for decisions, claims, arguments and facts related information client.
	/// </summary>
	/// <seealso cref="IBusinessBase" />
	public interface IDecafClient : IBusinessBase
	{
		#region Method

		/// <summary>
		/// Gets the information.
		/// </summary>
		/// <param name="searchNumbers">The search numbers.</param>
		/// <param name="token">The token.</param>
		/// <returns>
		/// Returns Decaf response
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#")]
		DecafResponse GetInformation(ICollection<string> searchNumbers, string token);

		/// <summary>
		/// Gets the access token.
		/// </summary>
		/// <returns>
		/// Returns the access token.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		string GetAccessToken();

		#endregion
	}
}