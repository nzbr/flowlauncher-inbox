using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Controls;
using Flow.Launcher.Plugin;

namespace Flow.Launcher.Plugin.Inbox
{
    public class Inbox : IPlugin, ISettingProvider, IContextMenu
    {
        private PluginInitContext _context;
        private Settings _settings;
        private EmailService _emailService;

        public void Init(PluginInitContext context)
        {
            _context = context;
            _settings = context.API.LoadSettingJsonStorage<Settings>();
            _emailService = new EmailService(_settings);
        }

        public List<Result> Query(Query query)
        {
            if (string.IsNullOrEmpty(query.Search))
            {
                return new List<Result>();
            }

            return new List<Result>
            {
                new Result
                {
                    Title = "Send to Inbox",
                    SubTitle = $"Send '{query.Search}' to {_settings.ToEmail}",
                    IcoPath = "icon.png",
                    Action = (context) =>
                    {
                        Task.Run(async () =>
                        {
                            try
                            {
                                await _emailService.SendEmailAsync(query.Search);
                                _context.API.ShowMsg("Success", "Email sent to inbox.");
                            }
                            catch (Exception ex)
                            {
                                _context.API.ShowMsg("Error", $"Failed to send email: {ex.Message}");
                            }
                        });
                        return true;
                    },
                    ContextData = query.Search
                }
            };
        }

        public List<Result> LoadContextMenus(Result selectedResult)
        {
            var content = selectedResult.ContextData as string;
            if (string.IsNullOrEmpty(content)) return new List<Result>();

            return new List<Result>
            {
                new Result
                {
                   Title = "Open in default mail client",
                   Action = (context) =>
                   {
                       var subject = SubjectProcessor.Process(content);
                       var url = $"mailto:{_settings.ToEmail}?subject={Uri.EscapeDataString(subject)}&body={Uri.EscapeDataString(content)}";
                       var psi = new ProcessStartInfo
                       {
                           FileName = url,
                           UseShellExecute = true
                       };
                       Process.Start(psi);
                       return true;
                   },
                   IcoPath = "icon.png"
                }
            };
        }

        public Control CreateSettingPanel()
        {
            return new SettingsControl(_settings);
        }
    }
}
