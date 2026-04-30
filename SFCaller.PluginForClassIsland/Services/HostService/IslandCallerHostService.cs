using SFCaller.Services.NotificationProvidersNew;
using ClassIsland.Core.Abstractions.Services;
using ClassIsland.Shared.Enums;
using SFCaller.Models;
using Microsoft.Extensions.Hosting;
using ControlzEx.Standard;
using Status = SFCaller.Models.Status;
using System.Windows;
using SFCaller.PluginForClassIsland.Models;
using SFCaller.Views.Windows;

namespace SFCaller.Services.SFCallerHostService
{
    public class SFCallerHostService : IHostedService
    {
        private ILessonsService LessonsService { get; }
        public IUriNavigationService UriNavigationService { get; }

        private void ImportOnBreakingTime(ILessonsService lessonsService)
        {

            if (Core.RandomImport(".\\Profile\\" + ((lessonsService?.NextClassSubject?.Name) ?? "Null") + "_" + (lessonsService?.NextClassSubject?.TeacherName ?? "Null") + "__WithBreaking.txt") != 0x3F000001)
                return;
            if (Core.RandomImport(".\\Profile\\" + (lessonsService?.NextClassSubject?.Name ?? "Null") + "__WithBreaking.txt") != 0x3F000001)
                return;
            if (Core.RandomImport(".\\Profile\\__BreakingTime.txt") != 0x3F000001)
                return;
            Core.RandomImport(".\\Profile\\__Default.txt");
        }
        private void ImportOnClass(ILessonsService lessonsService)
        {
            if (Core.RandomImport(".\\Profile\\" + ((lessonsService?.CurrentSubject?.Name) ?? "Null") + "_" + (lessonsService?.CurrentSubject?.TeacherName ?? "Null") + ".txt") != 0x3F000001)
                return;
            if (Core.RandomImport(".\\Profile\\" + (lessonsService?.CurrentSubject?.Name ?? "Null") + ".txt") != 0x3F000001)
                return;
            if (Core.RandomImport(".\\Profile\\" + ((lessonsService?.CurrentSubject?.Name) ?? "Null") + "_" + (lessonsService?.CurrentSubject?.TeacherName ?? "Null") + "__WithBreaking.txt") != 0x3F000001)
                return;
            if (Core.RandomImport(".\\Profile\\" + (lessonsService?.CurrentSubject?.Name ?? "Null") + "__WithBreaking.txt") != 0x3F000001)
                return;
            Core.RandomImport(".\\Profile\\__Default.txt");
        }
        public SFCallerHostService(Plugin plugin, IUriNavigationService uriNavigationService, ILessonsService lessonsService)
        {
            LessonsService = lessonsService;
            UriNavigationService = uriNavigationService;
            lessonsService.OnClass += (s, e) =>
            {
                Status.Instance.lessonstatu = lessonsService.CurrentState;
                ImportOnClass(lessonsService);

            };
            lessonsService.OnBreakingTime += (s, e) =>
            {
                Status.Instance.lessonstatu = lessonsService.CurrentState;
                ImportOnBreakingTime(lessonsService);
            };
            if (lessonsService.CurrentState == TimeState.OnClass)
                ImportOnClass(lessonsService);
            else
                ImportOnBreakingTime(lessonsService);
            UriNavigationService.HandlePluginsNavigation(
                "SFCaller/Run",
                args => 
                {
                    new SFCallerNotificationProviderNew().RandomCall(1);
                }
            );
            UriNavigationService.HandlePluginsNavigation(
                "SFCaller/Simple",
                args =>
                {
                    new SFCallerNotificationProviderNew().RandomCall(1);
                }
            );
            UriNavigationService.HandlePluginsNavigation(
                "SFCaller/Run/1",
                args =>
                {
                    new SFCallerNotificationProviderNew().RandomCall(1);
                }
            );
            UriNavigationService.HandlePluginsNavigation(
                "SFCaller/Run/2",
                args =>
                {
                    new SFCallerNotificationProviderNew().RandomCall(2);
                }
            );
            UriNavigationService.HandlePluginsNavigation(
                "SFCaller/Run/3",
                args =>
                {
                    new SFCallerNotificationProviderNew().RandomCall(3);
                }
            );
            UriNavigationService.HandlePluginsNavigation(
                "SFCaller/Run/4",
                args =>
                {
                    new SFCallerNotificationProviderNew().RandomCall(4);
                }
            );
            UriNavigationService.HandlePluginsNavigation(
                "SFCaller/Run/5",
                args =>
                {
                    new SFCallerNotificationProviderNew().RandomCall(5);
                }
            );
            UriNavigationService.HandlePluginsNavigation(
                "SFCaller/Advanced/GUI",
                args =>
                {
                    new FluentCallerGUI().ShowDialog();
                }
            );
        }
        public async Task StartAsync(CancellationToken cancellationToken)
        {
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
        }

    }
}
