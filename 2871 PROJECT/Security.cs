//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Security.Cryptography;
//using System.Text;
//using System.Threading.Tasks;

//namespace _2871PROJECT
//{
//    public enum UserRole { Viewer, Editor, Admin }

//    [Flags]
//    public enum InventoryPermission
//    {
//        View = 1,
//        Add = 2,
//        Update = 4,
//        Remove = 8
//    }

//    public sealed class UserCredential
//    {
//        public string Username { get; set; } = default!;
//        public string PasswordHash { get; set; } = default!; // SHA256 hash of password
//        [JsonConverter(typeof(JsonStringEnumConverter))]
//        public UserRole Role { get; set; }
//    }

//    public sealed class AuthResult
//    {
//        public bool Success { get; }
//        public string? Message { get; }
//        public UserRole Role { get; }

//        private AuthResult(bool success, UserRole role, string? message)
//        {
//            Success = success;
//            Role = role;
//            Message = message;
//        }

//        public static AuthResult Fail(string message) => new(false, UserRole.Viewer, message);
//        public static AuthResult Ok(UserRole role) => new(true, role, null);
//    }

//    public sealed class FileCredentialProvider : ICredentialProvider
//    {
//        private readonly string _credFilePath;
//        private readonly JsonSerializerOptions _options = new()
//        {
//            PropertyNameCaseInsensitive = true,
//            Converters = { new JsonStringEnumConverter() }
//        };

//        public FileCredentialProvider(string credFilePath)
//        {
//            _credFilePath = credFilePath;
//        }

//        public List<UserCredential> Load()
//        {
//            if (!File.Exists(_credFilePath)) return new();
//            var json = File.ReadAllText(_credFilePath);
//            try
//            {
//                var creds = JsonSerializer.Deserialize<List<UserCredential>>(json, _options);
//                return creds ?? new();
//            }
//            catch (JsonException ex)
//            {
//                throw new FormatException("Credentials file is not valid JSON.", ex);
//            }
//        }
//    }

//    public sealed class AuthorizationService : IAuthorizationService
//    {
//        private readonly List<UserCredential> _creds;
//        private readonly Dictionary<UserRole, InventoryPermission> _rolePermissions = new()
//        {
//            [UserRole.Viewer] = InventoryPermission.View,
//            [UserRole.Editor] = InventoryPermission.View | InventoryPermission.Add | InventoryPermission.Update,
//            [UserRole.Admin] = InventoryPermission.View | InventoryPermission.Add | InventoryPermission.Update | InventoryPermission.Remove
//        };

//        public AuthorizationService(ICredentialProvider provider)
//        {
//            _creds = provider.Load();
//        }

//        public AuthResult Authenticate(string username, string password)
//        {
//            var user = _creds.FirstOrDefault(c => string.Equals(c.Username, username, StringComparison.OrdinalIgnoreCase));
//            if (user is null) return AuthResult.Fail("User not found.");

//            var hash = HashPassword(password);
//            if (!string.Equals(hash, user.PasswordHash, StringComparison.Ordinal))
//                return AuthResult.Fail("Invalid credentials.");

//            return AuthResult.Ok(user.Role);
//        }

//        public bool Authorize(UserRole role, InventoryPermission permission)
//        {
//            return _rolePermissions.TryGetValue(role, out var allowed) && allowed.HasFlag(permission);
//        }

//        public static string HashPassword(string password)
//        {
//            using var sha = SHA256.Create();
//            var bytes = System.Text.Encoding.UTF8.GetBytes(password);
//            var hash = sha.ComputeHash(bytes);
//            return Convert.ToHexString(hash);
//        }
//    }
//}
