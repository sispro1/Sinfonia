using System;
using System.Collections.Generic;
using System.Linq;

namespace Repositorio.Extensions.DatabaseExtensions
{
    public class DbOptions
    {
        internal int? _CommandTimeout = null;
        internal int _TotalExecutionsOnCommandTimeout = 1;

        public DbOptions WithCommandTimeout(int commandTimeout)
        {
            if (commandTimeout < 0)
                throw new Exception("El CommandTimeout no puede tener valores negativos.");
            _CommandTimeout = commandTimeout;
            return this;
        }

        public DbOptions WithMediumCommandTimeout()
        {
            _CommandTimeout = 60;
            return this;
        }

        public DbOptions WithLargeCommandTimeout()
        {
            _CommandTimeout = 300;
            return this;
        }

        public DbOptions WithRetriesOnCommandTimeout(int numberOfAdditionalTriesOnCommandTimeout)
        {
            if (numberOfAdditionalTriesOnCommandTimeout < 0)
                throw new Exception("El Número de reintentos ante un timeout de ejecución no puede tener valores negativos.");
            _TotalExecutionsOnCommandTimeout = numberOfAdditionalTriesOnCommandTimeout + 1;
            return this;
        }

        public static DbOptions Build()
        {
            return new DbOptions(); 
        }
    }
}
