using EsdiacApp.Server.Domain.Entities;
using EsdiacApp.Server.Domain.Interfaces;
using System.Security.Cryptography;

namespace EsdiacApp.Server.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly List<User> _users = new();
        private readonly object _lock = new object();

        public UserRepository()
        {
            InitializeSeedData();
        }

        private void InitializeSeedData()
        {
            lock (_lock)
            {
                if (!_users.Any())
                {
                    var testUser = new User
                    {
                        Email = "test@example.com",
                        FirstName = "John",
                        LastName = "Doe",
                        CreatedAt = DateTime.UtcNow,
                        Role = "User"
                    };

                    CreatePasswordHash("password123", out byte[] passwordHash, out byte[] passwordSalt);
                    testUser.PasswordHash = passwordHash;
                    testUser.PasswordSalt = passwordSalt;

                    _users.Add(testUser);

                    Console.WriteLine($"Seed user created: {testUser.Email}");
                    Console.WriteLine($"Total users in memory: {_users.Count}");
                }
            }
        }
        private static void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using var hmac = new HMACSHA256();
            passwordSalt = hmac.Key;
            passwordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
        }

        public Task<User?> GetByIdAsync(Guid id)
        {
            lock (_lock)
            {
                var user = _users.FirstOrDefault(u => u.Id == id);
                return Task.FromResult(user);
            }
        }

        public Task<User?> GetByEmailAsync(string email)
        {
            var normalizedEmail = email.ToLowerInvariant();
            lock (_lock)
            {
                var user = _users.FirstOrDefault(u => u.Email.ToLowerInvariant() == normalizedEmail);
                return Task.FromResult(user);
            }
        }

        public Task<IEnumerable<User>> GetAllAsync()
        {
            lock (_lock)
            {
                return Task.FromResult(_users.AsEnumerable());
            }
        }

        public Task AddAsync(User user)
        {
            lock (_lock)
            {
                if (_users.Any(u => u.Email.ToLowerInvariant() == user.Email.ToLowerInvariant()))
                {
                    throw new InvalidOperationException("User with this email already exists.");
                }
                _users.Add(user);
                return Task.CompletedTask;
            }
        }

        public Task UpdateAsync(User user)
        {
            lock (_lock)
            {
                var existingUser = _users.FirstOrDefault(u => u.Id == user.Id);
                if (existingUser == null)
                {
                    throw new KeyNotFoundException("User not found.");
                }

                // Update only the fields that should be updated
                var index = _users.IndexOf(existingUser);
                _users[index] = user;
                return Task.CompletedTask;
            }
        }

        public Task DeleteAsync(Guid id)
        {
            lock (_lock)
            {
                var user = _users.FirstOrDefault(u => u.Id == id);
                if (user != null)
                {
                    _users.Remove(user);
                }
                return Task.CompletedTask;
            }
        }

        public Task<bool> ExistsAsync(string email)
        {
            var normalizedEmail = email.ToLowerInvariant();
            lock (_lock)
            {
                return Task.FromResult(_users.Any(u => u.Email.ToLowerInvariant() == normalizedEmail));
            }
        }
    }
}
