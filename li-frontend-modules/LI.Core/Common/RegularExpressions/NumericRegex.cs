
namespace LI.Core.Common.RegularExpressions
{
	/// <summary>
	/// Numeric regex class.
	/// </summary>
	public static class NumericRegex
	{
		/// <summary>
		/// The digit
		/// </summary>
		public const string Digit = @"^\d+$";

		/// <summary>
		/// The decimal with five digit in integral part
		/// </summary>
		public const string DecimalWithFiveDigitInIntegralPart = @"^\d{1,5}(\.\d{1,2})?$";

		/// <summary>
		/// The isbn number
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
		public const string IsbnNumber = @"^\d{13}$";

		/// <summary>
		/// The decimal
		/// </summary>
		public const string Decimal = @"^\d{1,5}(\.\d{1,2})?$";

		/// <summary>
		/// The float
		/// </summary>
		public const string Float = @"^\d*\.?\d+$";

	}
}
