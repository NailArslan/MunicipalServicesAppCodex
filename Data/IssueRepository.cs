using System;
using System.Collections.Generic;
using MunicipalServicesApp.Models;

namespace MunicipalServicesApp.Data
{
    // In-memory storage for Part 1 (rubric: use a List to store issues)
    public static class IssueRepository
    {
        private static readonly List<Issue> _issues = new List<Issue>();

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
                CreatedAt = DateTime.Now
            };
            _issues.Add(issue);
            return issue;
        }
    }
}

