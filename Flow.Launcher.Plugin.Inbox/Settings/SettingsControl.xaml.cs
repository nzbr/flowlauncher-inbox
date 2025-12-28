using System.Windows.Controls;

namespace Flow.Launcher.Plugin.Inbox
{
    public partial class SettingsControl : UserControl
    {
        private readonly Settings _settings;

        public SettingsControl(Settings settings)
        {
            InitializeComponent();
            _settings = settings;
            DataContext = settings;
            PasswordBox.Password = settings.SmtpPassword;
        }

        private void PasswordBox_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
        {
            _settings.SmtpPassword = PasswordBox.Password;
        }
    }
}
