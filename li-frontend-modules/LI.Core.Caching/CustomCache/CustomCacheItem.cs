using System;

namespace LI.Core.Caching.CustomCache
{
	/// <summary>
	/// Custom cache item class
	/// </summary>
	/// <typeparam name="T">Type of data</typeparam>
	[Serializable]
	internal class CustomCacheItem<T>
	{
		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the CustomCacheItem class.
		/// </summary>
		public CustomCacheItem()
		{
			AddedOn = DateTime.Now;
		}

		#endregion

		#region Properties
		
		/// <summary>
		/// Gets or sets the version.
		/// </summary>
		/// <value>
		/// The version.
		/// </value>
		public string Version { get; set; }

		/// <summary>
		/// Gets or sets the data.
		/// </summary>
		/// <value>
		/// The data.
		/// </value>
		public T Data { get; set; }

		/// <summary>
		/// Gets or sets the added on.
		/// </summary>
		/// <value>
		/// The added on.
		/// </value>
		public DateTime AddedOn { get; set; }

		#endregion
	}
}
