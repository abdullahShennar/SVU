using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using HtmlAgilityPack;
using System.Collections.Generic;
using SVU.Models;
using SVU;
using SVU.Services;
using DBSqlite.Data;
using DBSqlite;

class Program
{
    static async Task Main(string[] args)
    {
        var builder = new SVUAppWithSqlite();
        var app = await builder.Build();
        if (app.Status == Statments.NoData)
        {
            // --- Logic for NEW User Data ---
            Console.Write("Enter user Name: ");
            var userName = Console.ReadLine();
            Console.Write("Enter Password: ");
            var password = Console.ReadLine();

            // Create UserData object
            UserData a = new()
            {
                UserName = userName ??= "",
                Password = password ??= ""
            };
            await app.UpdateData(a);

        }

        if (app.Status == Statments.Success)
        {
            ConsolePrint(app.GetCourses());
        }
        else
        {
            Console.WriteLine(app.Status.GetDetails());
        }
        
    }

    static void ConsolePrint(IEnumerable<Course>? db)
    {
        if (db == null) return;
        foreach (var a in db)
        {
            Console.WriteLine($"{a.Name},{a.Code},{a.Season},{a.HWDegree},{a.EXDegree},{a.FinalDegree},{a.ClassNumber}");
        }
        Console.WriteLine("\nPress Enter to exit...");
        Console.ReadLine();
    }
}
