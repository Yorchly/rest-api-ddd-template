using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.Mvc.ApiExplorer;

namespace Template.Presentation.Extensions;

public static class ServicesExtensions
{
    public static void AddOpenApiWithVersioning(this IServiceCollection services, IEnumerable<string> versions)
    {
        foreach(var version in versions)
        {
            services.AddOpenApi(version, options =>
            {
                options.AddDocumentTransformer((document, context, _) =>
                {
                    var descriptionProvider = 
                        context
                        .ApplicationServices
                        .GetRequiredService<IApiVersionDescriptionProvider>();
                    var versionDescription = 
                        descriptionProvider
                        .ApiVersionDescriptions
                        .FirstOrDefault(x => x.GroupName == version);
                    document.Info.Version = versionDescription?.ApiVersion.ToString();

                    return Task.CompletedTask;
                });

                options.AddOperationTransformer((operation, context, _) =>
                {
                    var apiDescription = context.Description;
                    operation.Deprecated = apiDescription.IsDeprecated();
                    return Task.CompletedTask;
                });
            });
        }
    }
}
