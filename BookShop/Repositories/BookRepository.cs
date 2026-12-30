
using BookShop.Models.ViewModels;
using Microsoft.Data.SqlClient;

namespace BookShop.Repositories;

public interface IBookRepository
{
    Task<List<BookViewModel>> GetAllAsync();
    Task AddAsync(CreateBookViewModel model, int stock);
    Task<BookViewModel?> DetailsBookAsync(int id);
    Task<bool> GetBookByIdAsync(int id);
    Task<int> GetStockAsync(int bookId);
    Task DecreaseStockAsync(int bookId, int qty);
}

public class BookRepository : IBookRepository
{
    private readonly SqlConnection _conn;
    private readonly SqlTransaction _tx;

    public BookRepository(SqlConnection conn, SqlTransaction tx)
    {
        _conn = conn;
        _tx = tx;
    }

    public async Task<List<BookViewModel>> GetAllAsync()
    {
        var list = new List<BookViewModel>();
        const string sql = "SELECT Id, Title, Author, Category, Price, Stock FROM Books ORDER BY Id DESC";

        using var cmd = new SqlCommand(sql, _conn, _tx);
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(new BookViewModel
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                Author = reader.GetString(reader.GetOrdinal("Author")),
                Category = reader.GetString(reader.GetOrdinal("Category")),
                Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                InStock = reader.GetInt32(reader.GetOrdinal("Stock")) > 0
            });
        }

        return list;
    }
    public async Task<BookViewModel?> DetailsBookAsync(int id)
    {
        const string sql = "SELECT Id, Title, Author, Category, Price, Stock FROM Books WHERE Id = @id";
        using var cmd = new SqlCommand(sql, _conn, _tx);
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new BookViewModel
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                Author = reader.GetString(reader.GetOrdinal("Author")),
                Category = reader.GetString(reader.GetOrdinal("Category")),
                Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                InStock = reader.GetInt32(reader.GetOrdinal("Stock")) > 0
            };
        }

        return null;
    }

    public async Task<bool> GetBookByIdAsync(int id)
    {
        const string sql = @"
        SELECT TOP 1 1 FROM Books WHERE Id = @id;";

        using var cmd = new SqlCommand(sql, _conn, _tx);
        cmd.Parameters.AddWithValue("@id", id);

        var result = await cmd.ExecuteScalarAsync();
        return result != null;
    }

    public async Task AddAsync(CreateBookViewModel model, int stock)
    {
        const string sql = @"
            INSERT INTO Books (Title, Author, Category, Price, Stock)
            VALUES (@Title, @Author, @Category, @Price, @Stock)";

        using var cmd = new SqlCommand(sql, _conn, _tx);
        cmd.Parameters.AddWithValue("@Title", model.Title);
        cmd.Parameters.AddWithValue("@Author", model.Author);
        cmd.Parameters.AddWithValue("@Category", model.Category);
        cmd.Parameters.AddWithValue("@Price", model.Price);
        cmd.Parameters.AddWithValue("@Stock", stock);

        await cmd.ExecuteNonQueryAsync();
    }

    
    public async Task<int> GetStockAsync(int bookId)
    {
        const string sql = "SELECT Stock FROM Books WHERE Id = @Id";
        using var cmd = new SqlCommand(sql, _conn, _tx);
        cmd.Parameters.AddWithValue("@Id", bookId);

        var result = await cmd.ExecuteScalarAsync();
        return result == null ? -1 : Convert.ToInt32(result);
    }

    public async Task DecreaseStockAsync(int bookId, int qty)
    {
        const string sql = "UPDATE Books SET Stock = Stock - @Qty WHERE Id = @Id";
        using var cmd = new SqlCommand(sql, _conn, _tx);
        cmd.Parameters.AddWithValue("@Qty", qty);
        cmd.Parameters.AddWithValue("@Id", bookId);

        await cmd.ExecuteNonQueryAsync();
    }
}