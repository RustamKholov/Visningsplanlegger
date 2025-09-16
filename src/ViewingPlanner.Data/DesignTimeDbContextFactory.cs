using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using ViewingPlanner.Data;

namespace ViewingPlanner.Data;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ViewingPlannerDbContext>
{
    public ViewingPlannerDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ViewingPlannerDbContext>();
        optionsBuilder.UseSqlite("Data Source=viewingplanner.db");

        return new ViewingPlannerDbContext(optionsBuilder.Options);
    }
}
