using System.Collections.Generic;
using LI.Model.BusinessModel.Company;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Knowhow test data class
    /// </summary>
    public static class KnowhowTestData
    {
        #region Properties

        /// <summary>
        /// Gets the get customer integration.
        /// </summary>
        /// <value>
        /// The get customer integration.
        /// </value>
        public static List<KnowhowCustomerIntegrationData> GetCustomerIntegration
        {
            get
            {
                return new List<KnowhowCustomerIntegrationData>
                {
                    new KnowhowCustomerIntegrationData { AccountName = "Account-1", AccountPassword = "xyz@-1",RemotePath ="http://www.url1.comx",LibrarySystemName = "Bibis"},
                    new KnowhowCustomerIntegrationData { AccountName = "Account-2", AccountPassword = "abc@-1",RemotePath ="http://www.url2.comx",LibrarySystemName = "File scanner"},
                    new KnowhowCustomerIntegrationData { AccountName = "Account-3", AccountPassword = "efg@-1",RemotePath ="http://www.url3.comx",LibrarySystemName = "CardBox"},
                };
            }
        }

        /// <summary>
        /// Gets the library systems.
        /// </summary>
        /// <value>
        /// The library systems.
        /// </value>
        public static Dictionary<int, string> LibrarySystems
        {
            get
            {
                return new Dictionary<int, string>
                {
                    {1,"Cardbox"},
                    {2,"FileScanner"},
                    {3,"Bibis"}
                };
            }
        }

        /// <summary>
        /// Registrations the codes.
        /// </summary>
        /// <returns>
        /// Returns registration codes
        /// </returns>
        public static List<SyncProgramRegistrationData> RegistrationCodes
        {
            get
            {
                return new List<SyncProgramRegistrationData>
                {
                    new SyncProgramRegistrationData {Id = 1,RegistrationName = "RegistrationA",RegistrationCode = "aaaa-bbbb-cccc-dddd"},
                    new SyncProgramRegistrationData {Id = 2,RegistrationName = "RegistrationA", RegistrationCode = "aaaa-cccc-bbbb-dddd"},
                    new SyncProgramRegistrationData {Id = 3,RegistrationName = "RegistrationA",RegistrationCode = "aaaa-bbbb-dddd-cccc"}
                };
            }
        }

        /// <summary>
        /// Gets the knowhow customer test data.
        /// </summary>
        /// <value>
        /// The knowhow customer test data.
        /// </value>
        public static KnowhowCustomerData KnowhowCustomerTestData
        {
            get
            {
                return new KnowhowCustomerData
                {
                    Id = 1,
                    ContactPersonEmail = "test@test.comx",
                    ContactPersonName = "Test contact",
                    ContactPersonTelephone = "1234568",
                    SyncProgramDownloadPath = "www.aaaa.bbbb",
                    TechnicalPersonEmail = "test@tech.comx",
                    TechnicalPersonName = "Test tech",
                    TechnicalPersonTelephone = "123456478",
                    IsNewKnowhowCustomer = true
                };
            }
        }

        #endregion
    }
}