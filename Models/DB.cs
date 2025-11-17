using Microsoft.Data.SqlClient;
using XYZ_Fruit__prototype_.Models;
using static XYZ_Fruit__prototype_.Models.DB;

namespace XYZ_Fruit__prototype_.Models
{
    public class DB
    {
        SqlConnection connection = null;

        public bool connect()
        {
            string connectionString = "Server=OKOTAA\\SQLEXPRESS;Database=\"onlineproduct\";" +
                                      "Integrated Security=true;TrustServerCertificate=True;Encrypt=True;";
            connection = new SqlConnection(connectionString);
            try
            {
                connection.Open();
                if (connection.State == System.Data.ConnectionState.Open)
                    return true;
                else
                    return false;
            }
            catch (Exception) { return false; }
        }

        public void disconnect()
        {
            connection?.Close();
        }

        public void create(Product product)
        {
            string insertQuery = "INSERT INTO Product (name, price, quantity, unit, origin) VALUES (@name, @price, @quantity, @unit, @origin)";
            using (SqlCommand command = new SqlCommand(insertQuery, connection))
            {
                command.Parameters.AddWithValue("@name", product.name);
                command.Parameters.AddWithValue("@price", product.price);
                command.Parameters.AddWithValue("@quantity", product.quantity);
                command.Parameters.AddWithValue("@unit", product.unit);
                command.Parameters.AddWithValue("@origin", product.origin);
                command.ExecuteNonQuery();
            }
        }

        public void update(Product product)
        {
            string updateQuery = "UPDATE Product SET name = @name, price = @price, quantity=@quantity, unit = @unit, origin=@origin WHERE id = @id";
            using (SqlCommand command = new SqlCommand(updateQuery, connection))
            {
                command.Parameters.AddWithValue("@name", product.name);
                command.Parameters.AddWithValue("@price", product.price);
                command.Parameters.AddWithValue("@quantity", product.quantity);
                command.Parameters.AddWithValue("@unit", product.unit);
                command.Parameters.AddWithValue("@origin", product.origin);
                command.Parameters.AddWithValue("@id", product.id);
                command.ExecuteNonQuery();
            }
        }

        public void delete(int id)
        {
            string deleteQuery = "DELETE FROM Product WHERE id = @id";
            using (SqlCommand command = new SqlCommand(deleteQuery, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }
        }

        public List<Product> read()
        {
            List<Product> productList = new List<Product>();
            string selectQuery = "SELECT * FROM Product";
            using (SqlCommand command = new SqlCommand(selectQuery, connection))
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Product product = new Product
                        {
                            id = Convert.ToInt32(reader["id"]),
                            name = reader["name"].ToString(),
                            price = Convert.ToDecimal(reader["price"]),
                            quantity = Convert.ToInt32(reader["quantity"]),
                            unit = reader["unit"].ToString(),
                            origin = reader["origin"].ToString(),
                        };

                        productList.Add(product);
                    }
                }
            }
            return productList;
        }

        public Product read(int id)
        {
            Product product = null;
            string selectQuery = "SELECT * FROM Product where id = @id";
            using (SqlCommand command = new SqlCommand(selectQuery, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        product = new Product
                        {
                            id = Convert.ToInt32(reader["id"]),
                            name = reader["name"].ToString(),
                            price = Convert.ToDecimal(reader["price"]),
                            quantity = Convert.ToInt32(reader["quantity"]),
                            unit = reader["unit"].ToString(),
                            origin = reader["origin"].ToString()
                        };
                    }
                }
            }
            return product;
        }

        public class UserService
        {
            private List<LoginViewModel> users = new List<LoginViewModel>
            {
                new LoginViewModel { username = "qwer", password = "qwer" },
                new LoginViewModel { username = "user", password = "1234" }
            };
            public bool AuthenticateUser(string username, string password)
            {
                var user = users.FirstOrDefault(u => u.username == username);

                if (user != null && user.password == password)
                {
                    return true;
                }

                return false;
            }
        }


    }
}
