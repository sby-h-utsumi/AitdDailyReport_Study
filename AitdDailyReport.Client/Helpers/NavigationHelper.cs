using Microsoft.AspNetCore.Components;

namespace AitdDailyReport.Client.Helpers
{
    public static class NavigationHelper
    {
        public static void GoToInput(NavigationManager nav) => nav.NavigateTo("/dailyreportinput");
        public static void GoToList(NavigationManager nav) => nav.NavigateTo("/dailyreports");
        public static void GoToRequests(NavigationManager nav) => nav.NavigateTo("/requests");
    }
}
