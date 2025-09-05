namespace SupportDesk.Application.Interfaces;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync();
}