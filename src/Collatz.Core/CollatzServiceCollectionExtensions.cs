using System.Numerics;
using Collatz.Core.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace Collatz.Core
{
    /// <summary>
    /// Extension methods to register Collatz sequence generators.
    /// </summary>
    public static class CollatzServiceCollectionExtensions
    {
        /// <summary>
        /// Registers all available Collatz sequence generators.
        /// </summary>
        public static IServiceCollection AddCollatz(this IServiceCollection services)
        {
            services.AddSingleton<ICollatzSequenceGenerator<ulong>, ULongCollatzSequenceGenerator>();
            services.AddSingleton<ICollatzSequenceGenerator<BigInteger>, BigIntegerCollatzSequenceGenerator>();
            return services;
        }

        /// <summary>
        /// Registers the ulong-based Collatz sequence generator.
        /// </summary>
        public static IServiceCollection AddULongCollatz(this IServiceCollection services)
        {
            services.AddSingleton<ICollatzSequenceGenerator<ulong>, ULongCollatzSequenceGenerator>();
            return services;
        }

        /// <summary>
        /// Registers the BigInteger-based Collatz sequence generator.
        /// </summary>
        public static IServiceCollection AddBigIntegerCollatz(this IServiceCollection services)
        {
            services.AddSingleton<ICollatzSequenceGenerator<BigInteger>, BigIntegerCollatzSequenceGenerator>();
            return services;
        }
    }
}
