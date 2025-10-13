using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Core.Exceptions;
using Core.Extensions;
using Core.Auxiliares;


namespace Repositorio.Extensions.DatabaseExtensions
{
    public static class DatabaseExtensions
    {
        #region Private Enum QueryType

        private enum QueryType
        {
            ExecuteNonQuery,
            ExecuteScalar,
            ExecuteReader,
            ExecuteTable,
            ExecuteDataSet
        }

        #endregion

        #region GetDbConnectionFromConfig / GetDefaultDbConnectionFromConfig (these are not extensions, but static methods)

        public static IDbConnection GetDbConnectionFromConnectionString(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new Exception("La cadena de conexión es nula o vacía");
            }
            return new SqlConnection(connectionString);
        }

        public static IDbConnection GetDbConnectionFromConfig(string connectionStringName)
        {
            IDbConnection conn = null;

            string connString = CadenaConexionBD.obtenerCadenaConexion();
            
            if (!connString.Equals(string.Empty))
                conn = GetDbConnectionFromConnectionString(connString);

            return conn;
        }

        public static IDbConnection GetDefaultDbConnectionFromConfig()
        {
            return GetDbConnectionFromConfig("DatabaseFrameworkConnection");
        }

        #endregion

        #region GetNullableValue / GetValue

        public static T? GetNullableValue<T>(this IDataReader rdr, int ordinal) where T : struct
        {
            object value = rdr.GetValue(ordinal);
            if (value == null || value is DBNull)
            {
                return null;
            }
            else
            {
                return (T)Convert.ChangeType(value, typeof(T));
            }
        }

        public static T GetValue<T>(this IDataReader rdr, int ordinal) where T : struct
        {
            object value = rdr.GetValue(ordinal);
            return (T)Convert.ChangeType(value, typeof(T));
        }
       
        #endregion

        #region GetTableFromLst
            public static DataTable GetTableFromLst<T, V>(T items, string field) where T : IEnumerable<V>
            {
                DataTable dtItems = new DataTable();
                dtItems.Columns.Add(field, typeof(String));
                DataRow workRow;
                foreach (V item in items)
                {
                    workRow = dtItems.NewRow();
                    workRow[field] = item;
                    dtItems.Rows.Add(workRow);
                }
                return dtItems;
            }
        #endregion

        #region ExecuteProcedureScalar

        public static object ExecuteProcedureScalar(
            this IDbConnection connection,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return ExecuteCommand(connection, null, QueryType.ExecuteScalar, null, procedureName, true, procedureParameters);
        }

        public static object ExecuteProcedureScalar(
            this IDbTransaction tran,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return ExecuteCommand(tran.Connection, tran, QueryType.ExecuteScalar, null, procedureName, true, procedureParameters);
        }

        public static object ExecuteProcedureScalar(
            this IDbConnection connection,
            DbOptions dboptions,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return ExecuteCommand(connection, null, QueryType.ExecuteScalar, dboptions, procedureName, true, procedureParameters);
        }

        public static object ExecuteProcedureScalar(
            this IDbTransaction tran,
            DbOptions dboptions,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return ExecuteCommand(tran.Connection, tran, QueryType.ExecuteScalar, dboptions, procedureName, true, procedureParameters);
        }

        #endregion

        #region ExecuteProcedureNonQuery

        public static int ExecuteProcedureNonQuery(
            this IDbConnection connection,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return (int)ExecuteCommand(connection, null, QueryType.ExecuteNonQuery, null, procedureName, true, procedureParameters);
        }

        public static int ExecuteProcedureNonQuery(
            this IDbTransaction tran,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return (int)ExecuteCommand(tran.Connection, tran, QueryType.ExecuteNonQuery, null, procedureName, true, procedureParameters);
        }

        public static int ExecuteProcedureNonQuery(
            this IDbConnection connection,
            DbOptions dboptions,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return (int)ExecuteCommand(connection, null, QueryType.ExecuteNonQuery, dboptions, procedureName, true, procedureParameters);
        }

        public static int ExecuteProcedureNonQuery(
            this IDbTransaction tran,
            DbOptions dboptions,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return (int)ExecuteCommand(tran.Connection, tran, QueryType.ExecuteNonQuery, dboptions, procedureName, true, procedureParameters);
        }

        #endregion

        #region ExecuteProcedureReader

        public static IDataReader ExecuteProcedureReader(
            this IDbConnection connection,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return (IDataReader)ExecuteCommand(connection, null, QueryType.ExecuteReader, null, procedureName, true, procedureParameters);
        }

        public static IDataReader ExecuteProcedureReader(
            this IDbTransaction tran,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return (IDataReader)ExecuteCommand(tran.Connection, tran, QueryType.ExecuteReader, null, procedureName, true, procedureParameters);
        }


        public static IDataReader ExecuteProcedureReader(
            this IDbConnection connection,
            DbOptions dboptions,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return (IDataReader)ExecuteCommand(connection, null, QueryType.ExecuteReader, dboptions, procedureName, true, procedureParameters);
        }

        public static IDataReader ExecuteProcedureReader(
            this IDbTransaction tran,
            DbOptions dboptions,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return (IDataReader)ExecuteCommand(tran.Connection, tran, QueryType.ExecuteReader, dboptions, procedureName, true, procedureParameters);
        }

        #endregion

        #region ExecuteProcedureDataTable

        public static DataTable ExecuteProcedureDataTable(
            this IDbConnection connection,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return (DataTable)ExecuteCommand(connection, null, QueryType.ExecuteTable, null, procedureName, true, procedureParameters);
        }

        public static DataTable ExecuteProcedureDataTable(
            this IDbTransaction tran,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return (DataTable)ExecuteCommand(tran.Connection, tran, QueryType.ExecuteTable, null, procedureName, true, procedureParameters);
        }

        public static DataTable ExecuteProcedureDataTable(
            this IDbConnection connection,
            DbOptions dboptions,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return (DataTable)ExecuteCommand(connection, null, QueryType.ExecuteTable, dboptions, procedureName, true, procedureParameters);
        }

        public static DataTable ExecuteProcedureDataTable(
            this IDbTransaction tran,
            DbOptions dboptions,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return (DataTable)ExecuteCommand(tran.Connection, tran, QueryType.ExecuteTable, dboptions, procedureName, true, procedureParameters);
        }

        #endregion

        #region ExecuteProcedureDataSet

        public static DataSet ExecuteProcedureDataSet(
            this IDbConnection connection,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return (DataSet)ExecuteCommand(connection, null, QueryType.ExecuteDataSet, null, procedureName, true, procedureParameters);
        }

        public static DataSet ExecuteProcedureDataSet(
            this IDbTransaction tran,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return (DataSet)ExecuteCommand(tran.Connection, tran, QueryType.ExecuteDataSet, null, procedureName, true, procedureParameters);
        }

        public static DataSet ExecuteProcedureDataSet(
            this IDbConnection connection,
            string[] tableNames,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return (DataSet)ExecuteCommand(connection, null, QueryType.ExecuteDataSet, null, procedureName, true, procedureParameters, tableNames);
        }

        public static DataSet ExecuteProcedureDataSet(
            this IDbTransaction tran,
            string[] tableNames,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return (DataSet)ExecuteCommand(tran.Connection, tran, QueryType.ExecuteDataSet, null, procedureName, true, procedureParameters, tableNames);
        }


        //dboptions versions
        public static DataSet ExecuteProcedureDataSet(
            this IDbConnection connection,
            DbOptions dboptions,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return (DataSet)ExecuteCommand(connection, null, QueryType.ExecuteDataSet, dboptions, procedureName, true, procedureParameters);
        }

        public static DataSet ExecuteProcedureDataSet(
            this IDbTransaction tran,
            DbOptions dboptions,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return (DataSet)ExecuteCommand(tran.Connection, tran, QueryType.ExecuteDataSet, dboptions, procedureName, true, procedureParameters);
        }

        public static DataSet ExecuteProcedureDataSet(
            this IDbConnection connection,
            DbOptions dboptions,
            string[] tableNames,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return (DataSet)ExecuteCommand(connection, null, QueryType.ExecuteDataSet, dboptions, procedureName, true, procedureParameters, tableNames);
        }

        public static DataSet ExecuteProcedureDataSet(
            this IDbTransaction tran,
            DbOptions dboptions,
            string[] tableNames,
            string procedureName,
            params DbParameterDefinition[] procedureParameters)
        {
            return (DataSet)ExecuteCommand(tran.Connection, tran, QueryType.ExecuteDataSet, dboptions, procedureName, true, procedureParameters, tableNames);
        }

        #endregion

        #region ExecuteSqlTextScalar

        public static object ExecuteSqlTextScalar(
            this IDbConnection connection,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return ExecuteCommand(connection, null, QueryType.ExecuteScalar, null, sqlText, false, sqlTextParameters);
        }

        public static object ExecuteSqlTextScalar(
            this IDbTransaction tran,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return ExecuteCommand(tran.Connection, tran, QueryType.ExecuteScalar, null, sqlText, false, sqlTextParameters);
        }

        public static object ExecuteSqlTextScalar(
            this IDbConnection connection,
            DbOptions dboptions,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return ExecuteCommand(connection, null, QueryType.ExecuteScalar, dboptions, sqlText, false, sqlTextParameters);
        }

        public static object ExecuteSqlTextScalar(
            this IDbTransaction tran,
            DbOptions dboptions,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return ExecuteCommand(tran.Connection, tran, QueryType.ExecuteScalar, dboptions, sqlText, false, sqlTextParameters);
        }

        #endregion

        #region ExecuteSqlTextNonQuery

        public static int ExecuteSqlTextNonQuery(
            this IDbConnection connection,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return (int)ExecuteCommand(connection, null, QueryType.ExecuteNonQuery, null, sqlText, false, sqlTextParameters);
        }

        public static int ExecuteSqlTextNonQuery(
            this IDbTransaction tran,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return (int)ExecuteCommand(tran.Connection, tran, QueryType.ExecuteNonQuery, null, sqlText, false, sqlTextParameters);
        }

        public static int ExecuteSqlTextNonQuery(
            this IDbConnection connection,
            DbOptions dboptions,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return (int)ExecuteCommand(connection, null, QueryType.ExecuteNonQuery, dboptions, sqlText, false, sqlTextParameters);
        }

        public static int ExecuteSqlTextNonQuery(
            this IDbTransaction tran,
            DbOptions dboptions,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return (int)ExecuteCommand(tran.Connection, tran, QueryType.ExecuteNonQuery, dboptions, sqlText, false, sqlTextParameters);
        }

        #endregion

        #region ExecuteSqlTextReader

        public static IDataReader ExecuteSqlTextReader(
            this IDbConnection connection,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return (IDataReader)ExecuteCommand(connection, null, QueryType.ExecuteReader, null, sqlText, false, sqlTextParameters);
        }

        public static IDataReader ExecuteSqlTextReader(
            this IDbTransaction tran,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return (IDataReader)ExecuteCommand(tran.Connection, tran, QueryType.ExecuteReader, null, sqlText, false, sqlTextParameters);
        }

        public static IDataReader ExecuteSqlTextReader(
            this IDbConnection connection,
            DbOptions dboptions,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return (IDataReader)ExecuteCommand(connection, null, QueryType.ExecuteReader, dboptions, sqlText, false, sqlTextParameters);
        }

        public static IDataReader ExecuteSqlTextReader(
            this IDbTransaction tran,
            DbOptions dboptions,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return (IDataReader)ExecuteCommand(tran.Connection, tran, QueryType.ExecuteReader, dboptions, sqlText, false, sqlTextParameters);
        }
        #endregion

        #region ExecuteSqlTextDataTable

        public static DataTable ExecuteSqlTextDataTable(
            this IDbConnection connection,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return (DataTable)ExecuteCommand(connection, null, QueryType.ExecuteTable, null, sqlText, false, sqlTextParameters);
        }

        public static DataTable ExecuteSqlTextDataTable(
            this IDbTransaction tran,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return (DataTable)ExecuteCommand(tran.Connection, tran, QueryType.ExecuteTable, null, sqlText, false, sqlTextParameters);
        }

        public static DataTable ExecuteSqlTextDataTable(
            this IDbConnection connection,
            DbOptions dboptions,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return (DataTable)ExecuteCommand(connection, null, QueryType.ExecuteTable, dboptions, sqlText, false, sqlTextParameters);
        }

        public static DataTable ExecuteSqlTextDataTable(
            this IDbTransaction tran,
            DbOptions dboptions,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return (DataTable)ExecuteCommand(tran.Connection, tran, QueryType.ExecuteTable, dboptions, sqlText, false, sqlTextParameters);
        }

        #endregion

        #region ExecuteSqlTextDataSet

        public static DataSet ExecuteSqlTextDataSet(
            this IDbConnection connection,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return (DataSet)ExecuteCommand(connection, null, QueryType.ExecuteDataSet, null, sqlText, false, sqlTextParameters);
        }

        public static DataSet ExecuteSqlTextDataSet(
            this IDbTransaction tran,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return (DataSet)ExecuteCommand(tran.Connection, tran, QueryType.ExecuteDataSet, null, sqlText, false, sqlTextParameters);
        }

        public static DataSet ExecuteSqlTextDataSet(
            this IDbConnection connection,
            string[] tableNames,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return (DataSet)ExecuteCommand(connection, null, QueryType.ExecuteDataSet, null, sqlText, false, sqlTextParameters, tableNames);
        }

        public static DataSet ExecuteSqlTextDataSet(
            this IDbTransaction tran,
            string[] tableNames,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return (DataSet)ExecuteCommand(tran.Connection, tran, QueryType.ExecuteDataSet, null, sqlText, false, sqlTextParameters, tableNames);
        }

        //DbOptions dboptions versions
        public static DataSet ExecuteSqlTextDataSet(
            this IDbConnection connection,
            DbOptions dboptions,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return (DataSet)ExecuteCommand(connection, null, QueryType.ExecuteDataSet, dboptions, sqlText, false, sqlTextParameters);
        }

        public static DataSet ExecuteSqlTextDataSet(
            this IDbTransaction tran,
            DbOptions dboptions,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return (DataSet)ExecuteCommand(tran.Connection, tran, QueryType.ExecuteDataSet, dboptions, sqlText, false, sqlTextParameters);
        }

        public static DataSet ExecuteSqlTextDataSet(
            this IDbConnection connection,
            DbOptions dboptions,
            string[] tableNames,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return (DataSet)ExecuteCommand(connection, null, QueryType.ExecuteDataSet, dboptions, sqlText, false, sqlTextParameters, tableNames);
        }

        public static DataSet ExecuteSqlTextDataSet(
            this IDbTransaction tran,
            DbOptions dboptions,
            string[] tableNames,
            string sqlText,
            params DbParameterDefinition[] sqlTextParameters)
        {
            return (DataSet)ExecuteCommand(tran.Connection, tran, QueryType.ExecuteDataSet, dboptions, sqlText, false, sqlTextParameters, tableNames);
        }

        #endregion

        #region Private Methods

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Security", "CA2100:Review SQL queries for security vulnerabilities")]
        private static object ExecuteCommand(IDbConnection conn, IDbTransaction tran, QueryType qt, DbOptions dboptions, string storedProcedureNameOrSqlTextCommand, bool isStoredProcedure, DbParameterDefinition[] parameters, string[] tableNames = null)
        {
            bool bOwnedConnection = false;
            List<DbParameterDefinition> lstParameters = new List<DbParameterDefinition>(parameters);
            try
            {
                dboptions = dboptions ?? new DbOptions();

                if (qt == QueryType.ExecuteReader && lstParameters.Exists(param => param.ParameterDirection != ParameterDirection.Input))
                {
                    const string msg = "No pueden utilizarse parámetros OUTPUT/INPUTOUTPUT/RETURNVALUE para consultar un DataReader. Dichos parámetros no pueden ser leídos mientras no se cierren dicho DataReader, más información en: {0}";
                    const string url = "http://msdn.microsoft.com/en-us/library/system.data.sqlclient.sqlparameter.direction%28v=vs.110%29.aspx";
                    throw new Exception(string.Format(msg, url));
                }

                if (conn.State == ConnectionState.Broken || conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                    bOwnedConnection = true;
                }
                using (IDbCommand command = conn.CreateCommand())
                {
                    command.Transaction    = tran;
                    command.CommandType    = isStoredProcedure ? CommandType.StoredProcedure : CommandType.Text;
                    command.CommandTimeout = 1500;

                    /*if (dboptions._CommandTimeout.HasValue)
                    {
                        command.CommandTimeout = dboptions._CommandTimeout.Value;
                    }*/

                    command.CommandText = storedProcedureNameOrSqlTextCommand;
                    
                    lstParameters.ForEach(param => param.AddToCommand(command));

                    object retValue = ExecuteCommandByQueryType(qt, dboptions, tableNames, bOwnedConnection, command);

                    lstParameters.ForEach(param => {
                        if (param.ParameterDirection != ParameterDirection.Input)
                        {
                            param.Value = ((IDataParameter)command.Parameters[param.ParameterName]).Value;
                        }
                    });

                    return retValue;
                }
            }
            catch (Exception ex)
            {
                string formatLogInformation = FormatLogInformation(conn, qt, storedProcedureNameOrSqlTextCommand, isStoredProcedure, lstParameters);
                string errorMessage = string.Format("Error executing command:{1}{0}More Information--->{0}QueryInformation: {2}", Environment.NewLine, storedProcedureNameOrSqlTextCommand, formatLogInformation);
                throw new DatabaseExtensionException(errorMessage, formatLogInformation, ex);
            }
            finally
            {
                if (bOwnedConnection && qt != QueryType.ExecuteReader && conn.State == ConnectionState.Open)
                {
                    try { conn.Close(); }
                    catch (Exception) { ; }
                }
            }
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Security", "CA2100:Review SQL queries for security vulnerabilities"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2202:Do not dispose objects multiple times")]
        private static object ExecuteCommandByQueryType(QueryType qt, DbOptions dboptions, string[] tableNames, bool bOwnedConnection, IDbCommand command)
        {
            int numberOfTotalTries = dboptions._TotalExecutionsOnCommandTimeout;
            int tries = 0;
            while (true)
            {
                tries++;
                try
                {
                    switch (qt)
                    {
                    case QueryType.ExecuteNonQuery:
                        return command.ExecuteNonQuery();
                    case QueryType.ExecuteScalar:
                        return command.ExecuteScalar();
                    case QueryType.ExecuteReader:
                        return command.ExecuteReader(bOwnedConnection ? CommandBehavior.CloseConnection : CommandBehavior.Default);
                    case QueryType.ExecuteTable:
                        DataTable dt = new DataTable();
                        using (IDataReader rdr = command.ExecuteReader())
                        {
                            dt.Load(rdr, LoadOption.OverwriteChanges);
                            if (!rdr.IsClosed) rdr.Close();
                        }
                        return dt;
                    case QueryType.ExecuteDataSet:
                        return FillDataSet(command, tableNames);
                    default:
                        throw new Exception(string.Format("QueryType [{0}] not supported", qt));
                    }
                }
                catch (SqlException sqlEx)
                {
                    if (tries >= numberOfTotalTries || !(sqlEx.ErrorCode == -2146232060 && sqlEx.Number == -2))
                    {
                        throw;
                    }
                    System.Threading.Thread.Sleep(10 * tries);
                }
            }
        }

        private static DataSet FillDataSet(IDbCommand cmd, string[] tableNames)
        {
            const string systemCreatedTableNameRoot = "Table";
            DataSet ds = new DataSet();
            int i = 0;
            if (tableNames == null)
            {
                tableNames = new string[0];
            }
            using (IDataReader rdr = cmd.ExecuteReader())
            {
                do
                {
                    string tableName = (tableNames.Length > i) ? tableName = tableNames[i++] : (systemCreatedTableNameRoot + ++i);
                    DataTable dt = ds.Tables.Add(tableName);
                    dt.Load(rdr, LoadOption.OverwriteChanges);
                } while (!rdr.IsClosed);
            }
            return ds;
        }

        private static string FormatLogInformation(IDbConnection conn, QueryType qt, string storedProcedureNameOrSqlTextCommand, bool isStoredProcedure, List<DbParameterDefinition> parameters)
        {
            try 
            {
                StringBuilder sb = new StringBuilder();
                if (conn == null)
                {
                    sb.AppendFormatLine("conn is null");
                }
                else
                {
                    sb.AppendFormatLine("\tconn.ConnectionString: {0}", conn.ConnectionString);
                    sb.AppendFormatLine("\tconn.State: {0}", conn.State);
                    sb.AppendFormatLine("\tconn.Database: {0}", conn.Database); 
                }
                sb.AppendFormatLine("\tQueryType: {0}", qt);
                sb.AppendFormatLine("\tProcedureName: {0}", storedProcedureNameOrSqlTextCommand);
                sb.AppendFormatLine("\tIsStoredProcedure: {0}", isStoredProcedure);
                if (parameters == null)
                {
                    sb.AppendFormatLine("\tParameters is null"); 
                }
                else
                {
                    int idxParameter = 0;
                    sb.AppendFormat("\tParameters.Count: {0}", parameters.Count);
                    parameters.ForEach(param =>
                    {
                        idxParameter++;
                        sb.AppendFormatLine("\t\tParameters[{0}].ParameterName: {1}", idxParameter, param.ParameterName);
                        sb.AppendFormatLine("\t\tParameters[{0}].SqlType: {1}", idxParameter, param.SqlType);
                        sb.AppendFormatLine("\t\tParameters[{0}].Value: {1}", idxParameter, param.Value);
                    });
                }

                return sb.ToString();
            }
            catch (Exception ex)
            {
                return string.Format("No se pudo obtener información para el log. Conn: [{0}]; SP: {1}; Exception:{2}", conn, storedProcedureNameOrSqlTextCommand, ex);
            }
        }

        #endregion
    }
}

