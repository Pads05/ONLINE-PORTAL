using System;
using System.Windows.Forms;

namespace ONLINE_SYSTEM
{
    public static class SessionManager
    {
        private static Timer inactivityTimer;
        private static DateTime lastActivity;
        private static int timeoutMinutes = 60; // <-- Change this to adjust timeout duration

        public static event Action OnSessionTimeout;

        public static void StartTracking()
        {
            lastActivity = DateTime.Now;

            inactivityTimer = new Timer();
            inactivityTimer.Interval = 1000; // check every second
            inactivityTimer.Tick += InactivityTimer_Tick;
            inactivityTimer.Start();
        }

        private static void InactivityTimer_Tick(object sender, EventArgs e)
        {
            if ((DateTime.Now - lastActivity).TotalMinutes >= timeoutMinutes)
            {
                inactivityTimer.Stop();
                OnSessionTimeout?.Invoke();
            }
        }

        public static void RefreshActivity()
        {
            lastActivity = DateTime.Now;
        }

        public static void StopTracking()
        {
            inactivityTimer?.Stop();
        }
    }
}
