using Articles.Abstractions;
using Articles.Security;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Submission.API.Endpoints;

public static class SubmitArticleEndpoint
{
    public static void Map(this IEndpointRouteBuilder app)
    {
        app.MapPost("api/articles/{articleId:int}:submit", async ([FromRoute] int articleId, [FromBody] SubmitArticleCommand command, ISender sender) =>
        {
            var result = await sender.Send(command with { ArticleId = articleId });
            return Results.Ok(result);
        })
         .RequireRoleAuthorization(Role.CORAUT)
         .WithName("SubmitArticle")
         .WithTags("Articles")
         .Produces<IdResponse>(StatusCodes.Status200OK)
         .ProducesProblem(StatusCodes.Status401Unauthorized)
         .ProducesProblem(StatusCodes.Status404NotFound)
         .ProducesProblem(StatusCodes.Status400BadRequest);
    }
}
