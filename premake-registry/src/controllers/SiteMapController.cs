using Microsoft.AspNetCore.Mvc;
using premake.repositories.registry;
using premake.repositories.registry.objects;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace premake.controllers
{
    [ApiController]
    [Route("sitemap.xml")]
    public class SitemapController : ControllerBase
    {
        private const string SiteUrl = "https://premake-registry-ywxg.onrender.com";

        private readonly IndexRepositories _indexRepositories;

        public SitemapController(IndexRepositories indexRepositories)
        {
            _indexRepositories = indexRepositories;
        }

        [HttpGet]
        [Produces("application/xml")]
        public async Task<IActionResult> Get()
        {
            XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";

            XElement urlSet = new XElement(ns + "urlset");
            HashSet<string> addedUrls = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            int pageCount = _indexRepositories.GetPageCount();

            for (int page = 0; page < pageCount; page++)
            {
                IReadOnlyList<RegistryRepo> repos =
                    await _indexRepositories.GetSorted(page);

                foreach (RegistryRepo repo in repos)
                {
                    string url = $"{SiteUrl}/info/" +
                        $"{Uri.EscapeDataString(repo.UserName)}/" +
                        $"{Uri.EscapeDataString(repo.RepoName)}";

                    urlSet.Add(
                        new XElement(ns + "url",
                            new XElement(ns + "loc", url)
                        )
                    );
                }
            }

            XDocument sitemap = new XDocument(
                new XDeclaration("1.0", "UTF-8", null),
                urlSet
            );

            return Content(
                sitemap.ToString(SaveOptions.DisableFormatting),
                "application/xml",
                Encoding.UTF8
            );
        }
    }
}