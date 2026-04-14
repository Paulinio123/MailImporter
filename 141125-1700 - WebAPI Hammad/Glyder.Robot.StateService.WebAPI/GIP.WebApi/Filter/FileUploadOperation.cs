using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace GIP.WebApi.Filters
{
    public class FileUploadOperation : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            if (operation == null || context?.MethodInfo == null)
                return;

            // Detect file parameters on action method
            bool hasFileParam = context.MethodInfo.GetParameters()
                .Any(p =>
                    p.ParameterType == typeof(IFormFile) ||
                    typeof(IEnumerable<IFormFile>).IsAssignableFrom(p.ParameterType));

            if (!hasFileParam)
                return;

            // Ensure request body is defined for multipart/form-data file uploads
            operation.RequestBody = new OpenApiRequestBody
            {
                Content = new Dictionary<string, OpenApiMediaType>
                {
                    ["multipart/form-data"] = new OpenApiMediaType
                    {
                        Schema = new OpenApiSchema
                        {
                            Type = JsonSchemaType.Object,
                            Properties = new Dictionary<string, IOpenApiSchema>
                            {
                                ["file"] = new OpenApiSchema
                                {
                                    Type = JsonSchemaType.String,
                                    Format = "binary"
                                }
                            }
                        }
                    }
                }
            };
        }
    }
}
