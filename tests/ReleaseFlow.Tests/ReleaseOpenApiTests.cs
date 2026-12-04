using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;

namespace ReleaseFlow.Tests;

public sealed class ReleaseOpenApiTests
{
    [Fact]
    public async Task OpenApiDescribesReleaseOperations()
    {
        await using var host = await KestrelTestHost.StartAsync();
        using var response = await host.Client.GetAsync("/openapi/v1.json");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        var document = (await response.Content.ReadFromJsonAsync<JsonObject>())!;
        var paths = document["paths"]!.AsObject();
        // Path items also contain metadata such as parameters and servers.
        var httpMethods = new HashSet<string>(StringComparer.Ordinal)
        {
            "get", "put", "post", "delete", "options", "head", "patch", "trace", "query"
        };
        string[] expectedOperations =
        [
            "GET /releases/{id}",
            "POST /releases",
            "POST /releases/{id}/approve",
            "POST /releases/{id}/reject",
            "POST /releases/{id}/submit"
        ];
        var actualOperations = paths.SelectMany(path => path.Value!.AsObject()
            .Where(entry => httpMethods.Contains(entry.Key))
            .Select(entry => $"{entry.Key.ToUpperInvariant()} {path.Key}"));
        Assert.Equal(expectedOperations, actualOperations.Order(StringComparer.Ordinal));

        Check("/releases", "post", "CreateRelease", ["applicationName", "version"], "201", "400", "415");
        Check("/releases/{id}", "get", "GetRelease", [], "200", "400", "404");
        Check("/releases/{id}/submit", "post", "SubmitRelease", [], "200", "400", "404", "409");
        Check("/releases/{id}/approve", "post", "ApproveRelease", [], "200", "400", "404", "409");
        Check("/releases/{id}/reject", "post", "RejectRelease", ["reason"], "200", "400", "404", "409", "415");

        JsonNode Schema(JsonNode container, string mediaType)
        {
            var schema = container["content"]![mediaType]!["schema"]!;
            if (schema["$ref"] is not JsonValue reference)
                return schema;

            var path = reference.GetValue<string>();
            const string prefix = "#/components/schemas/";
            Assert.StartsWith(prefix, path);
            return document["components"]!["schemas"]![path[prefix.Length..]]!;
        }

        void Check(string path, string method, string name, string[] fields, string success, params string[] errors)
        {
            var operation = paths[path]![method]!;
            Assert.Equal(name, (string?)operation["operationId"]);
            if (path.Contains("{id}"))
            {
                var id = Assert.Single(operation["parameters"]!.AsArray())!;
                Assert.Equal("id", (string?)id["name"]);
                Assert.Equal("path", (string?)id["in"]);
                Assert.True((bool)id["required"]!);
                Assert.Equal("uuid", (string?)id["schema"]!["format"]);
            }

            if (fields.Length == 0)
                Assert.Null(operation["requestBody"]);
            else
            {
                var body = operation["requestBody"]!;
                Assert.True((bool)body["required"]!);
                var request = Schema(body, "application/json");
                AssertStrings(request["required"]!, fields);
                foreach (var field in fields)
                    Assert.Equal("string", (string?)request["properties"]![field]!["type"]);
            }

            var responses = operation["responses"]!.AsObject();
            Assert.Equal(errors.Append(success).Order(), responses.Select(pair => pair.Key).Order());
            var ok = responses[success]!;
            var release = Schema(ok, "application/json");
            AssertStrings(release["required"]!, "id", "applicationName", "version", "status", "rejectionReason");
            var properties = release["properties"]!;
            Assert.Equal("uuid", (string?)properties["id"]!["format"]);
            foreach (var field in new[] { "id", "applicationName", "version", "status" })
                Assert.Equal("string", (string?)properties[field]!["type"]);
            AssertStrings(properties["status"]!["enum"]!, "Draft", "PendingApproval", "Approved", "Rejected");
            AssertStrings(properties["rejectionReason"]!["type"]!, "string", "null");
            if (success == "201")
            {
                var location = ok["headers"]!["Location"]!;
                Assert.True((bool)location["required"]!);
                Assert.Equal("uri-reference", (string?)location["schema"]!["format"]);
            }

            foreach (var status in errors)
            {
                var error = responses[status]!;
                var code = status switch
                {
                    "400" => "validation_error",
                    "404" => "release_not_found",
                    "409" => "invalid_state",
                    "415" => "unsupported_media_type",
                    _ => throw new ArgumentOutOfRangeException(nameof(status))
                };
                Assert.Contains(code, (string)error["description"]!);
                var problem = Schema(error, "application/problem+json");
                AssertStrings(problem["required"]!, "type", "title", "status", "code");
                Assert.Equal("string", (string?)problem["properties"]!["code"]!["type"]);
                Assert.Equal("object", (string?)problem["properties"]!["errors"]!["type"]);
            }
        }
    }

    private static void AssertStrings(JsonNode array, params string[] expected) =>
        Assert.Equal(expected.Order(), array.AsArray().Select(value => value!.GetValue<string>()).Order());
}
