using Microsoft.Data.SqlClient;

namespace BookShop.Repositories
{
    public interface IOrderRepository
    {
        Task AddOrderAsync(int bookId, string customerEmail, int qty);
    }
    public class OrderRepository:IOrderRepository
    {
        private readonly SqlConnection _conn;
        private readonly SqlTransaction _tx;
        public OrderRepository(SqlConnection conn, SqlTransaction tx) { 
            _conn = conn;
            _tx = tx;
        }
        public async Task AddOrderAsync(int bookId, string customerEmail, int qty)
        {
            const string sql = @"
            INSERT INTO Orders (BookId, CustomerEmail, Quantity)
            VALUES (@BookId, @Email, @Qty)";

            using var cmd = new SqlCommand(sql, _conn, _tx);
            cmd.Parameters.AddWithValue("@BookId", bookId);
            cmd.Parameters.AddWithValue("@Email", customerEmail);
            cmd.Parameters.AddWithValue("@Qty", qty);

            await cmd.ExecuteNonQueryAsync();
        }
    }
}
