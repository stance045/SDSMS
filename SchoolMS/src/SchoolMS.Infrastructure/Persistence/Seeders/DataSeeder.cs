using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SchoolMS.Domain.Entities.Auth;

namespace SchoolMS.Infrastructure.Persistence.Seeders;

public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<SchoolMSDbContext>();
        await db.Database.MigrateAsync();
        await SeedPermissionsAsync(db);
        await SeedRolesAsync(db);
        await SeedAdminUserAsync(db);
    }

    private static async Task SeedPermissionsAsync(SchoolMSDbContext db)
    {
        if (await db.Permissions.AnyAsync()) return;

        var modules = new[] { "Students", "Teachers", "Attendance", "Fees", "Exams", "Reports", "Users", "Roles", "AcademicYears", "Classes", "Sections", "Subjects" };
        var actions = new[] { "View", "Create", "Edit", "Delete" };

        var permissions = modules.SelectMany(m => actions.Select(a => new Permission { Name = $"{m}.{a}", Module = m })).ToList();
        permissions.Add(new Permission { Name = "Dashboard.View", Module = "Dashboard" });

        db.Permissions.AddRange(permissions);
        await db.SaveChangesAsync();
    }

    private static async Task SeedRolesAsync(SchoolMSDbContext db)
    {
        if (await db.Roles.AnyAsync()) return;

        var allPermissions = await db.Permissions.ToListAsync();

        var adminRole = new Role { Name = "Admin", Description = "Full system access" };
        var teacherRole = new Role { Name = "Teacher", Description = "Teacher access" };
        var studentRole = new Role { Name = "Student", Description = "Student access" };

        db.Roles.AddRange(adminRole, teacherRole, studentRole);
        await db.SaveChangesAsync();

        // Admin gets all permissions
        foreach (var p in allPermissions)
            db.RolePermissions.Add(new RolePermission { RoleId = adminRole.Id, PermissionId = p.Id });

        // Teacher gets view permissions + attendance mark
        var teacherPerms = allPermissions.Where(p => p.Name.Contains(".View") || p.Name == "Attendance.Create" || p.Name == "Attendance.Edit");
        foreach (var p in teacherPerms)
            db.RolePermissions.Add(new RolePermission { RoleId = teacherRole.Id, PermissionId = p.Id });

        // Student gets only view
        var studentPerms = allPermissions.Where(p => p.Name == "Dashboard.View" || p.Name == "Students.View" || p.Name == "Exams.View");
        foreach (var p in studentPerms)
            db.RolePermissions.Add(new RolePermission { RoleId = studentRole.Id, PermissionId = p.Id });

        await db.SaveChangesAsync();
    }

    private static async Task SeedAdminUserAsync(SchoolMSDbContext db)
    {
        if (await db.Users.IgnoreQueryFilters().AnyAsync()) return;

        var adminRole = await db.Roles.FirstAsync(r => r.Name == "Admin");
        var admin = new User
        {
            FirstName = "System",
            LastName = "Administrator",
            Email = "admin@schoolms.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            IsActive = true
        };
        db.Users.Add(admin);
        await db.SaveChangesAsync();

        db.UserRoles.Add(new UserRole { UserId = admin.Id, RoleId = adminRole.Id });
        await db.SaveChangesAsync();
    }
}
