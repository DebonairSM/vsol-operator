# User Stories for Desktop Cursor Copilot

## Priority 1: Core Enhancements

### US-001: Custom Hotkey Configuration ✅ Completed
**As a** user  
**I want to** configure custom hotkey combinations for triggering captures  
**So that** I can use shortcuts that don't conflict with other applications

**Acceptance Criteria:**
- Settings dialog includes a "Hotkey" tab or section
- User can select modifier keys (Ctrl, Alt, Shift, Win) and a key
- Hotkey can be tested for conflicts before saving
- Changes take effect immediately without restart
- Default hotkey (Ctrl+Shift+Space) is preserved if no custom hotkey is set
- Hotkey is validated to prevent invalid combinations

**Technical Notes:**
- Extend `HotkeyService` to accept configurable modifiers and key
- Store hotkey configuration in `AppSettings`
- Provide UI for key selection in `SettingsForm`

---

### US-002: Custom Application Icon ✅ Completed
**As a** user  
**I want to** see a custom application icon in the system tray  
**So that** I can easily identify the application among other tray icons

**Acceptance Criteria:**
- Application has a custom .ico file instead of generic system icon
- Icon is distinct and recognizable
- Icon appears correctly in system tray at different DPI settings
- Icon is bundled with the application executable

**Technical Notes:**
- Create or acquire a custom icon file
- Update `DesktopCursorCopilot.csproj` to include `<ApplicationIcon>`
- Update `TrayAppContext` to use custom icon resource

---

### US-003: Additional Prompt Styles ✅ Completed
**As a** developer  
**I want to** have more specialized prompt styles available  
**So that** I can generate prompts for specific tasks like debugging or code review

**Acceptance Criteria:**
- Add "Explain Error" prompt style for debugging scenarios
- Add "Code Review" prompt style for reviewing code quality
- Add "Optimize Performance" prompt style for performance improvements
- New prompt styles appear in the tray menu and settings
- Each prompt style has appropriate system and user prompts

**Technical Notes:**
- Extend `PromptStyle` enum with new styles
- Add corresponding prompts in `CursorPromptGenerator`
- Update UI menus to include new styles

---

### US-015: Read and Parse User Stories ⚠️ Show Stopper
**As a** user  
**I want to** have the program read and parse USER_STORIES.md  
**So that** it can identify which user stories need to be processed

**Acceptance Criteria:**
- Program reads USER_STORIES.md from the project root
- Program parses the markdown structure to extract individual user stories
- Program identifies user stories by their US-XXX identifier
- Program extracts the full content of each user story (title, description, acceptance criteria, technical notes)
- Program identifies which stories are completed (marked with ✅) and which are pending
- Program handles parsing errors gracefully with clear error messages
- Program can handle malformed or missing USER_STORIES.md file

**Technical Notes:**
- Create `UserStoryParser` service to handle markdown parsing
- Parse markdown structure to extract user story sections
- Store parsed stories in memory with their status and content
- Validate markdown structure before parsing

---

### US-016: Paste Prompts to Cursor Window ⚠️ Show Stopper
**As a** user  
**I want to** have the program paste each user story as a prompt into the Cursor window  
**So that** Cursor/AI can process and implement each story automatically

**Acceptance Criteria:**
- Program locates the active Cursor window
- Program formats each user story content as a prompt
- Program pastes the prompt text into Cursor's input field
- Program simulates pressing Enter after pasting
- Program waits for an appropriate interval before proceeding to next story
- Program handles cases where Cursor window is not found or not active
- Program provides visual feedback when pasting (optional: tray notification)

**Technical Notes:**
- Use Windows API to find Cursor window by process name or window title
- Use SendInput or Clipboard API to paste text
- Simulate Enter key press after paste
- Add configurable delay between actions
- Handle focus management to ensure Cursor window is active

---

### US-017: Automatic Continuation Until All Stories Done ⚠️ Show Stopper
**As a** user  
**I want to** have the program automatically continue pasting prompts until all user stories are processed  
**So that** I don't need to manually trigger each story processing

**Acceptance Criteria:**
- Program processes user stories sequentially in priority order
- Program skips already completed stories (marked with ✅)
- Program continues to next story automatically after pasting and pressing Enter
- Program stops only when all non-completed stories have been processed
- Program handles interruptions gracefully (can be stopped via tray menu)
- Program logs progress to indicate which story is currently being processed
- Program can resume from last processed story if interrupted

**Technical Notes:**
- Maintain internal state of which stories have been processed
- Iterate through stories in priority order (Priority 1, 2, 3, 4)
- Within each priority, process stories in numerical order
- Add stop/resume functionality accessible via tray menu
- Store progress state to allow resuming

---

## Priority 2: User Experience Improvements

### US-004: Logging and Error Tracking ✅ Completed
**As a** user  
**I want to** have error logs and activity tracking  
**So that** I can troubleshoot issues and understand application behavior

**Acceptance Criteria:**
- Application logs errors to a file in AppData folder
- Logs include timestamp, error message, and stack trace
- User can view recent errors from Settings or tray menu
- Log files rotate to prevent excessive disk usage
- Option to enable/disable logging in settings
- Log level can be configured (Info, Warning, Error)

**Technical Notes:**
- Add logging library (e.g., Serilog or NLog)
- Create `LoggingService` for centralized logging
- Add log viewer UI or integration with Windows Event Log
- Store logs in `%APPDATA%\DesktopCursorCopilot\logs\`

---

### US-005: Multi-Monitor Support Improvements ✅ Completed
**As a** user with multiple monitors  
**I want to** select which monitor to capture  
**So that** I can capture specific screens in multi-monitor setups

**Acceptance Criteria:**
- Settings dialog includes monitor selection option
- User can choose "Primary Monitor", "Active Window Monitor", or specific monitor by name
- Monitor selection works with both full screen and active window capture modes
- Preview dialog shows which monitor will be captured

**Technical Notes:**
- Extend `ScreenshotService` to support monitor selection
- Update `AppSettings` with monitor preference
- Use `Screen.AllScreens` to enumerate available monitors

---

### US-006: Recent Prompts History ✅ Completed
**As a** user  
**I want to** view and reuse recently generated prompts  
**So that** I can access prompts I've used before without regenerating

**Acceptance Criteria:**
- Application stores last N prompts (configurable, default 10)
- Tray menu includes "Recent Prompts" option
- Recent prompts menu shows truncated prompt text
- Selecting a recent prompt copies it to clipboard
- Option to clear history in settings

**Technical Notes:**
- Add `PromptHistoryService` to manage prompt storage
- Store history in `AppSettings` or separate JSON file
- Update tray menu to include history items

---

## Priority 3: Advanced Features

### US-007: OCR Text Extraction ✅ Completed
**As a** user  
**I want to** extract text from screenshots before sending to AI  
**So that** the AI can better understand context from text in images

**Acceptance Criteria:**
- Option to enable OCR in settings
- OCR extracts text from captured screenshots
- Extracted text is included in the prompt sent to OpenAI
- OCR processing is optional and can be disabled for performance
- OCR library supports common languages

**Technical Notes:**
- Integrate OCR library (e.g., Tesseract.NET or Windows OCR API)
- Add `OCRService` for text extraction
- Include OCR results in user prompt or system context

---

### US-008: Region Selection Capture ✅ Completed
**As a** user  
**I want to** select a specific region of the screen to capture  
**So that** I can focus on specific areas and reduce API costs

**Acceptance Criteria:**
- New capture mode "Region Selection" available in settings
- When selected, pressing hotkey shows crosshair cursor
- User can drag to select rectangular region
- Selected region is captured and sent to API
- Region coordinates are shown in preview dialog

**Technical Notes:**
- Add region selection UI component
- Extend `CaptureMode` enum
- Create `RegionCaptureService` or extend `ScreenshotService`

---

### US-009: Integration with Other AI Providers ✅ Completed
**As a** user  
**I want to** use AI providers other than OpenAI  
**So that** I can choose based on cost, quality, or availability

**Acceptance Criteria:**
- Settings include "AI Provider" dropdown (OpenAI, Anthropic, etc.)
- Each provider has its own API key configuration
- Model selection adapts based on selected provider
- Provider-specific settings are stored separately
- Switching providers doesn't require restart

**Technical Notes:**
- Create `IAIService` interface
- Implement provider-specific services (`OpenAIService`, `AnthropicService`, etc.)
- Add provider configuration to `AppSettings`
- Use dependency injection or factory pattern for service selection

---

### US-010: Voice Input Support
**As a** user  
**I want to** provide voice commands or context along with screenshots  
**So that** I can add verbal context to improve prompt quality

**Acceptance Criteria:**
- Optional voice input button in preview dialog
- Voice is transcribed and added to user prompt
- Voice transcription happens locally or via cloud service
- User can review and edit transcribed text before sending
- Voice input can be enabled/disabled in settings

**Technical Notes:**
- Integrate speech recognition library (Windows Speech API or cloud service)
- Add voice recording UI component
- Include transcribed text in prompt sent to AI

---

## Priority 4: Quality of Life

### US-011: Prompt Templates
**As a** user  
**I want to** create and save custom prompt templates  
**So that** I can reuse common prompt patterns for my workflow

**Acceptance Criteria:**
- Settings dialog includes "Templates" tab
- User can create, edit, and delete custom templates
- Templates can include placeholders for dynamic content
- Templates appear in tray menu under prompt styles
- Templates are stored in settings file

**Technical Notes:**
- Extend `AppSettings` with template storage
- Add template management UI
- Update `CursorPromptGenerator` to support templates
- Create template editor dialog

---

### US-012: Keyboard Shortcut for Prompt Style Selection
**As a** user  
**I want to** quickly switch prompt styles using keyboard shortcuts  
**So that** I don't need to use the tray menu for style selection

**Acceptance Criteria:**
- Default shortcuts: Ctrl+Shift+1 for General, Ctrl+Shift+2 for Explain Code, etc.
- Shortcuts can be customized in settings
- Visual feedback when style is changed (toast notification or tray icon change)
- Current prompt style is displayed in tray tooltip

**Technical Notes:**
- Extend `HotkeyService` to support multiple hotkeys
- Register style-specific hotkeys dynamically
- Update tray icon text or tooltip to show current style

---

### US-013: Export/Import Settings
**As a** user  
**I want to** export and import my settings  
**So that** I can backup configuration or share it across devices

**Acceptance Criteria:**
- Settings dialog includes "Export" and "Import" buttons
- Export creates JSON file with all settings (excluding API keys)
- Import validates and applies settings from JSON file
- Option to export with API keys for convenience (clearly marked)
- Settings file can be edited manually before import

**Technical Notes:**
- Add export/import methods to `SettingsService`
- Include file dialog for save/load operations
- Validate imported settings structure
- Provide clear warnings about API key security

---

### US-014: Statistics and Usage Tracking
**As a** user  
**I want to** see statistics about my usage  
**So that** I can understand my API usage and prompt generation patterns

**Acceptance Criteria:**
- Settings dialog includes "Statistics" tab
- Shows total prompts generated, API calls made, average response time
- Shows most used prompt styles
- Shows date range for statistics
- Option to reset statistics
- Statistics stored locally only

**Technical Notes:**
- Add `StatisticsService` for tracking usage
- Store statistics in separate JSON file
- Create statistics display UI
- Track metrics on each API call

---

## Notes

- Stories are prioritized from most critical (Priority 1) to nice-to-have (Priority 4)
- Each story includes clear acceptance criteria and technical implementation notes
- Stories can be broken down further into smaller tasks during sprint planning
- API key security should be maintained throughout all features
- All user data should remain local unless explicitly sending to AI services

