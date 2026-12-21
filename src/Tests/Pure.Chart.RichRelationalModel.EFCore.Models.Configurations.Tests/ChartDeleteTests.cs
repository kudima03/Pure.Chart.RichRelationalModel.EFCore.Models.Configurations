using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Guid = Pure.Primitives.Guid.Guid;
using String = Pure.Primitives.String.String;

namespace Pure.Chart.RichRelationalModel.EFCore.Models.Configurations.Tests;

public sealed record ChartDeleteTests : IDisposable
{
    private readonly SqliteConnection _connection;

    private readonly ChartTypeEFCoreModel _usedType;

    private readonly ChartTypeEFCoreModel _unusedType;

    private readonly AxisEFCoreModel _xAxis;

    private readonly AxisEFCoreModel _yAxis;

    private readonly AxisEFCoreModel _unusedAxis;

    private readonly ChartEFCoreModel _chart;

    public ChartDeleteTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
        _usedType = new ChartTypeEFCoreModel(new Guid(), new String("line"));
        _unusedType = new ChartTypeEFCoreModel(new Guid(), new String("bar"));
        _xAxis = new AxisEFCoreModel(new Guid(), new String("Month"));
        _yAxis = new AxisEFCoreModel(new Guid(), new String("Sales"));
        _unusedAxis = new AxisEFCoreModel(new Guid(), new String("Unused"));
        _chart = new ChartEFCoreModel(
            new Guid(),
            new String("Revenue"),
            new String("Monthly revenue"),
            _usedType.Id,
            _xAxis.Id,
            _yAxis.Id
        );
        using ChartDbContext context = new ChartDbContext(_connection);
        _ = context.Database.EnsureCreated();
        context.AddRange(_usedType, _unusedType, _xAxis, _yAxis, _unusedAxis, _chart);
        _ = context.Add(
            new ChartSeriesEFCoreModel(
                new Guid(),
                _chart.Id,
                new String("2026"),
                new String("month"),
                new String("sales"),
                new String("solid"),
                new String("#1F77B4")
            )
        );
        _ = context.SaveChanges();
    }

    [Fact]
    public void UsedChartTypeCannotBeDeleted()
    {
        using ChartDbContext context = new ChartDbContext(_connection);
        _ = context.Remove(_usedType);
        _ = Assert.Throws<DbUpdateException>(() => context.SaveChanges());
        Assert.Equal((2, 3, 1, 1), Counts());
    }

    [Fact]
    public void UsedChartTypeCannotBeDeletedWhileItsChartsAreTracked()
    {
        using ChartDbContext context = new ChartDbContext(_connection);
        _ = context.Set<ChartEFCoreModel>().ToList();
        _ = context.Remove(_usedType);
        _ = Assert.Throws<DbUpdateException>(() => context.SaveChanges());
        Assert.Equal((2, 3, 1, 1), Counts());
    }

    [Fact]
    public void UnusedChartTypeCanBeDeleted()
    {
        using ChartDbContext context = new ChartDbContext(_connection);
        _ = context.Remove(_unusedType);
        _ = context.SaveChanges();
        Assert.Equal((1, 3, 1, 1), Counts());
    }

    [Fact]
    public void UsedXAxisCannotBeDeleted()
    {
        using ChartDbContext context = new ChartDbContext(_connection);
        _ = context.Remove(_xAxis);
        _ = Assert.Throws<DbUpdateException>(() => context.SaveChanges());
        Assert.Equal((2, 3, 1, 1), Counts());
    }

    [Fact]
    public void UsedYAxisCannotBeDeleted()
    {
        using ChartDbContext context = new ChartDbContext(_connection);
        _ = context.Remove(_yAxis);
        _ = Assert.Throws<DbUpdateException>(() => context.SaveChanges());
        Assert.Equal((2, 3, 1, 1), Counts());
    }

    [Fact]
    public void UnusedAxisCanBeDeleted()
    {
        using ChartDbContext context = new ChartDbContext(_connection);
        _ = context.Remove(_unusedAxis);
        _ = context.SaveChanges();
        Assert.Equal((2, 2, 1, 1), Counts());
    }

    [Fact]
    public void ChartDeleteCascadesToSeriesAndKeepsTypeAndAxes()
    {
        using ChartDbContext context = new ChartDbContext(_connection);
        _ = context.Remove(_chart);
        _ = context.SaveChanges();
        Assert.Equal((2, 3, 0, 0), Counts());
    }

    public void Dispose()
    {
        _connection.Dispose();
    }

    private (int Types, int Axes, int Charts, int Series) Counts()
    {
        using ChartDbContext context = new ChartDbContext(_connection);
        return (
            context.Set<ChartTypeEFCoreModel>().Count(),
            context.Set<AxisEFCoreModel>().Count(),
            context.Set<ChartEFCoreModel>().Count(),
            context.Set<ChartSeriesEFCoreModel>().Count()
        );
    }

    private sealed class ChartDbContext(SqliteConnection connection) : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            _ = optionsBuilder.UseSqlite(connection);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            _ = modelBuilder.ApplyConfiguration(new ChartTypeConfiguration());
            _ = modelBuilder.ApplyConfiguration(new AxisConfiguration());
            _ = modelBuilder.ApplyConfiguration(new ChartSeriesConfiguration());
            _ = modelBuilder.ApplyConfiguration(new ChartConfiguration());
        }
    }
}
