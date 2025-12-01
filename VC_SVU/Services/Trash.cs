using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Text;
using SVU.Models;

namespace SVU.Services
{
    internal class Trash
    {
        static async Task Show(HttpClient client, Func<HttpClient, Task<IEnumerable<IEnumerable<IEnumerable<string>>>?>> func)
        {
            var data = await func(client);
            if (data == null) return;
            foreach (var t in data)
            {
                Console.WriteLine("################");
                foreach (var r in t)
                {
                    Console.WriteLine("----------------");
                    foreach (var s in r)
                        Console.WriteLine(s);
                }
            }
        }
        static async Task Show(HttpClient client, Func<HttpClient, Task<IEnumerable<IEnumerable<string>>?>> func)
        {
            var data = await func(client);
            if (data == null) return;
            foreach (var r in data)
            {
                Console.WriteLine("----------------");
                foreach (var s in r)
                    Console.WriteLine(s);
            }
        }
        static async Task Show(HttpClient client, Func<HttpClient, Task<IEnumerable<string>?>> func)
        {
            var data = await func(client);
            if (data == null) return;
            foreach (var s in data) Console.WriteLine(s);
        }
        static async Task Show(HttpClient client, Func<HttpClient, Task<string?>> func)
        {
            var data = await func(client);
            if (data == null) return;
            Console.WriteLine(data);
        }

        static async Task<IEnumerable<IEnumerable<IEnumerable<string>>>?> GetProfile(HttpClient client)
        {
            var response = await client.GetAsync(Url.ProfileUrl);
            string pageHtml = await response.Content.ReadAsStringAsync();

            var doc = new HtmlDocument();
            doc.LoadHtml(pageHtml);

            // Select the "Studies Details" table by its style
            var tables = doc.DocumentNode.SelectNodes(
                "//table[@width='100%' and @border='1' and contains(@style,'border:1px solid #D5D5D5')]"
            );

            if (tables != null)
            {

                return tables.Select(tables => tables.SelectNodes(".//tr[position()>2]").Select(r => r.SelectNodes(".//td").Select(c => c.InnerText.Trim())));
            }
            else
            {
                Console.WriteLine("Studies Details table not found!");
                return null;
            }
        }
        static async Task<IEnumerable<IEnumerable<string>>?> GetLastTableProfile(HttpClient client)
        {
            var response = await client.GetAsync(Url.ProfileUrl);
            string pageHtml = await response.Content.ReadAsStringAsync();

            var doc = new HtmlDocument();
            doc.LoadHtml(pageHtml);

            // Select the "Studies Details" table by its style
            var table = doc.DocumentNode.SelectSingleNode(
                "//table[@width='100%' and @border='1' and contains(@style,'border:1px solid #D5D5D5')]"
            );

            if (table != null)
            {

                return table.SelectNodes(".//tr[position()>2]").Select(r => r.SelectNodes(".//td").Select(c => c.InnerText.Trim()));
            }
            else
            {
                Console.WriteLine("Studies Details table not found!");
                return null;
            }
        }
        static async Task<IEnumerable<IEnumerable<string>?>?> GetDegrees(HttpClient client)
        {
            // 1. Fetch data for the last table only
            var profile = await GetLastTableProfile(client);
            if (profile == null) return null;

            // 2. Use the new reusable method to process the rows
            return ExtractDegreesFromTable(profile);
        }
        static async Task<IEnumerable<IEnumerable<IEnumerable<string>>>?> GetAllDegrees(HttpClient client)
        {
            // 1. Fetch data for all tables
            var profileTables = await GetProfile(client);
            if (profileTables == null) return null;

            // 2. Iterate through each table and use the new reusable method to process it
            var allDegrees = profileTables
                .Select(tableRows => ExtractDegreesFromTable(tableRows))
                .ToList();

            return allDegrees;
        }
        static IEnumerable<IEnumerable<string>?>? ExtractDegreesFromTable(IEnumerable<IEnumerable<string>>? tableRows)
        {
            if (tableRows == null) return null;
            // 1. Materialize the rows into an array of string arrays for efficient, indexed access.
            var rows = tableRows
                .Select(r => r.ToArray())
                .ToArray();

            // 2. Optimized LINQ projection: Iterate over the rows, selecting the starting (odd) row of each pair.
            var result = rows
                .Where((row, index) => index % 2 == 0) // Only process the first row of each pair
                .Select((oddRow, index) =>
                {
                    // Calculate the index of the corresponding even row
                    int evenIndex = (index * 2) + 1;

                    // Safety check: ensure the corresponding even row exists
                    if (evenIndex >= rows.Length)
                    {
                        return null;
                    }
                    var evenRow = rows[evenIndex];

                    // Direct array access is highly performant
                    var combined = new List<string>();

                    // Extract the 4 required fields with bounds checking
                    if (evenRow.Length > 3) combined.Add(evenRow[3]);     // 4th element from evenRow
                    if (oddRow.Length > 6) combined.Add(oddRow[6]);       // 7th element from oddRow
                    if (oddRow.Length > 12) combined.Add(oddRow[12]);     // 13th element from oddRow
                    if (oddRow.Length > 13) combined.Add(oddRow[13]);     // 14th element from oddRow

                    return (IEnumerable<string>)combined;
                })
                .Where(r => r != null)!;

            return result;
        }
        static IEnumerable<string>? ExtractClassesFromTable(IEnumerable<IEnumerable<string>>? tableRows)
        {
            if (tableRows == null) return null;

            // The index for the Class/Subject information in your original code (the 3rd column)
            const int CLASS_INFO_COLUMN_INDEX = 2;

            // 1. Optimized LINQ projection: Iterate over every row
            var result = tableRows
                // Select the third element (index 2) from each row
                .Select(row =>
                {
                    // Materialize the inner IEnumerable to an array for safe indexing
                    var columns = row.ToArray();

                    // Safety check: ensure the row has at least 3 columns
                    if (columns.Length > CLASS_INFO_COLUMN_INDEX)
                    {
                        // Return the trimmed string content of the specified column
                        return columns[CLASS_INFO_COLUMN_INDEX].Trim();
                    }
                    // Return null if the row is too short
                    return null;
                })
                // Filter out any null results (rows that were too short)
                .Where(s => s != null)
                // Cast the non-nullable results back to IEnumerable<string>
                .Select(s => s!)
                .ToList(); // Materialize to List<string> for efficiency

            return result;
        }
        static string? ExtractProgramFromTable(IEnumerable<IEnumerable<string>>? tableRows)
        {
            if (tableRows == null) return null;

            var program = tableRows.FirstOrDefault()?.Skip(4).FirstOrDefault()?.Split("_").FirstOrDefault();

            return program;
        }
        static string? ExtractSeasonFromTable(IEnumerable<IEnumerable<string>>? tableRows)
        {
            if (tableRows == null) return null;

            var program = tableRows.FirstOrDefault()?.Skip(4).FirstOrDefault()?.Split("_").LastOrDefault();

            return program;
        }
        static async Task<string?> GetSeason(HttpClient client)
        {
            var profile = await GetLastTableProfile(client);
            if (profile == null) return null;

            var season = profile.FirstOrDefault()?.Skip(4).FirstOrDefault()?.Split("_").LastOrDefault();

            return season;
        }
        static async Task<string?> GetProgram(HttpClient client)
        {
            var profile = await GetLastTableProfile(client);
            if (profile == null) return null;

            var program = profile.FirstOrDefault()?.Skip(4).FirstOrDefault()?.Split("_").FirstOrDefault();

            return program;
        }
        static async Task<IEnumerable<string>?> GetClasses(HttpClient client)
        {
            var response = await client.GetAsync(Url.ClassesUrl);
            string pageHtml = await response.Content.ReadAsStringAsync();

            var doc = new HtmlDocument();
            doc.LoadHtml(pageHtml);

            var table = doc.DocumentNode.SelectSingleNode(
                "//table[@border='1' and @cellspacing='0' and @cellpadding='0' and @width='100%']");

            string? season = await GetSeason(client);
            if (table != null && season != null)
            {

                return table.SelectNodes(".//tr[position()>1]").Select(r => r.SelectNodes(".//td")[2].InnerText.Trim()).Where(s => s.Contains(season));
            }
            else
            {
                Console.WriteLine("Classes table not found!");
                return null;
            }
        }
        static async Task<IEnumerable<string>?> GetCourses(HttpClient client)
        {
            var profile = await GetLastTableProfile(client);
            if (profile == null) return null;

            var list = profile.Select(r => r.ToList()).ToList(); // materialize for indexing
            var result = new List<string>();

            for (int i = 0; i + 1 < list.Count; i += 2)
            {
                var oddRow = list[i];      // first of the pair
                var evenRow = list[i + 1]; // second of the pair

                // Direct indexing instead of Skip/Take
                var combined = new List<string>();

                if (evenRow.Count > 3) result.Add(evenRow[3]);   // 4th element

            }

            return result;
        }
    }
}
