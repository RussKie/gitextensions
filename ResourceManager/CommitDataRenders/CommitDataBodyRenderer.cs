using System.Net;
using GitCommands;
using GitUIPluginInterfaces;

namespace ResourceManager.CommitDataRenders
{
    /// <summary>
    /// Provides the ability to render the body of a commit message.
    /// </summary>
    public interface ICommitDataBodyRenderer
    {
        /// <summary>
        /// Render the body of a commit message.
        /// </summary>
        string Render(CommitData commitData, bool showRevisionsAsLinks);
    }

    /// <summary>
    /// Renders the body of a commit message.
    /// </summary>
    internal sealed class CommitDataBodyRenderer : ICommitDataBodyRenderer
    {
        private readonly IServiceProvider _serviceProvider;

        public CommitDataBodyRenderer(IServiceProvider serviceProvider)
        {
            // NOTE: We can't inject ICurrentGitModuleProvider because it's a transient dependency.

            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// Render the body of a commit message.
        /// </summary>
        public string Render(CommitData? commitData, bool showRevisionsAsLinks)
        {
            if (commitData is null)
            {
                throw new ArgumentNullException(nameof(commitData));
            }

            string body = WebUtility.HtmlEncode((commitData.Body ?? "").Trim());

            if (showRevisionsAsLinks)
            {
                var gitModuleProvider = _serviceProvider.GetRequiredService<ICurrentGitModuleProvider>();
                var linkFactory = _serviceProvider.GetRequiredService<ILinkFactory>();
                body = GitRevision.Sha1HashShortRegex.Replace(body, match => ProcessHashCandidate(match.Value, gitModuleProvider, linkFactory));
            }

            return body;
        }

        private static string ProcessHashCandidate(string hash, ICurrentGitModuleProvider gitModuleProvider, ILinkFactory linkFactory)
        {
            IGitModule module = gitModuleProvider.Get();
            if (module is null)
            {
                return hash;
            }

            if (!module.TryResolvePartialCommitId(hash, out ObjectId? fullHash))
            {
                return hash;
            }

            return linkFactory.CreateCommitLink(fullHash, hash, preserveGuidInLinkText: true);
        }
    }
}
