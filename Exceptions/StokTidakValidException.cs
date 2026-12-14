using System;

namespace BoardGameLoungeHub.Exceptions
{
    public class StokTidakValidException : Exception
    {
        public StokTidakValidException(string message) : base(message) { }
    }
}