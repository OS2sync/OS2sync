using IntegrationLayer.OrganisationAdministration;
using System;
using System.IO;
using System.Net;
using System.ServiceModel;

namespace Organisation.IntegrationLayer
{
    internal class OrganisationAdministrationStub
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public void DeleteEverything(string organisationUuidToKeep, string organisationEnhedUuidToKeep)
        {

            log.Warn("Attempting to delete ALL data");

            OrganisationAdministrationPortType channel = StubUtil.CreateChannel<OrganisationAdministrationPortType>(OrganisationAdministrationStubHelper.SERVICE, "FysiskSlet");

            FysiskSletInputType input = new FysiskSletInputType();
            input.OrganisationEnhedUUID = organisationEnhedUuidToKeep;
            input.OrganisationUUID = organisationUuidToKeep;

            fysisksletRequest request = new fysisksletRequest();
            request.FysiskSletInput = input;

            try
            {
                fysisksletResponse response = channel.fysisksletAsync(request).Result;
                int statusCode = Int32.Parse(response.FysiskSletOutput.StandardRetur.StatusKode);
                if (statusCode != 20)
                {
                    string message = StubUtil.ConstructSoapErrorMessage(statusCode, "FysiskSlet", OrganisationAdministrationStubHelper.SERVICE, response.FysiskSletOutput.StandardRetur.FejlbeskedTekst);
                    log.Error(message);
                    throw new SoapServiceException(message);
                }

                log.Warn("All data is now deleted");
            }
            catch (Exception ex) when (ex is CommunicationException || ex is IOException || ex is TimeoutException || ex is WebException || ex is AggregateException)
            {
                throw StubUtil.CheckForTemporaryError(ex, "FysiskSlet", "OrganisationAdministration");
            }
        }
    }
}