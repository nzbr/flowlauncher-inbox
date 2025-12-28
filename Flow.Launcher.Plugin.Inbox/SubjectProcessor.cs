using System.Linq;

namespace Flow.Launcher.Plugin.Inbox
{
    public static class SubjectProcessor
    {
        private const string prefix = "[FlowLauncher Inbox] ";
        private const int maxLength = 100;

        public static string Process(string subject)
        {
            subject = prefix + subject;
            if (subject.Length > maxLength)
            {
                subject = subject.Substring(0, maxLength);
                var subjectParts = subject.Split(' ');
                subject = string.Join(" ", subjectParts.Take(subjectParts.Length - 1));
                subject += "…";
            }
            return subject;
        }
    }
}
