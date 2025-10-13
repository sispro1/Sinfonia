using System;
using System.Data;

namespace Repositorio.Extensions.DatabaseExtensions
{
    public class DbParameterDefinition
    {
        public DbType SqlType { get; set; }
        public SqlDbType SSqlType { get; set; }
        public string ParameterName { get; set; }
        public object Value { get; set; }
        public ParameterDirection ParameterDirection { get; set; }

        public byte? Precision { get; set; }
        public byte? Scale { get; set; }

        public DbParameterDefinition(DbType sqlType, string parameterName, object value)
        {
            this.SqlType = sqlType;
            this.ParameterName = parameterName;
            this.Value = value;
            this.ParameterDirection = ParameterDirection.Input;
            this.Precision = null;
            this.Scale = null;
        }
        public DbParameterDefinition(SqlDbType sqlType, string parameterName, object value)
        {
            this.SSqlType = sqlType;
            this.ParameterName = parameterName;
            this.Value = value;
            this.ParameterDirection = ParameterDirection.Input;
            this.Precision = null;
            this.Scale = null;
        }

        public DbParameterDefinition(DbType sqlType, string parameterName, object value, ParameterDirection parameterDirection)
        {
            this.SqlType = sqlType;
            this.ParameterName = parameterName;
            this.Value = value;
            this.ParameterDirection = parameterDirection;
            this.Precision = null;
            this.Scale = null;
        }

        public DbParameterDefinition(DbType sqlType, string parameterName, object value, byte precision, byte scale)
        {
            this.SqlType = sqlType;
            this.ParameterName = parameterName;
            this.Value = value;
            this.ParameterDirection = ParameterDirection.Input;
            this.Precision = precision;
            this.Scale = scale;
        }

        public DbParameterDefinition(DbType sqlType, string parameterName, object value, ParameterDirection parameterDirection, byte precision, byte scale)
        {
            this.SqlType = sqlType;
            this.ParameterName = parameterName;
            this.Value = value;
            this.ParameterDirection = parameterDirection;
            this.Precision = precision;
            this.Scale = scale;
        }

        internal void AddToCommand(IDbCommand command)
        {
            IDbDataParameter tempParameter = command.CreateParameter();
            tempParameter.ParameterName = this.ParameterName;
            tempParameter.DbType = this.SqlType;
            tempParameter.Value = (this.Value == null ? (object)DBNull.Value : this.Value);
            tempParameter.Direction = this.ParameterDirection;
            if (Precision.HasValue)
            {
                tempParameter.Precision = Precision.Value;
            }
            if (Scale.HasValue)
            {
                tempParameter.Scale = Scale.Value;
            }
            command.Parameters.Add(tempParameter);
        }
    }
}
