using System;
using System.Linq;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Laboratories.Management.System.OpenApi
{
    public class RemoveIdFromPostRequestBodyFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            if (!string.Equals(context.ApiDescription.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (operation.RequestBody == null)
            {
                return;
            }

            foreach (var mediaType in operation.RequestBody.Content.Values)
            {
                RemoveIdFromSchema(mediaType.Schema, context);
            }
        }

        private static void RemoveIdFromSchema(OpenApiSchema? schema, OperationFilterContext context)
        {
            if (schema == null)
            {
                return;
            }

            if (schema.Reference != null && !string.IsNullOrWhiteSpace(schema.Reference.Id) &&
                context.SchemaRepository.Schemas.TryGetValue(schema.Reference.Id, out var referencedSchema))
            {
                schema = referencedSchema;
            }

            var idPropertyKey = schema.Properties.Keys
                .FirstOrDefault(key => string.Equals(key, "id", StringComparison.OrdinalIgnoreCase));

            if (idPropertyKey != null)
            {
                schema.Properties.Remove(idPropertyKey);
            }

            var requiredId = schema.Required
                .FirstOrDefault(required => string.Equals(required, "id", StringComparison.OrdinalIgnoreCase));

            if (requiredId != null)
            {
                schema.Required.Remove(requiredId);
            }
        }
    }
}
