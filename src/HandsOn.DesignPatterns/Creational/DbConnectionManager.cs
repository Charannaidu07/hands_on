using System;
using System.Collections.Generic;

namespace HandsOn.DesignPatterns.Creational
{
    /// <summary>
    /// Thread-safe Singleton managing a simulated database connection pool.
    /// Utilizes System.Lazy for double-check locking and deferred execution.
    /// </summary>
    public sealed class DbConnectionManager
    {
        private static readonly Lazy<DbConnectionManager> _instance = 
            new Lazy<DbConnectionManager>(() => new DbConnectionManager());

        private readonly List<string> _availableConnections;
        private readonly List<string> _inUseConnections;
        private readonly object _lock = new object();
        private const int MaxPoolSize = 5;

        // Private constructor prevents external instantiation
        private DbConnectionManager()
        {
            _availableConnections = new List<string>();
            _inUseConnections = new List<string>();

            // Initialize connection pool
            for (int i = 1; i <= MaxPoolSize; i++)
            {
                _availableConnections.Add($"DbConnection_SQLite_Pool_{i}");
            }
        }

        public static DbConnectionManager Instance => _instance.Value;

        /// <summary>
        /// Retrieves an available connection from the pool. Thread-safe.
        /// </summary>
        public string GetConnection()
        {
            lock (_lock)
            {
                if (_availableConnections.Count == 0)
                {
                    throw new InvalidOperationException("No database connections available in the pool. Maximum pool size reached.");
                }

                string connection = _availableConnections[0];
                _availableConnections.RemoveAt(0);
                _inUseConnections.Add(connection);
                return connection;
            }
        }

        /// <summary>
        /// Returns a connection to the pool. Thread-safe.
        /// </summary>
        public void ReleaseConnection(string connection)
        {
            lock (_lock)
            {
                if (_inUseConnections.Remove(connection))
                {
                    _availableConnections.Add(connection);
                }
                else
                {
                    throw new ArgumentException("The connection did not originate from this connection pool or was already released.", nameof(connection));
                }
            }
        }

        public int GetAvailableCount()
        {
            lock (_lock)
            {
                return _availableConnections.Count;
            }
        }

        public int GetInUseCount()
        {
            lock (_lock)
            {
                return _inUseConnections.Count;
            }
        }
    }
}
