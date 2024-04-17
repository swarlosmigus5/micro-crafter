// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ServiceCollection.cs" company="ApexAlgorithms">
//     Copyright (c) ApexAlgorithms. All rights reserved.
// </copyright>
// <summary>
// ServiceCollection
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MicroCrafter.Presentation.WebAPI.Configurations
{
    using Microsoft.Extensions.DependencyInjection;

    /// <summary>
    /// <see cref="ServiceCollection"/>
    /// </summary>
    public static class ServiceCollection
    {
        /// <summary>
        /// Registers the presentation services.
        /// </summary>
        /// <param name="services">The services.</param>
        public static void RegisterPresentationServices(this IServiceCollection services)
        {
            /// Method left empty intentionally
        }
    }
}