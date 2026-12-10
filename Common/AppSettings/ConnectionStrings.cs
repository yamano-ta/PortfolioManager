using System;
using System.Collections.Generic;
using System.Text;

namespace Common.AppSettings
{
    public class ConnectionStrings
    {
        public required string Server { get; init; }
        public required string Port { get; init; }
        public required string UserID { get; init; }
        public required string Password { get; init; }
        public required string Database { get; init; }
    }
}
