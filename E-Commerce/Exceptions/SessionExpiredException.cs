using System;

namespace Portal.E_Commerce.Exceptions
{
    public class SessionExpiredException(string message) : Exception(message);
}