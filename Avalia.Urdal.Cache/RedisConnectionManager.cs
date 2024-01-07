using Avalia.Urdal.Cache.Interfaces;
using Microsoft.Extensions.Configuration;
using StackExchange.Redis;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.Cache
{
    //public class RedisConnectionManager
    //{
    //    private readonly string _redisConnectionString;
    //    private Lazy<ConnectionMultiplexer> _connectionMultiplexer;

    //    public RedisConnectionManager(IConfiguration configuration)
    //    {
    //        // Read Redis connection string from appsettings.json
    //        _redisConnectionString = configuration["Redis:ConnectionString"];

    //        // Initialize the Lazy instance
    //        _connectionMultiplexer = new Lazy<ConnectionMultiplexer>(InitializeConnectionMultiplexer);
    //    }

    //    private ConnectionMultiplexer InitializeConnectionMultiplexer()
    //    {
    //        try
    //        {
    //            var connection = ConnectionMultiplexer.Connect(_redisConnectionString);

    //            if (connection != null && connection.IsConnected)
    //            {
    //                //Console.WriteLine("Successfully connected to Redis.");
    //                return connection;
    //            }
    //            else
    //            {
    //                throw new InvalidOperationException("Connection to Redis is not established.");
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            // Log or handle the error accordingly
    //            throw new Exception($"Failed to establish a connection to Redis. Exception: {ex.Message}");
    //        }
    //    }

    //    public IDatabase GetDatabase()
    //    {
    //        //_connectionMultiplexer = ConnectionMultiplexer.Connect(_redisConnectionString);
    //        if (_connectionMultiplexer == null || _connectionMultiplexer.Value == null)
    //        {
    //            // Reinitialize the Lazy instance if it's null or not initialized
    //            _connectionMultiplexer = new Lazy<ConnectionMultiplexer>(InitializeConnectionMultiplexer);

    //            if (_connectionMultiplexer == null || _connectionMultiplexer.Value == null)
    //            {
    //                // Log or handle the error accordingly
    //                throw new InvalidOperationException("Redis connection is not initialized.");
    //            }
    //        }

    //        // var database = ConnectionMultiplexer.Connect(_redisConnectionString).GetDatabase();

    //        var database = _connectionMultiplexer.Value.GetDatabase();
    //        return database;
    //    }
    //}

    public class RedisConnectionManager : IRedisConnectionManager
    {
        private readonly IConfiguration _configuration;
        private readonly string _redisConnectionString;
        private volatile ConnectionMultiplexer _connectionMultiplexer;
        private readonly object _lock = new object();

        public RedisConnectionManager(IConfiguration configuration)
        {
            _configuration = configuration;
            _redisConnectionString = configuration["Redis:ConnectionString"];
        }

        private ConnectionMultiplexer InitializeConnectionMultiplexer()
        {
            try
            {
                var connection = ConnectionMultiplexer.Connect(_redisConnectionString);

                if (connection != null && connection.IsConnected)
                {
                    //Console.WriteLine("Successfully connected to Redis.");
                    return connection;
                }
                else
                {
                    throw new InvalidOperationException("Connection to Redis is not established.");
                }
            }
            catch (Exception ex)
            {
                // Log or handle the error accordingly
                throw new Exception($"Failed to establish a connection to Redis. Exception: {ex.Message}");
            }
        }

        public IDatabase GetDatabase()
        {
            if (_connectionMultiplexer == null || !_connectionMultiplexer.IsConnected)
            {
                lock (_lock)
                {
                    if (_connectionMultiplexer == null || !_connectionMultiplexer.IsConnected)
                    {
                        _connectionMultiplexer = InitializeConnectionMultiplexer();
                    }
                }
            }

            var database = _connectionMultiplexer.GetDatabase();
            return database;
        }

        public IServer GetServer()
        {
            if (_connectionMultiplexer == null || !_connectionMultiplexer.IsConnected)
            {
                lock (_lock)
                {
                    if (_connectionMultiplexer == null || !_connectionMultiplexer.IsConnected)
                    {
                        _connectionMultiplexer = InitializeConnectionMultiplexer();
                    }
                }
            }

            string host = _configuration["Redis:HostAndPort"];
            var server = _connectionMultiplexer.GetServer(host);
            return server;
        }
    }

}
