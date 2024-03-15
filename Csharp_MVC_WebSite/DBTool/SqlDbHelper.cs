using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Csharp_MVC_WebSite.DBTool
{
    public class SqlDbHelper
    {
        private readonly string _connstr;
        public IDbConnection Connection
        {
            get { return new SqlConnection(_connstr); }
        }
        public SqlDbHelper(string connstr)
        {
            _connstr = connstr;
        }
        public async Task<DataTable> getDataTableAsync(string sql)
        {
            using (IDbConnection conn = Connection)
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, (SqlConnection)conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    await Task.Run(() => adapter.Fill(dt));
                    return dt;

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.WriteLine(ex.StackTrace);
                }

            }
            return null;
        }

        public async Task<DataTable> getDataTableAsync(string sql, Dictionary<string, string> dict)
        {

            try
            {
                using (SqlConnection conn = (SqlConnection)Connection)
                {
                    await conn.OpenAsync();

                    using (var command = conn.CreateCommand())
                    {
                        command.CommandText = sql;

                        foreach (var parameter in dict)
                        {
                            command.Parameters.AddWithValue(parameter.Key, parameter.Value);
                        }
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            var dataTable = new DataTable();
                            dataTable.Load(reader);
                            return dataTable;
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
            }

            return null;
        }

        public int ExecuteNonQuery(DbCommand cmd)
        {
            try
            {
                using (SqlConnection conn = (SqlConnection)Connection)
                {
                    using (cmd)
                    {
                        // 開啟資料庫連線
                        conn.Open();

                        // 執行 SQL 指令，並取得受影響的行數
                        int rowsAffected = cmd.ExecuteNonQuery();

                        Console.WriteLine($"執行成功，受影響的行數: {rowsAffected}");
                        return rowsAffected;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"執行fail: {ex.Message}");
            }
            return -1;

        }
        public int ExecuteNonQuery(string sql)
        {
            try
            {
                using (SqlConnection conn = (SqlConnection)Connection)
                {
                    using (SqlCommand command = new SqlCommand(sql, conn))
                    {
                        // 開啟資料庫連線
                        conn.Open();

                        // 執行 SQL 指令，並取得受影響的行數
                        int rowsAffected = command.ExecuteNonQuery();

                        Console.WriteLine($"執行成功，受影響的行數: {rowsAffected}");
                        return rowsAffected;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"執行fail: {ex.Message}");

            }
            return -1;
        }

        public int ExecuteNonQuery(string sql, Dictionary<string, string> dict)
        {
            try
            {
                using (SqlConnection conn = (SqlConnection)Connection)
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        foreach (string key in dict.Keys)
                        {
                            cmd.Parameters.Add(key, SqlDbType.NVarChar).Value = dict[key];

                        }
                        // 開啟資料庫連線
                        conn.Open();

                        // 執行 SQL 指令，並取得受影響的行數
                        int rowsAffected = cmd.ExecuteNonQuery();

                        Console.WriteLine($"執行成功，受影響的行數: {rowsAffected}");
                        return rowsAffected;
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"執行fail: {ex.Message}");
            }
            return -1;
        }

        public async Task<int> ExecuteNonQueryAsync(string sql, Dictionary<string, string> dict)
        {
            try
            {
                using (SqlConnection conn = (SqlConnection)Connection)
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        foreach (string key in dict.Keys)
                        {
                            cmd.Parameters.Add(key, SqlDbType.NVarChar).Value = dict[key];
                        }
                        // 開啟資料庫連線
                        await conn.OpenAsync();

                        // 執行 SQL 指令，並取得受影響的行數
                        int rowsAffected = await cmd.ExecuteNonQueryAsync();

                        Console.WriteLine($"執行成功，受影響的行數: {rowsAffected}");
                        return rowsAffected;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"執行fail: {ex.Message}");
                return -1;
            }
        }
        public DataTable getDataTable(string sql, Dictionary<string, string> dict)
        {
            using (SqlConnection conn = (SqlConnection)Connection)
            {
                try
                {

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (dict != null)
                        {
                            foreach (string key in dict.Keys)
                            {
                                cmd.Parameters.Add("@" + key, SqlDbType.NVarChar).Value = dict[key];
                            }
                        }
                        // 開啟資料庫連線
                        conn.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);

                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.WriteLine(ex.StackTrace);
                }
            }
            throw new NullReferenceException("getDataTable");
        }
    }
}