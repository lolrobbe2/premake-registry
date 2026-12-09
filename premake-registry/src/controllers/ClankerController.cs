using Microsoft.AspNetCore.Mvc;

namespace premake.controllers
{
    [ApiController]
    public class ClankerController : ControllerBase
    {
        private const string SiteUrl =
            "https://premake-registry-ywxg.onrender.com";

        [HttpGet("/robots.txt")]
        [Produces("text/plain")]
        public ContentResult Robots()
        {
            string content = $"""
                User-agent: *
                Allow: /

                Sitemap: {SiteUrl}/sitemap.xml
                """;

            return Content(content, "text/plain; charset=utf-8");
        }

        [HttpGet("/llms.txt")]
        [Produces("text/plain")]
        public ContentResult LlmInfo()
        {
            string content = """
    # Premake Registry

    A public registry for Premake modules and compatible libraries.

    ## Search API

    Endpoint:
    GET /api/UserRepositories/search

    Response:
    JSON array of repository objects.

    Parameters:
    - type: UserName, RepoName, Tag, or Recent
    - value: Search value (not needed for Recent)
    - page: Zero-based page number (10 results per page)

    ## Search Types

    - UserName: Searches registered repositories and the Premake common index.
    - RepoName: Searches registered repositories and the Premake common index.
    - Tag: Searches registered repositories only.
    - Recent: Returns recently registered repositories only.

    ## Examples

    Search by username:
    /api/UserRepositories/search?type=UserName&value=john&page=0

    Search by repository name:
    /api/UserRepositories/search?type=RepoName&value=premake-cpp&page=0

    Search by tag:
    /api/UserRepositories/search?type=Tag&value=graphics&page=0

    Get recent repositories:
    /api/UserRepositories/search?type=Recent&page=0

    ## Repository pages

    Individual repository pages use:
    /info/{owner}/{repoName}

    ## Sitemap

    /sitemap.xml
    """;

            return Content(content, "text/plain; charset=utf-8");
        }
        [HttpGet("/googled68c89a4afaab9ef.html")]
        [Produces("text/plain")]
        public ContentResult GoogleVerification()
        {
            return Content(
                "google-site-verification: googled68c89a4afaab9ef.html",
                "text/plain"
            );
        }
    }
}