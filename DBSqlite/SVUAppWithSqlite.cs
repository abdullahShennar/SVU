using DBSqlite.Data;
using SVU;
using SVU.Models;
using SVU.Services;
using System;
using System.Collections.Generic;
using System.Text;
using static SVU.CoursesGetter;

namespace DBSqlite
{
    public sealed class SVUAppWithSqlite
    {
        private readonly AppDbContext _context;
        public Statments Status { get; private set; } = Statments.Success;
        public SVUAppWithSqlite()
        {
            _context = new AppDbContext();
            EnsureDatabaseInitialized();
        }

        public async Task<SVUAppWithSqlite> Build()
        {
            var e = GetExistingUserData();
            if (e == null)
            {
                Status = Statments.NoData;
                return this;
            }

            var builder = new CoursesGetter(e);
            var app = await builder.Build();

            Status = app.Status; // Update status before saving

            if (app.Status == Statments.Success)
            {
                // *** Consolidated save logic for both existing data refresh ***
                SaveData(app.UserData, app.Courses);
            }

            return this;
        }

        public async Task UpdateData(UserData userData)
        {
            var builder = new CoursesGetter(userData);
            var app = await builder.Build();

            Status = app.Status; // Update status before saving

            if (app.Status == Statments.Success)
            {
                // *** Consolidated save logic for new user data ***
                SaveData(app.UserData, app.Courses);
            }
        }


        /// <summary>
        /// Atomically clears and replaces UserData and all Course records.
        /// This method is crucial for ensuring only one UserData entry exists.
        /// </summary>
        public void SaveData(UserData userData, IEnumerable<Course> newCourses)
        {
            // 1. Clear existing UserData and add the new/updated one.
            _context.UserData.RemoveRange(_context.UserData);
            _context.UserData.Add(userData);

            // 2. Clear existing Courses
            _context.Courses.RemoveRange(_context.Courses);

            // 3. Add the new courses
            _context.Courses.AddRange(newCourses);

            // 4. Commit all changes atomically
            _context.SaveChanges();
        }


        /// <summary>
        /// Deletes the underlying SQLite database file completely.
        /// Use with caution!
        /// </summary>
        public bool DropDatabase()
        {
            // EnsureDeleted() attempts to delete the database file associated with the context.
            // It returns true if the database was deleted, and false if it did not exist.
            return _context.Database.EnsureDeleted();
        }

        /// <summary>
        /// Ensures the SQLite database file and schema are created.
        /// </summary>
        public void EnsureDatabaseInitialized()
        {
            _context.Database.EnsureCreated();
        }

        /// <summary>
        /// Retrieves the first saved UserData entry, if one exists.
        /// </summary>
        /// <returns>The stored UserData object or null.</returns>
        public UserData? GetExistingUserData()
        {
            return _context.UserData.FirstOrDefault();
        }

        /// <summary>
        /// Retrieves all courses currently stored in the local database.
        /// </summary>
        public List<Course> GetCourses()
        {
            return _context.Courses.ToList();
        }

        
    }
}
