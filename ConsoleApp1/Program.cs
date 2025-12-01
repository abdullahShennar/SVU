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

class Program
{
    static async Task Main(string[] args)
    {
        Console.Write("Enter user Name: ");
        var userName = Console.ReadLine();
        Console.Write("Enter Password: ");
        var Password = Console.ReadLine();
        UserData userData = new()
        {

            UserName = userName??="",
            Password = Password??="",
        };
        var builder = new CoursesGetter(userData);
        var app = await builder.Build();
        if (app.Status == CoursesGetter.Statments.Success)
        {
            ConsolePrint(app.Courses);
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
        Console.ReadLine();
    }
}
