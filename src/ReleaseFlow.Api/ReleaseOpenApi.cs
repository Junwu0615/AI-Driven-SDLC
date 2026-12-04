using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using ReleaseFlow.Domain;

namespace ReleaseFlow.Api;

internal static class ReleaseOpenApi
{
    public static void Configure(OpenApiOptions options)
    {
        options.AddSchemaTransformer((schema, context, _) =>
        {
            var type = context.JsonTypeInfo.Type;
            if (type == typeof(ReleaseEndpoints.CreateRequest))
                RequireStrings(schema, "applicationName", "version");
            else if (type == typeof(ReleaseEndpoints.RejectRequest))
                RequireStrings(schema, "reason");
            else if (type == typeof(ReleaseEndpoints.ReleaseResponse))
            {
                schema.Required = new HashSet<string>(schema.Properties!.Keys);
                var status = (OpenApiSchema)schema.Properties["status"];
                status.Enum = Enum.GetNames<ReleaseStatus>().Select(name => (JsonNode)JsonValue.Create(name)!).ToList();
                ((OpenApiSchema)schema.Properties["rejectionReason"]).Type = JsonSchemaType.String | JsonSchemaType.Null;
            }
            else if (type == typeof(ProblemDetails))
            {
                schema.Properties!["code"] = new OpenApiSchema { Type = JsonSchemaType.String };
                schema.Properties["errors"] = new OpenApiSchema
                {
                    Type = JsonSchemaType.Object,
                    AdditionalProperties = new OpenApiSchema
                    {
                        Type = JsonSchemaType.Array,
                        Items = new OpenApiSchema { Type = JsonSchemaType.String }
                    }
                };
                RequireStrings(schema, "type", "title", "code");
                schema.Required!.Add("status");
                ((OpenApiSchema)schema.Properties["status"]).Type = JsonSchemaType.Integer;
            }

            return Task.CompletedTask;
        });

        options.AddOperationTransformer((operation, _, _) =>
        {
            if (operation.Parameters?.FirstOrDefault(parameter => parameter.In == ParameterLocation.Path && parameter.Name == "id")
                is OpenApiParameter id)
            {
                id.Required = true;
                id.Schema = new OpenApiSchema { Type = JsonSchemaType.String, Format = "uuid" };
            }

            foreach (var (status, response) in operation.Responses!)
            {
                if (response is not OpenApiResponse description)
                    continue;

                description.Description = status switch
                {
                    "400" => "Invalid request (validation_error).",
                    "404" => "Release not found (release_not_found).",
                    "409" => "Invalid release state (invalid_state).",
                    "415" => "Unsupported media type (unsupported_media_type).",
                    _ => description.Description
                };

                if (status == "201")
                {
                    description.Headers = new Dictionary<string, IOpenApiHeader>
                    {
                        ["Location"] = new OpenApiHeader
                        {
                            Description = "Relative URI of the created release.",
                            Required = true,
                            Schema = new OpenApiSchema { Type = JsonSchemaType.String, Format = "uri-reference" }
                        }
                    };
                }
            }

            return Task.CompletedTask;
        });
    }

    internal static RouteHandlerBuilder DescribeJsonBody<T>(this RouteHandlerBuilder endpoint) =>
        endpoint.AddOpenApiOperationTransformer(async (operation, context, cancellationToken) =>
        {
            var schema = await context.GetOrCreateSchemaAsync(typeof(T), cancellationToken: cancellationToken);
            operation.RequestBody = new OpenApiRequestBody
            {
                Required = true,
                Content = new Dictionary<string, OpenApiMediaType>
                {
                    ["application/json"] = new() { Schema = schema }
                }
            };
        });

    private static void RequireStrings(OpenApiSchema schema, params string[] fields)
    {
        schema.Required ??= new HashSet<string>();
        foreach (var field in fields)
        {
            schema.Required.Add(field);
            ((OpenApiSchema)schema.Properties![field]).Type = JsonSchemaType.String;
        }
    }
}
