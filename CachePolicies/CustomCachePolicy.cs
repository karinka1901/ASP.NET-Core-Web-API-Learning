//using Microsoft.AspNetCore.OutputCaching;
//using Microsoft.Extensions.Primitives;

//namespace HotelListing.Api.CachePolicies
//{
//    internal sealed class CustomCachePolicy: IOutputCachePolicy
//    {
//        public static readonly CustomCachePolicy Instance = new();

//        private CustomCachePolicy()
//        {
//        }

//        /// <inheritdoc />
//        ValueTask IOutputCachePolicy.CacheRequestAsync(OutputCacheContext context, CancellationToken cancellationToken)
//        {
//            var attemptOutputCaching = AttemptOutputCaching(context);
//            context.EnableOutputCaching = true;
//            context.AllowCacheLookup = attemptOutputCaching;
//            context.AllowCacheStorage = attemptOutputCaching;
//            context.AllowLocking = true;
//            // Snapshot for ServeResponseAsync, which must only block users authenticated after this point (e.g. auth middleware after output caching).
//            context.IsAuthenticatedOnRequest = SecurityHelper.IsAuthenticated(context.HttpContext.User);

//            // Vary by any query by default
//            context.CacheVaryByRules.QueryKeys = "*";

//            return ValueTask.CompletedTask;
//        }

//        /// <inheritdoc />
//        ValueTask IOutputCachePolicy.ServeFromCacheAsync(OutputCacheContext context, CancellationToken cancellationToken)
//        {
//            return ValueTask.CompletedTask;
//        }

//        /// <inheritdoc />
//        ValueTask IOutputCachePolicy.ServeResponseAsync(OutputCacheContext context, CancellationToken cancellationToken)
//        {
//            var response = context.HttpContext.Response;

//            // Verify existence of cookie headers
//            if (!StringValues.IsNullOrEmpty(response.Headers.SetCookie))
//            {
//                context.AllowCacheStorage = false;
//                return ValueTask.CompletedTask;
//            }

//            // Users already authenticated on request were handled in CacheRequestAsync and may have been explicitly allowed by later policies.
//            if (!context.IsAuthenticatedOnRequest && SecurityHelper.IsAuthenticated(context.HttpContext.User))
//            {
//                context.AllowCacheStorage = false;
//                return ValueTask.CompletedTask;
//            }

//            // Check response code
//            if (response.StatusCode != StatusCodes.Status200OK)
//            {
//                context.AllowCacheStorage = false;
//                return ValueTask.CompletedTask;
//            }

//            return ValueTask.CompletedTask;
//        }

//        private static bool AttemptOutputCaching(OutputCacheContext context)
//        {
//            // Check if the current request fulfills the requirements to be cached

//            var request = context.HttpContext.Request;

//            // Verify the method
//            if (!HttpMethods.IsGet(request.Method) && !HttpMethods.IsHead(request.Method))
//            {
//                return false;
//            }

//            // Verify existence of authorization headers
//            if (!StringValues.IsNullOrEmpty(request.Headers.Authorization) || SecurityHelper.IsAuthenticated(request.HttpContext.User))
//            {
//                return false;
//            }

//            return true;
//        }
//    }
//}
