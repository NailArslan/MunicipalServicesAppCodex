using System;
using System.Collections.Generic;
using MunicipalServicesApp.Models;

namespace MunicipalServicesApp.Data
{
    public static class IssueRepository
    {
        private static readonly List<Issue> _issues = new List<Issue>();
        private static readonly Random _rand = new Random();

        private static readonly string[] _statuses = new[]
        {
            "Seen",
            "Working on it",
            "Team Dispatched",
            "Resolved"
        };

        public static IReadOnlyList<Issue> All => _issues.AsReadOnly();

        public static Issue Add(string location, string category, string description, string attachmentPath)
        {
            var issue = new Issue
            {
                Id = $"ISS-{DateTime.Now:yyyyMMddHHmmssfff}",
                Location = location?.Trim(),
                Category = category?.Trim(),
                Description = description?.Trim(),
                AttachmentPath = attachmentPath,
                CreatedAt = DateTime.Now,
                Status = _statuses[_rand.Next(_statuses.Length)] // <-- Random status
            };
            _issues.Add(issue);
            return issue;
        }
    }
}
