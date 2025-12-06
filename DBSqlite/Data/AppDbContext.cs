using Microsoft.EntityFrameworkCore;
using SVU.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DBSqlite.Data
{
    public class AppDbContext : DbContext
    {
        // This DbSet represents your 'Courses' table in the database
        public DbSet<Course> Courses { get; set; }
        public DbSet<UserData> UserData { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // Specifies that EF Core should use the SQLite provider
            options.UseSqlite("Data Source=SvuCourses.db");
        }
        public UserData? GetExistingUserData()
        {
            return UserData.FirstOrDefault();
        }
    }
}
