using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.OpenAI
{
	/// <summary>
	/// Query assistant configuration repository class
	/// </summary>
	/// <seealso cref="RepositoryBase" />
	/// <seealso cref="IQueryAssistantConfigurationRepository" />
	public class QueryAssistantConfigurationRepository : RepositoryBase, IQueryAssistantConfigurationRepository
	{
		#region Methods

		/// <summary>
		/// Gets the active configuration.
		/// </summary>
		/// <returns>
		/// Returns Query assistant configuration
		/// </returns>
		public QueryAssistantConfiguration GetActiveConfiguration()
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.QueryAssistantConfigurations.Where(x => x.IsActive).OrderByDescending(x => x.CreatedOn).FirstOrDefault();
			}
		}

		/// <summary>
		/// Gets the configurations.
		/// </summary>
		/// <param name="startOffset">The start offset.</param>
		/// <param name="pageSize">Size of the page.</param>
		/// <returns>
		/// Returns collection of configurations.
		/// </returns>
		public ICollection<QueryAssistantConfiguration> GetConfigurations(int startOffset, int pageSize)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.QueryAssistantConfigurations.OrderByDescending(x=>x.IsActive).ThenByDescending(x => x.CreatedOn).Skip(startOffset).Take(pageSize).ToList();
			}
		}

		/// <summary>
		/// Gets the configuration details.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <returns>
		/// Returns Query assistant configuration
		/// </returns>
		public QueryAssistantConfiguration GetConfigurationDetails(long id)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.QueryAssistantConfigurations.Where(x => x.Id == id).FirstOrDefault();
			}
		}

		/// <summary>
		/// Saves the specified configuration.
		/// </summary>
		/// <param name="configuration">The configuration.</param>
		public void Save(QueryAssistantConfiguration configuration)
		{
			if (configuration != null)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					ctx.QueryAssistantConfigurations.Add(configuration);
					ctx.SaveChanges();		
				}
			}
		}

		/// <summary>
		/// Changes the status.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <param name="status">Status set to true when configuration is active.</param>
		/// <param name="userId">The user identifier.</param>
		public void ChangeStatus(long id, bool status, int userId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var configuration = ctx.QueryAssistantConfigurations.FirstOrDefault(x => x.Id == id);
				if (configuration != null)
				{
					if(status)
					{
						configuration.LastActivatedOn = DateTime.Now;
					}
					else
					{
						configuration.LastDeactivatedOn = DateTime.Now;
					}
					configuration.IsActive = status;
					configuration.ModifiedBy = userId;
					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Updates the status.
		/// </summary>
		public void UpdateStatus()
		{
			using(var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var activatedConfiguration = ctx.QueryAssistantConfigurations.FirstOrDefault(x => x.IsActive);
				if (activatedConfiguration != null)
				{
					activatedConfiguration.IsActive = false;
					activatedConfiguration.LastDeactivatedOn = DateTime.Now;
					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Gets the total configurations.
		/// </summary>
		/// <returns>
		/// Returns total count of configurations.
		/// </returns>
		public int GetTotalConfigurations()
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.QueryAssistantConfigurations.Count();
			}
		}

		#endregion
	}
}
