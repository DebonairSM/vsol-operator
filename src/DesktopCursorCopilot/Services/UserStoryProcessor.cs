using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesktopCursorCopilot.Services;

public class UserStoryProcessor
{
    private readonly UserStoryParser _parser;
    private readonly UserStoryPasteService _pasteService;
    private readonly LoggingService? _loggingService;

    private CancellationTokenSource? _cancellationTokenSource;
    private bool _isProcessing = false;

    public bool IsProcessing => _isProcessing;

    public event EventHandler<string>? StoryProcessed;
    public event EventHandler<int>? ProgressUpdated;
    public event EventHandler? ProcessingCompleted;
    public event EventHandler<string>? ProcessingError;

    public UserStoryProcessor(
        UserStoryParser parser,
        UserStoryPasteService pasteService,
        LoggingService? loggingService = null)
    {
        _parser = parser ?? throw new ArgumentNullException(nameof(parser));
        _pasteService = pasteService ?? throw new ArgumentNullException(nameof(pasteService));
        _loggingService = loggingService;
    }

    public async Task ProcessAllStoriesAsync(int delayBetweenStoriesMs = 3000)
    {
        if (_isProcessing)
        {
            _loggingService?.LogWarning("Processing already in progress");
            return;
        }

        _isProcessing = true;
        _cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = _cancellationTokenSource.Token;

        try
        {
            // Find and parse user stories
            string filePath;
            try
            {
                filePath = _parser.FindUserStoriesFile();
                _loggingService?.LogInfo($"Found USER_STORIES.md at: {filePath}");
            }
            catch (Exception ex)
            {
                var errorMsg = $"Could not find USER_STORIES.md: {ex.Message}";
                _loggingService?.LogError(errorMsg);
                ProcessingError?.Invoke(this, errorMsg);
                _isProcessing = false;
                return;
            }

            List<UserStory> allStories;
            try
            {
                allStories = _parser.ParseUserStories(filePath);
                _loggingService?.LogInfo($"Parsed {allStories.Count} user stories");
            }
            catch (Exception ex)
            {
                var errorMsg = $"Failed to parse USER_STORIES.md: {ex.Message}";
                _loggingService?.LogError(errorMsg);
                ProcessingError?.Invoke(this, errorMsg);
                _isProcessing = false;
                return;
            }

            // Filter out completed stories
            var incompleteStories = allStories.Where(s => !s.IsCompleted).ToList();

            if (incompleteStories.Count == 0)
            {
                _loggingService?.LogInfo("All user stories are already completed");
                ProcessingCompleted?.Invoke(this, EventArgs.Empty);
                _isProcessing = false;
                return;
            }

            _loggingService?.LogInfo($"Found {incompleteStories.Count} incomplete stories to process");

            // Check if Cursor is available
            if (!_pasteService.IsCursorAvailable())
            {
                var errorMsg = "Cursor is not running. Please start Cursor before processing user stories.";
                _loggingService?.LogError(errorMsg);
                ProcessingError?.Invoke(this, errorMsg);
                _isProcessing = false;
                return;
            }

            // Process stories sequentially
            int processedCount = 0;
            int totalCount = incompleteStories.Count;

            foreach (var story in incompleteStories)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    _loggingService?.LogInfo("Processing cancelled by user");
                    break;
                }

                try
                {
                    _loggingService?.LogInfo($"Processing {story.Id}: {story.Title}");

                    // Format story as prompt
                    var prompt = FormatStoryAsPrompt(story);

                    // Paste to Cursor
                    bool success = await _pasteService.PasteToCursorAsync(prompt);

                    if (success)
                    {
                        processedCount++;
                        StoryProcessed?.Invoke(this, story.Id);
                        ProgressUpdated?.Invoke(this, processedCount * 100 / totalCount);

                        _loggingService?.LogInfo($"Successfully processed {story.Id} ({processedCount}/{totalCount})");

                        // Wait before next story (unless cancelled or last story)
                        if (processedCount < totalCount && !cancellationToken.IsCancellationRequested)
                        {
                            await Task.Delay(delayBetweenStoriesMs, cancellationToken);
                        }
                    }
                    else
                    {
                        var errorMsg = $"Failed to paste {story.Id} to Cursor";
                        _loggingService?.LogError(errorMsg);
                        ProcessingError?.Invoke(this, errorMsg);
                        // Continue with next story despite error
                    }
                }
                catch (OperationCanceledException)
                {
                    _loggingService?.LogInfo("Processing cancelled");
                    break;
                }
                catch (Exception ex)
                {
                    var errorMsg = $"Error processing {story.Id}: {ex.Message}";
                    _loggingService?.LogError(errorMsg, ex);
                    ProcessingError?.Invoke(this, errorMsg);
                    // Continue with next story despite error
                }
            }

            _loggingService?.LogInfo($"Processing completed. Processed {processedCount}/{totalCount} stories");
            ProcessingCompleted?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            var errorMsg = $"Unexpected error during processing: {ex.Message}";
            _loggingService?.LogError(errorMsg, ex);
            ProcessingError?.Invoke(this, errorMsg);
        }
        finally
        {
            _isProcessing = false;
        }
    }

    public void Cancel()
    {
        if (_isProcessing && _cancellationTokenSource != null)
        {
            _cancellationTokenSource.Cancel();
            _loggingService?.LogInfo("Processing cancellation requested");
        }
    }

    private string FormatStoryAsPrompt(UserStory story)
    {
        // Format the story content as a prompt for Cursor/AI
        var prompt = new System.Text.StringBuilder();
        
        prompt.AppendLine($"Implement this user story:\n");
        prompt.AppendLine(story.Content);

        return prompt.ToString();
    }
}

