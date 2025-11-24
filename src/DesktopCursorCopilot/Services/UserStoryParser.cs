using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace DesktopCursorCopilot.Services;

public class UserStory
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public int Priority { get; set; }
    public int StoryNumber { get; set; }
}

public class UserStoryParser
{
    public List<UserStory> ParseUserStories(string filePath)
    {
        var stories = new List<UserStory>();

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"USER_STORIES.md not found at: {filePath}");
        }

        var content = File.ReadAllText(filePath);
        var lines = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

        int currentPriority = 0;
        UserStory? currentStory = null;
        var currentStoryLines = new List<string>();
        bool inStorySection = false;

        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i];

            // Detect priority sections
            if (line.StartsWith("## Priority "))
            {
                var priorityMatch = Regex.Match(line, @"Priority (\d+)");
                if (priorityMatch.Success)
                {
                    currentPriority = int.Parse(priorityMatch.Groups[1].Value);
                }
                continue;
            }

            // Detect user story header (e.g., "### US-015: Read and Parse User Stories ⚠️ Show Stopper")
            var storyMatch = Regex.Match(line, @"###\s+(US-\d+):\s+(.+?)(?:\s+[⚠️✅]|\s*$)");
            if (storyMatch.Success)
            {
                // Save previous story if exists
                if (currentStory != null && currentStoryLines.Count > 0)
                {
                    currentStory.Content = string.Join("\n", currentStoryLines);
                    stories.Add(currentStory);
                }

                // Start new story
                var storyId = storyMatch.Groups[1].Value;
                var storyNumberMatch = Regex.Match(storyId, @"US-(\d+)");
                var storyNumber = storyNumberMatch.Success ? int.Parse(storyNumberMatch.Groups[1].Value) : 0;

                var title = storyMatch.Groups[2].Value.Trim();
                var isCompleted = line.Contains("✅");

                currentStory = new UserStory
                {
                    Id = storyId,
                    Title = title,
                    Priority = currentPriority,
                    StoryNumber = storyNumber,
                    IsCompleted = isCompleted
                };

                currentStoryLines = new List<string> { line };
                inStorySection = true;
                continue;
            }

            // Check for completion marker in the line
            if (currentStory != null && line.Contains("✅ Completed"))
            {
                currentStory.IsCompleted = true;
            }

            // Collect story content until we hit a separator or next story
            if (inStorySection)
            {
                // Stop collecting if we hit a horizontal rule or next priority/header
                if (line.Trim() == "---" || 
                    line.StartsWith("## ") || 
                    (i + 1 < lines.Length && lines[i + 1].StartsWith("### US-")))
                {
                    // Save current story
                    if (currentStory != null && currentStoryLines.Count > 0)
                    {
                        currentStory.Content = string.Join("\n", currentStoryLines);
                        stories.Add(currentStory);
                        currentStory = null;
                        currentStoryLines = new List<string>();
                        inStorySection = false;
                    }

                    // If this is a separator, continue; if it's a new section, we'll handle it next iteration
                    if (line.Trim() == "---")
                    {
                        continue;
                    }
                }

                if (currentStory != null)
                {
                    currentStoryLines.Add(line);
                }
            }
        }

        // Add last story if exists
        if (currentStory != null && currentStoryLines.Count > 0)
        {
            currentStory.Content = string.Join("\n", currentStoryLines);
            stories.Add(currentStory);
        }

        return stories.OrderBy(s => s.Priority).ThenBy(s => s.StoryNumber).ToList();
    }

    public string FindUserStoriesFile(string? projectRoot = null)
    {
        // Try multiple locations
        var searchPaths = new List<string>();

        if (!string.IsNullOrEmpty(projectRoot))
        {
            searchPaths.Add(Path.Combine(projectRoot, "USER_STORIES.md"));
        }

        // Check current directory
        searchPaths.Add(Path.Combine(Directory.GetCurrentDirectory(), "USER_STORIES.md"));

        // Check solution root (go up from executable location)
        var assemblyDir = Path.GetDirectoryName(typeof(UserStoryParser).Assembly.Location);
        if (!string.IsNullOrEmpty(assemblyDir))
        {
            var dir = Directory.GetParent(assemblyDir);
            for (int i = 0; i < 5 && dir != null; i++)
            {
                searchPaths.Add(Path.Combine(dir.FullName, "USER_STORIES.md"));
                dir = dir.Parent;
            }
        }

        // Check application executable directory
        var exeDir = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
        if (!string.IsNullOrEmpty(exeDir))
        {
            var dir = Directory.GetParent(exeDir);
            for (int i = 0; i < 5 && dir != null; i++)
            {
                searchPaths.Add(Path.Combine(dir.FullName, "USER_STORIES.md"));
                dir = dir.Parent;
            }
        }

        // Return first existing file
        foreach (var path in searchPaths)
        {
            if (File.Exists(path))
            {
                return path;
            }
        }

        throw new FileNotFoundException("Could not find USER_STORIES.md in any expected location");
    }
}

