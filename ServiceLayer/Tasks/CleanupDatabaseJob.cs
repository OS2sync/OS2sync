using Organisation.SchedulingLayer;
using Quartz;
using System.Threading.Tasks;

namespace Organisation.ServiceLayer
{
    [DisallowConcurrentExecution]
    public class CleanupDatabaseJob : IJob
    {
        private static log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public async Task Execute(IJobExecutionContext context) => await Task.Run(() => 
        {
            log.Info("Executing Cleanup Database Job");

            var orgUnitDao = new OrgUnitDao();
            long ouCount = orgUnitDao.CleanupCount();
            orgUnitDao.Cleanup();

            var userDao = new UserDao();
            long userCount = userDao.CleanupCount();
            userDao.Cleanup();

            new EmailService().Send(ouCount, userCount);

            log.Info("Finished executing Cleanup Database Job");
        });
    }
}