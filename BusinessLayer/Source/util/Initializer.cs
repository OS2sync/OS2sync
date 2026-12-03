using Organisation.IntegrationLayer;
using System.Net;
using System.Runtime.CompilerServices;

namespace Organisation.BusinessLayer
{
    public static class Initializer
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static void Init()
        {
            // force static initialization
            if (OrganisationRegistryProperties.AppSettings.Cvr != null)
            {
                ;
            }
        }
    }
}
