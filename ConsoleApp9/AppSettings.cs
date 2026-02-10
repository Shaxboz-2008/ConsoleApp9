using System;

namespace ConsoleApp9
{
    public class AppSettings
    {
        private string _theme;
        private int _fontSize;
        private bool _notifications;

        public string Theme
        {
            get { return _theme; }
            set
            {
                if (value == "Light" || value == "Dark" || value == "System")
                    _theme = value;
                else
                    _theme = "System";
            }
        }

        public int FontSize
        {
            get { return _fontSize; }
            set
            {
                if (value >= 8 && value <= 72)
                    _fontSize = value;
                else
                    _fontSize = 12;
            }
        }

        public bool IsNotificationsEnabled
        {
            get { return _notifications; }
            set { _notifications = value; }
        }

        public AppSettings()
        {
            ResetToDefault();
        }

        public AppSettings(string theme, int size, bool notif)
        {
            Theme = theme;
            FontSize = size;
            IsNotificationsEnabled = notif;
        }

        public void ResetToDefault()
        {
            Theme = "System";
            FontSize = 12;
            IsNotificationsEnabled = true;
        }
    }

}
