using HtmlAgilityPack;

namespace Akka.WordCounter2.App.Extensions
{
    internal static class HtmlDocumentExtensions
    {
        internal static IEnumerable<string> ExtractText(this HtmlDocument htmlDocument)
        {
            var root = htmlDocument.DocumentNode;
            foreach (var node in root.Descendants()
                         .Where(n => n.NodeType == HtmlNodeType.Text &&
                                     n.ParentNode.Name != "script" &&
                                     n.ParentNode.Name != "style"))
            {
                var text = node.InnerText.Trim();
                if (!string.IsNullOrEmpty(text)) yield return text;
            }
        }
    }
}
