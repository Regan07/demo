using Hangfire.Common;
using Hangfire.Server;
using System;
using System.Linq;

namespace Avalia.Urdal.API.Filters
{
    public class PreventDuplicateHangfireExecutionAttribute : JobFilterAttribute, IServerFilter
    {
        public void OnPerforming(PerformingContext filterContext)
        {
            // Get the job's parameters
            var jobId = filterContext.BackgroundJob.Id;
            var jobArgs = filterContext.BackgroundJob.Job.Args.ToArray();

            // Generate a unique lock key based on the job's parameters
            var lockKey = GetLockKey(jobArgs);

            // Attempt to acquire a distributed lock with a timeout of 5 seconds
            var lockAcquired = false;
            using (var distributedLock = new DistributedLock(lockKey, TimeSpan.FromSeconds(5)))
            {
                lockAcquired = distributedLock.Acquire();
            }

            // If the lock was not acquired, prevent the job from executing
            if (!lockAcquired)
            {
                throw new InvalidOperationException("Similar job was executed within the last 5 seconds.");
            }
        }

        public void OnPerformed(PerformedContext filterContext)
        {
            // No action needed after job execution
        }

        private string GetLockKey(object[] jobArgs)
        {
            // Generate a unique lock key based on the job's parameters
            // You can use a hash function or serialize the parameters to create a unique key
            // For simplicity, let's assume the first parameter is used as the key
            var firstArg = jobArgs.Length > 0 ? jobArgs[0]?.ToString() : "default";
            return $"lock:{firstArg}";
        }
    }
}
