using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Error
    {
        public Error(string message, string target, Error innerError)
        {
            this._message = message;
            this._target = target;
            this._innerError = innerError;
        }

        public Error(string message, string target)
            : this(message, target, null)
        {

        }

        //private string _message;
        public string _message { get; private set; }

        private string _target;

        private Error _innerError;

    }
}
