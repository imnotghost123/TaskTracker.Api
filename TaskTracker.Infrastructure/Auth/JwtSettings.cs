using System;
using System.Collections.Generic;
using System.Text;

namespace TaskTracker.Infrastructure.Auth
{
    public class JwtSettings
    {
        public string Issuer { get; set; } = "";
        public string Audience { get; set; } = "";
        public string Key { get; set; } = "";
        public int ExpiryMinutes { get; set; } = 60;
    }
}
