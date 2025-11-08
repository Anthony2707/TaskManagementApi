using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

// Alias para evitar conflicto con System.Threading.Tasks.TaskStatus
using TaskStatusEntity = Domain.Entities.TaskStatus;
using TaskPriorityEntity = Domain.Entities.TaskPriority;

namespace Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Tablas principales
        public DbSet<User> Users { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<UserTask> UserTasks { get; set; }
        public DbSet<TaskStatusEntity> Statuses { get; set; }
        public DbSet<TaskPriorityEntity> Priorities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de tabla intermedia UserTask
            modelBuilder.Entity<UserTask>()
                .HasKey(ut => new { ut.UserId, ut.TaskId });

            modelBuilder.Entity<UserTask>()
                .HasOne(ut => ut.User)
                .WithMany(u => u.UserTasks)
                .HasForeignKey(ut => ut.UserId);

            modelBuilder.Entity<UserTask>()
                .HasOne(ut => ut.Task)
                .WithMany(t => t.UserTasks)
                .HasForeignKey(ut => ut.TaskId);

            // Configuración básica de User
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(u => u.Name).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
                entity.Property(u => u.Password).IsRequired();
                entity.Property(u => u.Role).IsRequired();
            });

            // Configuración básica de TaskItem
            modelBuilder.Entity<TaskItem>(entity =>
            {
                entity.Property(t => t.Title).IsRequired().HasMaxLength(150);
                entity.Property(t => t.DueDate).IsRequired();

                // Relación con Status y Priority
                entity.HasOne(t => t.Status)
                      .WithMany(s => s.Tasks)
                      .HasForeignKey(t => t.StatusId);

                entity.HasOne(t => t.Priority)
                      .WithMany(p => p.Tasks)
                      .HasForeignKey(t => t.PriorityId);
            });

            // 🔹 Seeding de datos iniciales
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Usuarios
            var users = new List<User>
            {
                new User { Id = 1, Name = "Admin User", Email = "admin@test.com", Password = "1234", Role = "Admin" },
                new User { Id = 2, Name = "Juan Pérez", Email = "juan@test.com", Password = "1234", Role = "User" },
                new User { Id = 3, Name = "María Gómez", Email = "maria@test.com", Password = "1234", Role = "User" }
            };

            // Status
            var statuses = new List<TaskStatusEntity>
            {
                new TaskStatusEntity { Id = 1, Name = "Pending" },
                new TaskStatusEntity { Id = 2, Name = "InProgress" },
                new TaskStatusEntity { Id = 3, Name = "Completed" }
            };

            // Priorities
            var priorities = new List<TaskPriorityEntity>
            {
                new TaskPriorityEntity { Id = 1, Name = "Low" },
                new TaskPriorityEntity { Id = 2, Name = "Medium" },
                new TaskPriorityEntity { Id = 3, Name = "High" }
            };

            // Tareas
            var tasks = new List<TaskItem>
            {
                new TaskItem { Id = 1, Title = "Tarea 1", Description = "Descripción tarea 1", StatusId = 1, PriorityId = 3, DueDate = DateTime.Now.AddDays(2) },
                new TaskItem { Id = 2, Title = "Tarea 2", Description = "Descripción tarea 2", StatusId = 2, PriorityId = 2, DueDate = DateTime.Now.AddDays(5) },
                new TaskItem { Id = 3, Title = "Tarea 3", Description = "Descripción tarea 3", StatusId = 3, PriorityId = 1, DueDate = DateTime.Now.AddDays(-1) }
            };

            // Relaciones UserTask
            var userTasks = new List<UserTask>
            {
                new UserTask { UserId = 1, TaskId = 1 },
                new UserTask { UserId = 2, TaskId = 2 },
                new UserTask { UserId = 3, TaskId = 3 }
            };

            modelBuilder.Entity<User>().HasData(users);
            modelBuilder.Entity<TaskStatusEntity>().HasData(statuses);
            modelBuilder.Entity<TaskPriorityEntity>().HasData(priorities);
            modelBuilder.Entity<TaskItem>().HasData(tasks);
            modelBuilder.Entity<UserTask>().HasData(userTasks);
        }
    }
}
