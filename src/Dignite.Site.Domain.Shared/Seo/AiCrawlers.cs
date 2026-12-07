using System.Collections.Generic;

namespace Dignite.Site.Seo;

/// <summary>
/// The AI crawler product tokens <c>robots.txt</c> is generated for (总体设计 §5.6, GitHub issue #18).
/// <para>
/// Split into two classes because site owners routinely want opposite answers for them: "do not train on
/// my writing" and "do cite me in AI answers" are a coherent pair, and a single on/off switch cannot
/// express it. Each token gets its own <c>User-agent</c> group so the two decisions stay independent -
/// and so <c>Google-Extended</c>, a product token rather than a crawler, is answered without touching
/// Googlebot. Do not merge these into the <c>*</c> group.
/// </para>
/// <para>
/// <b>A token that also decides citation belongs to <see cref="Search"/>.</b> <c>Google-Extended</c> controls
/// both training of Google's foundation models and grounding in Google's generative AI products outside Search
/// (https://developers.google.com/crawling/docs/google-extended); there is no token for training alone yet.
/// Denying it under the training switch would cost every site its citations in Gemini by default, so it
/// follows the search switch.
/// </para>
/// </summary>
public static class AiCrawlers
{
    /// <summary>Crawlers that collect content to train models.</summary>
    public static IReadOnlyList<string> Training { get; } = new[]
    {
        "GPTBot",
        "ClaudeBot",
        "CCBot"
    };

    /// <summary>
    /// Crawlers that fetch content to answer a user's question and cite the source - the AI equivalent of
    /// a search index, and the reason blocking everything indiscriminately costs a site its visibility.
    /// </summary>
    public static IReadOnlyList<string> Search { get; } = new[]
    {
        "OAI-SearchBot",
        "PerplexityBot",
        "Claude-SearchBot",
        "Google-Extended"
    };
}
