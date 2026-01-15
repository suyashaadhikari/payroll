using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Data.Common;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;

namespace BroadwayIntroduction.DAO
{
    public static class DbContextExtensions
    {
        public static ObjectContext GetObjectContext(this DbContext context)
        {
            return ((IObjectContextAdapter)context).ObjectContext;
        }

        public static IDbDataParameter CreateParameter(this IDbCommand cmd, string name, object value)
        {
            var parameter = cmd.CreateParameter();
            parameter.ParameterName = (name.Contains("@") ? name : string.Concat("@", name));
            parameter.Value = value;
            return parameter;
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Security",
             "CA2100:Review SQL queries for security vulnerabilities")]
        public static void ExecuteDataReader(this DbContext context, string query, CommandType commandType,
            Action<Dictionary<string, object>> args, Action<SqlDataReader> actParam, Dictionary<string, object> tvps = null)
        {
            var dict = new Dictionary<string, object>();
            args(dict);

            SqlDataReader reader;
            var conString = context.Database.GetConnectionString();
            using (var con = new SqlConnection(conString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.CommandText = query;
                    cmd.CommandType = commandType;
                    cmd.Parameters.Clear();

                    if (dict != null && dict.Count > 0)
                    {
                        foreach (var key in dict.Keys)
                        {
                            var value = dict[key] as DbParameter;
                            if (value != null)
                            {
                                cmd.Parameters.Add(value);
                            }
                            else
                            {
                                var parameter = cmd.CreateParameter(key, dict[key]);
                                cmd.Parameters.Add(parameter);
                            }
                        }
                    }
                    if (tvps != null && tvps.Count > 0)
                    {
                        foreach (var key in tvps.Keys)
                        {
                            cmd.Parameters.Add(key, SqlDbType.Structured).Value = tvps[key];
                        }
                    }
                    con.Open();
                    reader = cmd.ExecuteReader();

                    actParam(reader);
                    con.Close();
                }
            }
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Security",
             "CA2100:Review SQL queries for security vulnerabilities")]
        public static DataSet ExecuteDataSet(this DbContext context, string query, CommandType commandType,
            Dictionary<string, object> args)
        {
            var ds = new DataSet();
            var conString = context.Database.GetConnectionString();
            using (var con = new SqlConnection(conString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.CommandTimeout = 200;
                    cmd.CommandText = query;
                    cmd.CommandType = commandType;
                    cmd.Parameters.Clear();

                    if (args != null && args.Count > 0)
                    {
                        foreach (var key in args.Keys)
                        {
                            var value = args[key] as DbParameter;
                            if (value != null)
                            {
                                cmd.Parameters.Add(value);
                            }
                            else
                            {
                                var parameter = cmd.CreateParameter(key, args[key]);
                                cmd.Parameters.Add(parameter);
                            }
                        }
                    }
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(ds);
                    }
                }
            }
            return ds;
        }

        public static DataSet ExecuteDataSet(this DbContext context, string query, CommandType commandType,
            Action<Dictionary<string, object>> args)
        {
            var dict = new Dictionary<string, object>();
            args(dict);

            return ExecuteDataSet(context, query, commandType, dict);
        }

        public static DataSet ExecuteDataSet(this DbContext context, string storedProcedureName,
            Action<Dictionary<string, object>> args)
        {
            return ExecuteDataSet(context, storedProcedureName, CommandType.StoredProcedure, args);
        }




        public static DataTable GetDataTable(this DbContext context, string storeProcedureName, Action<Dictionary<string, object>> args)
        {
            var ds = ExecuteDataSet(context, storeProcedureName, args);
            if (ds.Tables.Count > 0)
            {
                return ds.Tables[0];
            }
            else
            {
                return null;
            }
        }
        public static DataTable GetDataTable(this DbContext context, string storeProcedureName, CommandType type, Action<Dictionary<string, object>> args)
        {
            var ds = ExecuteDataSet(context, storeProcedureName, type, args);
            if (ds.Tables.Count > 0)
            {
                return ds.Tables[0];
            }
            else
            {
                return null;
            }
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Security",
             "CA2100:Review SQL queries for security vulnerabilities")]
        public static T ExecuteScalar<T>(this DbContext context, string query, CommandType commandType,
            Dictionary<string, object> args)
        {
            DbConnection conn = context.Database.GetDbConnection();
            ConnectionState initialState = conn.State;
            try
            {
                if (initialState != ConnectionState.Open)
                    conn.Open(); // open connection if not already open
                using (DbCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = query;
                    cmd.CommandType = commandType;
                    cmd.Parameters.Clear();

                    if (args != null && args.Count > 0)
                    {
                        foreach (var key in args.Keys)
                        {
                            var parameter = cmd.CreateParameter(key, args[key]);
                            cmd.Parameters.Add(parameter);
                        }
                    }
                    var value = cmd.ExecuteScalar();
                    if (value == DBNull.Value) return default(T);
                    return (T)value;
                }
            }
            finally
            {
                if (initialState != ConnectionState.Open)
                    conn.Close(); // only close connection if not initially open
            }
        }

        public static T ExecuteScalar<T>(this DbContext context, string query, CommandType commandType,
            Action<Dictionary<string, object>> args)
        {
            var dict = new Dictionary<string, object>();
            args(dict);
            return ExecuteScalar<T>(context, query, commandType, dict);
        }

        public static T ExecuteScalar<T>(this DbContext context, string query, Dictionary<string, object> args)
        {
            return ExecuteScalar<T>(context, query, CommandType.Text, args);
        }

        public static T ExecuteScalar<T>(this DbContext context, string query, Action<Dictionary<string, object>> args)
        {
            return ExecuteScalar<T>(context, query, CommandType.Text, args);
        }
    }
}
