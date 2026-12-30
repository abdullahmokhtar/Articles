namespace Submission.API.Endpoints;

public static class EndpointRegistration
{
    public static IEndpointRouteBuilder MapAllEndpoints(this IEndpointRouteBuilder app)
    {
        ApproveArticleEndpoint.Map(app);
        AssignAuthorEndpoint.Map(app);
        CreateAndAssignAuthorEndpoint.Map(app);
        CreateArticleEndpoint.Map(app);
        SubmitArticleEndpoint.Map(app);
        UploadManuscriptFileEndpoint.Map(app);
        return app;
    }
}
