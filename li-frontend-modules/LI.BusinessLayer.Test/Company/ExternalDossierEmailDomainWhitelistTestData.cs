using System.Collections.Generic;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Company;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Suggestions test data class
    /// </summary>
    public static class ExternalDossierEmailDomainWhitelistTestData
    {
        #region Properties

        /// <summary>
        /// Gets the external dossier email domain whitelist.
        /// </summary>
        /// <value>
        /// The external dossier email domain whitelist.
        /// </value>
        public static List<Data.Entity.ExternalDossierEmailDomainWhitelist> ExternalDossierEmailDomainWhitelists
        {
            get
            {
                return new List<Data.Entity.ExternalDossierEmailDomainWhitelist>
                {
                    new Data.Entity.ExternalDossierEmailDomainWhitelist { Id = 1, CompanyId = 1,EmailDomain = "abc.com",CreatedBy = 32},
                    new Data.Entity.ExternalDossierEmailDomainWhitelist { Id = 1, CompanyId = 1,EmailDomain = "abc1.com",CreatedBy = 32},
                    new Data.Entity.ExternalDossierEmailDomainWhitelist { Id = 1, CompanyId = 1,EmailDomain = "abc2.com",CreatedBy = 32},
                    new Data.Entity.ExternalDossierEmailDomainWhitelist { Id = 1, CompanyId = 1,EmailDomain = "abc3.com",CreatedBy = 32}
                };
            }
        }

        /// <summary>
        /// Gets the external dossier email domain whitelist.
        /// </summary>
        /// <value>
        /// The external dossier email domain whitelist.
        /// </value>
        public static List<Data.Entity.ExternalDossierEmailDomainWhitelist> ExternalDossierEmailDomainWhitelistsNull
        {
            get
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the external dossier email domain whitelist.
        /// </summary>
        /// <value>
        /// The external dossier email domain whitelist.
        /// </value>
        public static List<ExternalDossierEmailDomainWhitelist> ExternalDossierCompany
        {
            get
            {
                return new List<ExternalDossierEmailDomainWhitelist>
                {
                    new ExternalDossierEmailDomainWhitelist { Id = 1, CompanyId = 1,EmailDomain = "abc.com",CreatedBy = 32,SendExternalDossierWhitelistRemoveData =RemoveWhitelistSendMailData[0] },
                    new ExternalDossierEmailDomainWhitelist { Id = 1, CompanyId = 1,EmailDomain = "abc1.com",CreatedBy = 32,SendExternalDossierWhitelistRemoveData =RemoveWhitelistSendMailData[0]},
                    new ExternalDossierEmailDomainWhitelist { Id = 1, CompanyId = 1,EmailDomain = "abc2.com",CreatedBy = 32,SendExternalDossierWhitelistRemoveData =RemoveWhitelistSendMailData[0]},
                    new ExternalDossierEmailDomainWhitelist { Id = 1, CompanyId = 1,EmailDomain = "abc3.com",CreatedBy = 32,SendExternalDossierWhitelistRemoveData =RemoveWhitelistSendMailData[0]}
                };
            }
        }

        /// <summary>
        /// Gets the remove white list send mail data.
        /// </summary>
        /// <value>
        /// The remove white list send mail data.
        /// </value>
        public static List<SendExternalDossierWhitelistRemoveData> RemoveWhitelistSendMailData
        {
            get
            {
                return new List<SendExternalDossierWhitelistRemoveData>
                {
                    new SendExternalDossierWhitelistRemoveData { CompanyName = "New comp",DossierName = "New Dossier",OwnerEmail = "abc@gatewaytechnolabs.co.in",OwnerName = "abc",SharedDossierId = 1,UserEmail = "userabc@gatewaytechnolabs.co.in"},
                    new SendExternalDossierWhitelistRemoveData { CompanyName = "New comp",DossierName = "New Dossier",OwnerEmail = "abc@gatewaytechnolabs.co.in",OwnerName = "abc",SharedDossierId = 1,UserEmail = "userabc@gatewaytechnolabs.co.in"},
                    new SendExternalDossierWhitelistRemoveData { CompanyName = "New comp",DossierName = "New Dossier",OwnerEmail = "abc@gatewaytechnolabs.co.in",OwnerName = "abc",SharedDossierId = 1,UserEmail = "userabc@gatewaytechnolabs.co.in"}
                    };
            }
        }

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <value>
        /// The dossiers.
        /// </value>
        public static List<DossierDTO> Dossiers
        {
            get
            {
                return new List<DossierDTO>
                {
                    new DossierDTO { Name = "New Dossier",UserEmail = "abc@gatewaytechnolabs.co.in",UserFullName = "abc",ID = 1},
                    new DossierDTO { Name = "New Dossier",UserEmail = "abc@gatewaytechnolabs.co.in",UserFullName = "abc",ID = 1},
                    new DossierDTO { Name = "New Dossier",UserEmail = "abc@gatewaytechnolabs.co.in",UserFullName = "abc",ID = 1}
                    };
            }
        }

        #endregion
    }
}
