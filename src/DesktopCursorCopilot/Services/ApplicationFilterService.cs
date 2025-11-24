using System;

using System.Linq;

using DesktopCursorCopilot.Domain;



namespace DesktopCursorCopilot.Services;



public class ApplicationFilterService

{

    private readonly WindowCaptureService _windowCaptureService;

    private readonly SettingsService _settingsService;



    public ApplicationFilterService(WindowCaptureService windowCaptureService, SettingsService settingsService)

    {

        _windowCaptureService = windowCaptureService ?? throw new ArgumentNullException(nameof(windowCaptureService));

        _settingsService = settingsService ?? throw new ArgumentNullException(nameof(settingsService));

    }



    public FilterResult CheckApplication()

    {

        try

        {

            var settings = _settingsService.GetSettings();

            var windowInfo = _windowCaptureService.GetActiveWindowInfo();

            var processName = windowInfo.ProcessName.ToLowerInvariant();

            var windowTitle = windowInfo.Title.ToLowerInvariant();



            // Check blocklist first

            if (settings.BlockedApplications.Any())

            {

                var isBlocked = settings.BlockedApplications.Any(app =>

                    processName.Contains(app.ToLowerInvariant()) ||

                    windowTitle.Contains(app.ToLowerInvariant())

                );



                if (isBlocked)

                {

                    return new FilterResult

                    {

                        IsAllowed = false,

                        Reason = $"Application '{windowInfo.ProcessName}' is in the blocklist.",

                        WindowInfo = windowInfo

                    };

                }

            }



            // Check allowlist if it exists

            if (settings.AllowedApplications.Any())

            {

                var isAllowed = settings.AllowedApplications.Any(app =>

                    processName.Contains(app.ToLowerInvariant()) ||

                    windowTitle.Contains(app.ToLowerInvariant())

                );



                if (!isAllowed)

                {

                    return new FilterResult

                    {

                        IsAllowed = false,

                        Reason = $"Application '{windowInfo.ProcessName}' is not in the allowlist.",

                        WindowInfo = windowInfo

                    };

                }

            }



            return new FilterResult

            {

                IsAllowed = true,

                WindowInfo = windowInfo

            };

        }

        catch (Exception ex)

        {

            return new FilterResult

            {

                IsAllowed = false,

                Reason = $"Error checking application: {ex.Message}"

            };

        }

    }

}



public class FilterResult

{

    public bool IsAllowed { get; set; }

    public string? Reason { get; set; }

    public WindowInfo? WindowInfo { get; set; }

}

