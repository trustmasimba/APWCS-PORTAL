using System;

namespace Portal.E_Commerce.Exceptions { 

    public class NullResponseReturnedException : Exception
    {
        public NullResponseReturnedException(string message) : base(message)
        { }
    } 
}