using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace ITAssetManagement.DAO
{
    public sealed class DbProvider
    {
        public const string ConnectionName = "ITAssetDb";

        public string ConnectionString
        {
            get
            {
                string connectionString = ConnectionStringStore.LoadConnectionString();
                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    throw new InvalidOperationException("Chưa cấu hình kết nối cơ sở dữ liệu.");
                }

                return connectionString;
            }
        }

        public DataTable ExecuteDataTable(string storedProcedure, params SqlParameter[] parameters)
        {
            using (SqlConnection cn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = CreateCommand(cn, storedProcedure, parameters))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public DataSet ExecuteDataSet(string storedProcedure, params SqlParameter[] parameters)
        {
            using (SqlConnection cn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = CreateCommand(cn, storedProcedure, parameters))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                DataSet ds = new DataSet();
                adapter.Fill(ds);
                return ds;
            }
        }

        public object ExecuteScalar(string storedProcedure, params SqlParameter[] parameters)
        {
            using (SqlConnection cn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = CreateCommand(cn, storedProcedure, parameters))
            {
                cn.Open();
                return cmd.ExecuteScalar();
            }
        }

        public int ExecuteNonQuery(string storedProcedure, params SqlParameter[] parameters)
        {
            using (SqlConnection cn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = CreateCommand(cn, storedProcedure, parameters))
            {
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public TResult ExecuteTransaction<TResult>(Func<SqlConnection, SqlTransaction, TResult> action)
        {
            using (SqlConnection cn = new SqlConnection(ConnectionString))
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        TResult result = action(cn, tx);
                        tx.Commit();
                        return result;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public static SqlCommand CreateCommand(SqlConnection connection, string storedProcedure, IEnumerable<SqlParameter> parameters, SqlTransaction transaction = null)
        {
            SqlCommand cmd = new SqlCommand(storedProcedure, connection, transaction)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 60
            };
            if (parameters != null)
            {
                foreach (SqlParameter p in parameters)
                {
                    cmd.Parameters.Add(p);
                }
            }
            return cmd;
        }

        public static SqlParameter Param(string name, object value, SqlDbType type)
        {
            SqlParameter parameter = new SqlParameter(name, type);
            if (type == SqlDbType.Decimal) { parameter.Precision = 18; parameter.Scale = 4; }
            if (type == SqlDbType.Timestamp || type == SqlDbType.Binary)
            {
                parameter.Size = 8;
            }

            if ((type == SqlDbType.NVarChar || type == SqlDbType.VarChar) && value == null)
            {
                parameter.Size = -1;
            }

            parameter.Value = value ?? DBNull.Value;
            return parameter;
        }
    }
}
