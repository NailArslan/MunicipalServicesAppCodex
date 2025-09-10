using System;
using System.Collections.Generic;
using System.Linq;
using MunicipalServicesApp.Models;

namespace MunicipalServicesApp.Data
{
    public static class FeedbackRepository
    {
        // per-issue message threads
        private static readonly Dictionary<string, List<Message>> _threads = new Dictionary<string, List<Message>>();

        public static IReadOnlyList<Message> GetThread(string issueId)
        {
            if (!_threads.ContainsKey(issueId)) _threads[issueId] = new List<Message>();
            return _threads[issueId].OrderBy(m => m.SentAt).ToList();
        }

        public static void AddMessage(string issueId, string sender, string text)
        {
            if (!_threads.ContainsKey(issueId)) _threads[issueId] = new List<Message>();
            _threads[issueId].Add(new Message
            {
                IssueId = issueId,
                Sender = sender,
                Text = text?.Trim(),
                SentAt = DateTime.Now
            });
        }
    }
}
