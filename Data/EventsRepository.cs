using MunicipalServicesApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace MunicipalServicesApp.Data
{
    public static class EventsRepository
    {
        private static readonly string _dataFile =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "events.json");
        private static readonly string _historyFile =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "searchHistory.json");

        private static List<EventItem> _events = new List<EventItem>();
        private static readonly Dictionary<string, int> _searchHistory = new Dictionary<string, int>();

        // static ctor: load everything once
        static EventsRepository()
        {
            LoadEvents();
            LoadHistory();
        }

        // ---------- Event data ----------
        public static void LoadEvents()
        {
            try
            {
                if (File.Exists(_dataFile))
                {
                    string json = File.ReadAllText(_dataFile);
                    _events = JsonSerializer.Deserialize<List<EventItem>>(json) ?? new List<EventItem>();
                }
                else
                {
                    _events = new List<EventItem>();
                }
            }
            catch
            {
                _events = new List<EventItem>();
            }
        }

        public static IEnumerable<EventItem> GetAllEvents() => _events;

        // ---------- Search helpers ----------
        private static bool ContainsIgnoreCase(string haystack, string needle)
        {
            if (string.IsNullOrEmpty(needle)) return true;
            if (string.IsNullOrEmpty(haystack)) return false;
            return haystack.IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool EqualsIgnoreCase(string a, string b)
        {
            if (string.IsNullOrEmpty(b)) return true;
            return string.Equals(a ?? "", b, StringComparison.OrdinalIgnoreCase);
        }

        // ---------- Searching ----------
        public static IEnumerable<EventItem> SearchEvents(
            string query,
            string categoryFilter,
            string dateFilter = null,
            string priorityFilter = null)
        {
            query = (query ?? "").Trim();

            return _events.Where(ev =>
                (string.IsNullOrWhiteSpace(query) ||
                 ContainsIgnoreCase(ev.Title, query) ||
                 ContainsIgnoreCase(ev.Description, query)) &&
                (string.IsNullOrEmpty(categoryFilter) || EqualsIgnoreCase(ev.Category, categoryFilter)) &&
                (string.IsNullOrEmpty(dateFilter) || ev.Date.ToString("yyyy-MM-dd") == dateFilter) &&
                (string.IsNullOrEmpty(priorityFilter) || EqualsIgnoreCase(ev.Priority, priorityFilter))
            );
        }

        public static IEnumerable<string> GetCategories() =>
            _events.Select(ev => ev.Category)
                   .Where(s => !string.IsNullOrEmpty(s))
                   .Distinct(StringComparer.OrdinalIgnoreCase)
                   .OrderBy(s => s);

        public static IEnumerable<string> GetPriorities() =>
            _events.Select(ev => ev.Priority)
                   .Where(s => !string.IsNullOrEmpty(s))
                   .Distinct(StringComparer.OrdinalIgnoreCase)
                   .OrderBy(s => s);

        public static IEnumerable<string> GetDates() =>
            _events.Select(ev => ev.Date.ToString("yyyy-MM-dd"))
                   .Distinct()
                   .OrderBy(s => s);

        // ---------- Search history ----------
        public static void RecordSearch(string query, string categoryFilter)
        {
            var key = !string.IsNullOrWhiteSpace(categoryFilter)
                ? categoryFilter.Trim().ToLower()
                : (query ?? string.Empty).Trim().ToLower();

            if (string.IsNullOrWhiteSpace(key)) return;

            if (_searchHistory.ContainsKey(key))
                _searchHistory[key]++;
            else
                _searchHistory[key] = 1;

            SaveHistory(); // ✅ persist immediately
        }

        public static List<EventItem> GetRecommendations()
        {
            if (_searchHistory.Count == 0)
            {
                // fallback: soonest 3 events
                return _events
                    .OrderBy(e => Math.Abs((e.Date - DateTime.Today).TotalDays))
                    .Take(3)
                    .ToList();
            }

            var topTerms = _searchHistory
                .OrderByDescending(kvp => kvp.Value)
                .Take(3)
                .Select(kvp => kvp.Key)
                .ToList();

            var recs = new List<EventItem>();

            foreach (var term in topTerms)
            {
                var match = _events
                    .Where(ev =>
                        (!string.IsNullOrEmpty(ev.Category) && ev.Category.ToLower() == term) ||
                        (!string.IsNullOrEmpty(ev.Title) && ev.Title.ToLower().Contains(term)) ||
                        (!string.IsNullOrEmpty(ev.Description) && ev.Description.ToLower().Contains(term)))
                    .OrderBy(ev => ev.Date)
                    .FirstOrDefault();

                if (match != null && !recs.Any(r => r.Title == match.Title && r.Date == match.Date))
                    recs.Add(match);
            }

            if (recs.Count < 3)
            {
                var topUp = _events
                    .Where(e => !recs.Any(r => r.Title == e.Title && r.Date == e.Date))
                    .OrderBy(e => Math.Abs((e.Date - DateTime.Today).TotalDays))
                    .Take(3 - recs.Count);
                recs.AddRange(topUp);
            }

            return recs;
        }

        private static void LoadHistory()
        {
            try
            {
                if (File.Exists(_historyFile))
                {
                    var json = File.ReadAllText(_historyFile);
                    var dict = JsonSerializer.Deserialize<Dictionary<string, int>>(json);
                    if (dict != null)
                    {
                        foreach (var kv in dict)
                            _searchHistory[kv.Key] = kv.Value;
                    }
                }
            }
            catch { }
        }

        private static void SaveHistory()
        {
            try
            {
                var dir = Path.GetDirectoryName(_historyFile);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

                var json = JsonSerializer.Serialize(
                    _searchHistory,
                    new JsonSerializerOptions { WriteIndented = true });

                File.WriteAllText(_historyFile, json);
            }
            catch { }
        }
    }
}
