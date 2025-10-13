using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Result<T>
    {
        private Error error;
        private T result;

        public Result(T result, Error error)
        {
            this.error = error;
            this.result = result;
        }

        public bool isSuccess()
        {
            return error == null;
        }

        public Error getError()
        {
            return error;
        }

        public T getResult()
        {
            return result;
        }

    }
}
