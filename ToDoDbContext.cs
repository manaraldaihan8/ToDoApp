using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ToDoApp
{
    internal class ToDoDbContext : DbContext
    {
        private static ToDoDbContext _instance;
        public static ToDoDbContext Instance => _instance;
        public static void Initialize()
        {
            if (_instance == null)
                _instance = new ToDoDbContext();

            _instance.Database.EnsureCreated();
        }

        public DbSet<TaskItem> Tasks { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost;Database=ToDoList;Trusted_Connection=True;TrustServerCertificate=True;"
                );
        }

        public List<TaskItem> GetAllTasks() => Tasks.ToList();
        public void AddTask(string title, string description)
        {
            var task = new TaskItem { Title = title, Description = description };
            Tasks.Add(task);
            SaveChanges();
        }

        public void DeleteTask(int id)
        {
            var task = Tasks.Find(id);
            if (task != null)
            {
                Tasks.Remove(task);
                SaveChanges();
            }
        }

        public void MarkDone(int id)
        {
            var task = Tasks.Find(id);
            if (task != null)
            {
                task.IsDone = true;
                SaveChanges();
            }
        }
    }
}
