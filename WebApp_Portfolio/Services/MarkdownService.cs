/*
 * MarkdownService.cs - Service for converting Markdown to HTML
 * 
 * Uses Markdig library with common extensions for a rich Markdown experience.
 * Features: tables, code syntax highlighting, task lists, auto-links, etc.
 */

using Markdig;

namespace WebApp_Portfolio.Services
{
    public class MarkdownService
    {
        private readonly MarkdownPipeline _pipeline;

        public MarkdownService()
        {
            // Configure Markdig with useful extensions
            _pipeline = new MarkdownPipelineBuilder()
                .UseAdvancedExtensions()  // Includes tables, task lists, extra emphasis, etc.
                .UseAutoLinks()           // Auto-convert URLs to links
                .UseEmojiAndSmiley()      // Support for :emoji: syntax
                .Build();
        }

        /// <summary>
        /// Converts Markdown content to HTML
        /// </summary>
        /// <param name="markdown">The Markdown content to convert</param>
        /// <returns>HTML string</returns>
        public string ConvertToHtml(string? markdown)
        {
            if (string.IsNullOrWhiteSpace(markdown))
                return string.Empty;

            return Markdown.ToHtml(markdown, _pipeline);
        }
    }
}
