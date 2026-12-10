using ShopEase.Models;
using ShopEase.Utils;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ShopEase.Data
{
    public class UserRepository
    {
        // LOGIN
        public User Login(string username, string password, out string error)
        {
            error = "";

            string sql = @"
                SELECT u.UserId, u.FullName, u.Username, u.Email,
                       u.Role, u.Status, s.ShopId, s.ShopName
                FROM Users u
                LEFT JOIN Shops s ON s.OwnerId = u.UserId
                WHERE u.Username = @username
                AND u.PasswordHash = @hash";

            using (SqlConnection con = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@hash",
                    PasswordHasher.Hash(password));

                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        error = "Wrong username or password.";
                        return null;
                    }

                    string status = reader["Status"].ToString();

                    if (status != "Active")
                    {
                        error = status == "Pending"
                            ? "Your account is waiting for approval."
                            : "Your account is not active.";

                        return null;
                    }

                    int id = Convert.ToInt32(reader["UserId"]);
                    string name = reader["FullName"].ToString();
                    string email = reader["Email"].ToString();
                    string role = reader["Role"].ToString();

                    if (role == "SuperAdmin")
                        return new SuperAdmin(id, name, username, email);

                    if (role == "ShopOwner")
                    {
                        if (reader["ShopId"] == DBNull.Value)
                        {
                            error = "Shop information not found.";
                            return null;
                        }

                        return new ShopOwner(
                            id, name, username, email,
                            Convert.ToInt32(reader["ShopId"]),
                            reader["ShopName"].ToString());
                    }

                    return new Customer(id, name, username, email);
                }
            }
        }

        // CHECK USERNAME
        public bool UsernameExists(string username)
        {
            object count = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Username = @username",
                new SqlParameter("@username", username));

            return Convert.ToInt32(count) > 0;
        }

        // CHECK EMAIL
        public bool EmailExists(string email)
        {
            object count = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Email = @email",
                new SqlParameter("@email", email));

            return Convert.ToInt32(count) > 0;
        }

        // REGISTER USER
        public bool Register(
            string fullName,
            string username,
            string password,
            string email,
            string phone,
            string role,
            string shopName,
            string location,
            out string error)
        {
            error = "";

            using (SqlConnection con = DbHelper.GetConnection())
            {
                con.Open();

                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    string status = role == "Customer"
                        ? "Active"
                        : "Pending";

                    string sql = @"
                        INSERT INTO Users
                        (FullName, Username, PasswordHash,
                         Email, Phone, Role, Status, CreatedAt)
                        VALUES
                        (@name, @username, @password,
                         @email, @phone, @role, @status, GETDATE());

                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    int userId;

                    using (SqlCommand cmd = new SqlCommand(sql, con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@name", fullName);
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password",
                            PasswordHasher.Hash(password));
                        cmd.Parameters.AddWithValue("@email", email);

                        cmd.Parameters.AddWithValue(
                            "@phone",
                            string.IsNullOrWhiteSpace(phone)
                                ? (object)DBNull.Value
                                : phone);

                        cmd.Parameters.AddWithValue("@role", role);
                        cmd.Parameters.AddWithValue("@status", status);

                        userId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // CREATE SHOP FOR SHOPOWNER
                    if (role == "ShopOwner")
                    {
                        string shopSql = @"
                            INSERT INTO Shops
                            (OwnerId, ShopName, Location)
                            VALUES
                            (@ownerId, @shopName, @location)";

                        using (SqlCommand cmd =
                            new SqlCommand(shopSql, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ownerId", userId);
                            cmd.Parameters.AddWithValue("@shopName", shopName);
                            cmd.Parameters.AddWithValue("@location", location);

                            cmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();

                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    error = ex.Message;
                    return false;
                }
            }
        }

        // GET ALL USERS
        public DataTable GetAllUsers()
        {
            string sql = @"
                SELECT UserId, FullName, Username, Email,
                       Phone, Role, Status, CreatedAt
                FROM Users
                ORDER BY UserId";

            return DbHelper.GetDataTable(sql);
        }

        // CHANGE USER STATUS
        public bool ChangeStatus(int userId, string newStatus)
        {
            string sql = @"
                UPDATE Users
                SET Status = @status
                WHERE UserId = @id
                AND Role <> 'SuperAdmin'";

            int rows = DbHelper.ExecuteNonQuery(
                sql,
                new SqlParameter("@status", newStatus),
                new SqlParameter("@id", userId));

            return rows > 0;
        }
    }
}