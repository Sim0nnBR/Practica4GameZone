using System;
using MySql.Data.MySqlClient;

namespace Practica4GameZone
{
    public class DatabaseHelper
    {
        public MySqlConnection AbrirConexion()
        {
            string password = Environment.GetEnvironmentVariable(
                "GAMEZONE_DB_PASSWORD",
                EnvironmentVariableTarget.User) ?? "";

            MySqlConnectionStringBuilder datos =
                new MySqlConnectionStringBuilder();

            datos.Server = "localhost";
            datos.Port = 3306;
            datos.Database = "gamezone";
            datos.UserID = "root";
            datos.Password = password.Trim();

            MySqlConnection conn =
                new MySqlConnection(datos.ConnectionString);

            conn.Open();
            return conn;
        }

        public void CerrarConexion(MySqlConnection conn)
        {
            if (conn != null)
            {
                conn.Close();
            }
        }
    }
}