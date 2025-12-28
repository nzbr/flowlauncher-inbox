using Flow.Launcher.Plugin;

namespace Flow.Launcher.Plugin.Inbox
{
    public class Settings : BaseModel
    {
        private string _smtpHost;
        private int _smtpPort;
        private string _smtpUsername;
        private string _smtpPassword;
        private bool _enableSsl;
        private string _fromEmail;
        private string _toEmail;

        public string SmtpHost
        {
            get => _smtpHost;
            set
            {
                if (_smtpHost != value)
                {
                    _smtpHost = value;
                    OnPropertyChanged();
                }
            }
        }

        public int SmtpPort
        {
            get => _smtpPort;
            set
            {
                if (_smtpPort != value)
                {
                    _smtpPort = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SmtpUsername
        {
            get => _smtpUsername;
            set
            {
                if (_smtpUsername != value)
                {
                    _smtpUsername = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SmtpPassword
        {
            get => _smtpPassword;
            set
            {
                if (_smtpPassword != value)
                {
                    _smtpPassword = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool EnableSsl
        {
            get => _enableSsl;
            set
            {
                if (_enableSsl != value)
                {
                    _enableSsl = value;
                    OnPropertyChanged();
                }
            }
        }

        public string FromEmail
        {
            get => _fromEmail;
            set
            {
                if (_fromEmail != value)
                {
                    _fromEmail = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ToEmail
        {
            get => _toEmail;
            set
            {
                if (_toEmail != value)
                {
                    _toEmail = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}
