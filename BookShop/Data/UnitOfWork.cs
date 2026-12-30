

// File: Data/IUnitOfWork.cs
using BookShop.Repositories;
using BookShop.Repositories;
using Microsoft.Data.SqlClient;
namespace BookShop.Data;
public interface IUnitOfWork : IDisposable
{
    IBookRepository Books { get; }
    IOrderRepository Orders { get; }
    void Commit();
    void Rollback();
}

// File: Data/UnitOfWork.cs




public class UnitOfWork : IUnitOfWork
{
    private readonly SqlConnection _conn;
    private readonly SqlTransaction _tx;

    public IBookRepository Books { get;  }
    public IOrderRepository Orders { get; }

    public UnitOfWork(IConfiguration config)
    {
        var connString = config.GetConnectionString("DefaultConnection")!;
        _conn = new SqlConnection(connString);
        _conn.Open();
        _tx = _conn.BeginTransaction();

        Books = new BookRepository(_conn, _tx);
        Orders = new OrderRepository(_conn, _tx);
    }

    public void Commit()
    {
        try
        {
            _tx.Commit();
        }
        catch
        {
            _tx.Rollback();
            throw;
        }
    }

    public void Rollback() => _tx.Rollback();

    public void Dispose()
    {
        _tx?.Dispose();
        _conn?.Dispose();
    }
}