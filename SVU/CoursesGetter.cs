using HtmlAgilityPack;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http.Headers;
using SVU.Models;

namespace SVU
{
    public sealed class CoursesGetter
    {

        private HttpClient Client { get; set; } = new();
        public UserData UserData { get; set; } = new();
        public IEnumerable<Course>? Courses { get; set; }
        public Statments Status { get; private set; } = Statments.Success;

        public enum Statments
        {
            [Display(Name = "Courses Got Seccisfully")]
            Success,
            [Display(Name = "No Internet Connection")]
            NoInternetConnection,
            [Display(Name = "Log In Failed")]
            LogInFailed,
        }

        public CoursesGetter(string userName, string Password)
        {
            UserData.UserName = userName;
            UserData.Password = Password;
        }
        public CoursesGetter(UserData userData)
        {
            UserData.UserName = userData.UserName;
            UserData.Password = userData.Password;
            UserData.Otp = userData.Otp;
            UserData.LoginPage = userData.LoginPage;
            UserData.Program = userData.Program;
        }
        public async Task<CoursesGetter> Build()
        {
            await NewClient();
            if (Status == Statments.Success)
            {
                await GetAllCourses();
                await SighenProgram();
            }
            return this;
        }
        private async Task NewClient()
        {
            try
            {
                var handler = new HttpClientHandler
                {
                    CookieContainer = new CookieContainer(),
                    UseCookies = true,
                    AllowAutoRedirect = true
                };
                var client = new HttpClient(handler);
                client.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));

                // Login
                var loginData = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("user_name", UserData.UserName),
                    new KeyValuePair<string, string>("user_pass", UserData.Password),
                    new KeyValuePair<string, string>("user_otp", UserData.Otp),
                    new KeyValuePair<string, string>("from_page", UserData.LoginPage),
                });
                await client.PostAsync(Url.LoginUrl, loginData);
                Client = client;
            }
            catch (HttpRequestException ex)
            {
                Status = Statments.NoInternetConnection;
            }
        }
        private async Task<IEnumerable<IEnumerable<IEnumerable<string>>>?> GetProfile()
        {
            var response = await Client.GetAsync(Url.ProfileUrl);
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
                Status = Statments.LogInFailed;
                return null;
            }
        }
        private async Task GetAllCourses()
        {
            var profileTables = await GetProfile();
            if (profileTables == null) { return; }

            var allDegrees = profileTables
                .SelectMany(tableRows => ExtractDegreesFromTable(tableRows))
                .Select(degreeRow => new Course(degreeRow))
                .Where(d => d != null)!;

            Courses = allDegrees;
        }
        private async Task SighenProgram()
        {
            string? x = Courses?.FirstOrDefault(c => !string.IsNullOrEmpty(c.Program) && c.Program != "ENG")?.Program;
            if (x == null) { return; }
            UserData.Program = x;
        }
        private static IEnumerable<List<string>> ExtractDegreesFromTable(IEnumerable<IEnumerable<string>> tableRows)
        {

            // 1. Convert to List to enable indexed access in the Where clause.
            // 2. Select only the even-indexed rows (0, 2, 4, ...).
            return tableRows.ToList()
                .Where((row, index) => index % 2 == 0).Select(row =>
                {
                    var combined = new List<string>();

                    // Replicating the column selection logic from the original method 1
                    if (row.Count() > 2) combined.Add(row.ElementAt(3));
                    if (row.Count() > 3) combined.Add(row.ElementAt(4));
                    if (row.Count() > 6) combined.Add(row.ElementAt(6));
                    if (row.Count() > 12) combined.Add(row.ElementAt(12));
                    if (row.Count() > 13) combined.Add(row.ElementAt(13));

                    return combined;
                });
        }

    }
}
