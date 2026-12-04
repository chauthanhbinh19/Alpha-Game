using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class EmployeesServiceGuard : IEmployeesService
{
    private readonly EmployeesService _inner;
    private readonly ServiceGuard _guard;

    public EmployeesServiceGuard(EmployeesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueEmployeesIdAsync()
    {
        return _guard.RunAsync(
            "employees.view.getUniqueEmployeesIdAsync",
            Perm.Of(Module.EMPLOYEES, Action.VIEW),
            () => _inner.GetUniqueEmployeesIdAsync(),
            null);
    }

    public Task<List<Employees>> GetEmployeesAsync(string userId, int pageSize, int offset)
    {
        return _guard.RunForUserAsync(
            "employees.view.getEmployeesAsync",
            userId,
            Perm.Of(Module.EMPLOYEES, Action.VIEW),
            () => _inner.GetEmployeesAsync(userId, pageSize, offset),
            null);
    }

    public Task<int> GetEmployeesCountAsync(string rare)
    {
        return _guard.RunAsync(
            "employees.view.getEmployeesCountAsync",
            Perm.Of(Module.EMPLOYEES, Action.VIEW),
            () => _inner.GetEmployeesCountAsync(rare),
            null);
    }

    public Task<List<Employees>> GetEmployeesWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "employees.view.getEmployeesWithPriceAsync",
            Perm.Of(Module.EMPLOYEES, Action.VIEW),
            () => _inner.GetEmployeesWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetEmployeesWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "employees.view.getEmployeesWithPriceCountAsync",
            Perm.Of(Module.EMPLOYEES, Action.VIEW),
            () => _inner.GetEmployeesWithPriceCountAsync(),
            null);
    }

    public Task<Employees> GetEmployeeByIdAsync(string id)
    {
        return _guard.RunAsync(
            "employees.view.getEmployeeByIdAsync",
            Perm.Of(Module.EMPLOYEES, Action.VIEW),
            () => _inner.GetEmployeeByIdAsync(id),
            null);
    }

    public Task<Employees> SumPowerEmployeesPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "employees.view.sumPowerEmployeesPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerEmployeesPercentAsync(userId),
            null);
    }

}
