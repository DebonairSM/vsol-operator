using System;

using System.Drawing;

using System.Linq;

using System.Windows.Forms;

using DesktopCursorCopilot.Domain;

using DesktopCursorCopilot.Services;



namespace DesktopCursorCopilot.UI;



public partial class SettingsForm : Form

{

    private readonly SettingsService _settingsService;

    private readonly LoggingService? _loggingService;

    private AppSettings _settings;



    private ComboBox _aiProviderComboBox = null!;

    private ComboBox _modelComboBox = null!;

    private TextBox _apiKeyTextBox = null!;

    private TextBox _anthropicApiKeyTextBox = null!;

    private ComboBox _anthropicModelComboBox = null!;

    private Label _apiKeyLabel = null!;

    private Label _anthropicApiKeyLabel = null!;

    private RadioButton _fullScreenRadio = null!;

    private RadioButton _activeWindowRadio = null!;

    private RadioButton _regionSelectionRadio = null!;

    private ComboBox _promptStyleComboBox = null!;

    private ListBox _allowedAppsListBox = null!;

    private ListBox _blockedAppsListBox = null!;

    private TextBox _newAppTextBox = null!;

    private Button _addToAllowedButton = null!;

    private Button _addToBlockedButton = null!;

    private Button _removeFromAllowedButton = null!;

    private Button _removeFromBlockedButton = null!;

    private CheckBox _showPreviewCheckBox = null!;

    private CheckBox _requireConfirmationCheckBox = null!;

    private CheckBox _autoTypeIntoCursorCheckBox = null!;

    private CheckBox _requireConfirmationBeforeTypingCheckBox = null!;

    private CheckBox _hotkeyCtrlCheckBox = null!;

    private CheckBox _hotkeyAltCheckBox = null!;

    private CheckBox _hotkeyShiftCheckBox = null!;

    private CheckBox _hotkeyWinCheckBox = null!;

    private TextBox _hotkeyKeyTextBox = null!;

    private Button _testHotkeyButton = null!;

    private CheckBox _loggingEnabledCheckBox = null!;

    private ComboBox _logLevelComboBox = null!;

    private Button _viewLogsButton = null!;

    private RadioButton _primaryMonitorRadio = null!;

    private RadioButton _activeWindowMonitorRadio = null!;

    private RadioButton _specificMonitorRadio = null!;

    private ComboBox _monitorComboBox = null!;

    private CheckBox _ocrEnabledCheckBox = null!;

    private Button _saveButton = null!;

    private Button _cancelButton = null!;



    public SettingsForm(SettingsService settingsService, LoggingService? loggingService = null)

    {

        _settingsService = settingsService ?? throw new ArgumentNullException(nameof(settingsService));

        _loggingService = loggingService;

        _settings = _settingsService.GetSettings();

        InitializeComponent();

        LoadSettings();

    }



    private void InitializeComponent()

    {

        Text = "Desktop Cursor Copilot - Settings";

        Size = new Size(600, 600);

        FormBorderStyle = FormBorderStyle.FixedDialog;

        MaximizeBox = false;

        MinimizeBox = false;

        StartPosition = FormStartPosition.CenterScreen;



        var tabControl = new TabControl

        {

            Dock = DockStyle.Fill,

            Padding = new Point(10, 10)

        };



        var generalTab = CreateGeneralTab();

        var captureTab = CreateCaptureTab();

        var appsTab = CreateAppsTab();

        var hotkeyTab = CreateHotkeyTab();



        tabControl.TabPages.Add(generalTab);

        tabControl.TabPages.Add(captureTab);

        tabControl.TabPages.Add(appsTab);

        tabControl.TabPages.Add(hotkeyTab);



        var buttonPanel = new Panel

        {

            Dock = DockStyle.Bottom,

            Height = 50

        };



        _saveButton = new Button

        {

            Text = "Save",

            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,

            Location = new Point(420, 10),

            Size = new Size(75, 30)

        };

        _saveButton.Click += SaveButton_Click;



        _cancelButton = new Button

        {

            Text = "Cancel",

            DialogResult = DialogResult.Cancel,

            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,

            Location = new Point(505, 10),

            Size = new Size(75, 30)

        };



        buttonPanel.Controls.Add(_saveButton);

        buttonPanel.Controls.Add(_cancelButton);



        Controls.Add(tabControl);

        Controls.Add(buttonPanel);

    }



    private TabPage CreateGeneralTab()

    {

        var tab = new TabPage("General");



        var providerLabel = new Label

        {

            Text = "AI Provider:",

            Location = new Point(10, 15),

            Size = new Size(120, 20)

        };



        _aiProviderComboBox = new ComboBox

        {

            Location = new Point(140, 12),

            Size = new Size(200, 25),

            DropDownStyle = ComboBoxStyle.DropDownList

        };

        _aiProviderComboBox.Items.AddRange(new[] { "OpenAI", "Anthropic" });

        _aiProviderComboBox.SelectedIndexChanged += AIProviderComboBox_SelectedIndexChanged;



        var modelLabel = new Label

        {

            Text = "Model:",

            Location = new Point(10, 50),

            Size = new Size(120, 20)

        };



        _modelComboBox = new ComboBox

        {

            Location = new Point(140, 47),

            Size = new Size(200, 25),

            DropDownStyle = ComboBoxStyle.DropDownList

        };

        _modelComboBox.Items.AddRange(new[] { "gpt-4o-mini", "gpt-4o", "gpt-4-turbo", "gpt-4-vision-preview" });



        _anthropicModelComboBox = new ComboBox

        {

            Location = new Point(140, 47),

            Size = new Size(200, 25),

            DropDownStyle = ComboBoxStyle.DropDownList,

            Visible = false

        };

        _anthropicModelComboBox.Items.AddRange(new[] { "claude-3-5-sonnet-20241022", "claude-3-opus-20240229", "claude-3-sonnet-20240229", "claude-3-haiku-20240307" });



        _apiKeyLabel = new Label

        {

            Text = "OpenAI API Key:",

            Location = new Point(10, 85),

            Size = new Size(120, 20)

        };



        _apiKeyTextBox = new TextBox

        {

            Location = new Point(140, 82),

            Size = new Size(400, 25),

            UseSystemPasswordChar = true

        };



        _anthropicApiKeyLabel = new Label

        {

            Text = "Anthropic API Key:",

            Location = new Point(10, 85),

            Size = new Size(120, 20),

            Visible = false

        };



        _anthropicApiKeyTextBox = new TextBox

        {

            Location = new Point(140, 82),

            Size = new Size(400, 25),

            UseSystemPasswordChar = true,

            Visible = false

        };



        var promptStyleLabel = new Label

        {

            Text = "Default Prompt Style:",

            Location = new Point(10, 120),

            Size = new Size(120, 20)

        };



        _promptStyleComboBox = new ComboBox

        {

            Location = new Point(140, 117),

            Size = new Size(200, 25),

            DropDownStyle = ComboBoxStyle.DropDownList

        };

        _promptStyleComboBox.Items.AddRange(new[] { "General", "Explain Code", "Write Tests", "Refactor", "Explain Error", "Code Review", "Optimize Performance" });



        var loggingEnabledLabel = new Label

        {

            Text = "Enable Logging:",

            Location = new Point(10, 120),

            Size = new Size(120, 20)

        };



        _loggingEnabledCheckBox = new CheckBox

        {

            Location = new Point(140, 118),

            Size = new Size(200, 20),

            Checked = true

        };



        var logLevelLabel = new Label

        {

            Text = "Log Level:",

            Location = new Point(10, 155),

            Size = new Size(120, 20)

        };



        _logLevelComboBox = new ComboBox

        {

            Location = new Point(140, 152),

            Size = new Size(200, 25),

            DropDownStyle = ComboBoxStyle.DropDownList

        };

        _logLevelComboBox.Items.AddRange(new[] { "Info", "Warning", "Error" });



        _viewLogsButton = new Button

        {

            Text = "View Logs",

            Location = new Point(350, 150),

            Size = new Size(100, 30)

        };

        _viewLogsButton.Click += ViewLogsButton_Click;



        var clearHistoryButton = new Button

        {

            Text = "Clear Prompt History",

            Location = new Point(140, 190),

            Size = new Size(150, 30)

        };

        clearHistoryButton.Click += ClearHistoryButton_Click;



        var historyInfoLabel = new Label

        {

            Text = $"Current history: {_settings.PromptHistory.Count} prompts (max {_settings.MaxPromptHistorySize})",

            Location = new Point(300, 195),

            Size = new Size(250, 20),

            ForeColor = SystemColors.GrayText

        };



        tab.Controls.AddRange(new Control[] { providerLabel, _aiProviderComboBox, modelLabel, _modelComboBox, _anthropicModelComboBox, _apiKeyLabel, _apiKeyTextBox, _anthropicApiKeyLabel, _anthropicApiKeyTextBox, promptStyleLabel, _promptStyleComboBox, loggingEnabledLabel, _loggingEnabledCheckBox, logLevelLabel, _logLevelComboBox, _viewLogsButton, clearHistoryButton, historyInfoLabel });



        return tab;

    }



    private TabPage CreateCaptureTab()

    {

        var tab = new TabPage("Capture");



        var modeLabel = new Label

        {

            Text = "Capture Mode:",

            Location = new Point(10, 15),

            Size = new Size(120, 20)

        };



        _fullScreenRadio = new RadioButton

        {

            Text = "Full Screen",

            Location = new Point(140, 13),

            Size = new Size(120, 20),

            Checked = true

        };



        _activeWindowRadio = new RadioButton

        {

            Text = "Active Window",

            Location = new Point(270, 13),

            Size = new Size(120, 20)

        };



        _regionSelectionRadio = new RadioButton

        {

            Text = "Region Selection",

            Location = new Point(400, 13),

            Size = new Size(140, 20)

        };



        _showPreviewCheckBox = new CheckBox

        {

            Text = "Show preview before sending to API",

            Location = new Point(10, 50),

            Size = new Size(300, 20)

        };



        _requireConfirmationCheckBox = new CheckBox

        {

            Text = "Require confirmation for blocked applications",

            Location = new Point(10, 80),

            Size = new Size(400, 20)

        };



        _autoTypeIntoCursorCheckBox = new CheckBox

        {

            Text = "Automatically type generated prompt into Cursor",

            Location = new Point(10, 110),

            Size = new Size(400, 20)

        };



        _requireConfirmationBeforeTypingCheckBox = new CheckBox

        {

            Text = "Require confirmation before typing into Cursor",

            Location = new Point(10, 140),

            Size = new Size(400, 20)

        };



        var monitorSelectionLabel = new Label

        {

            Text = "Monitor Selection:",

            Location = new Point(10, 175),

            Size = new Size(120, 20)

        };



        _primaryMonitorRadio = new RadioButton

        {

            Text = "Primary Monitor",

            Location = new Point(140, 173),

            Size = new Size(150, 20),

            Checked = true

        };

        _primaryMonitorRadio.CheckedChanged += (s, e) => _monitorComboBox.Enabled = false;



        _activeWindowMonitorRadio = new RadioButton

        {

            Text = "Active Window Monitor",

            Location = new Point(300, 173),

            Size = new Size(180, 20)

        };

        _activeWindowMonitorRadio.CheckedChanged += (s, e) => _monitorComboBox.Enabled = false;



        _specificMonitorRadio = new RadioButton

        {

            Text = "Specific Monitor:",

            Location = new Point(140, 200),

            Size = new Size(120, 20)

        };

        _specificMonitorRadio.CheckedChanged += (s, e) => _monitorComboBox.Enabled = _specificMonitorRadio.Checked;



        _monitorComboBox = new ComboBox

        {

            Location = new Point(270, 198),

            Size = new Size(300, 25),

            DropDownStyle = ComboBoxStyle.DropDownList,

            Enabled = false

        };

        // Populate monitor list

        var screens = Screen.AllScreens;

        foreach (var screen in screens)

        {

            var displayName = $"{screen.DeviceName} ({screen.Bounds.Width}x{screen.Bounds.Height})";

            if (screen.Primary) displayName += " [Primary]";

            _monitorComboBox.Items.Add(new { DisplayName = displayName, DeviceName = screen.DeviceName });

        }

        _monitorComboBox.DisplayMember = "DisplayName";

        _monitorComboBox.ValueMember = "DeviceName";



        _ocrEnabledCheckBox = new CheckBox

        {

            Text = "Enable OCR text extraction from screenshots",

            Location = new Point(10, 240),

            Size = new Size(400, 20)

        };



        var ocrInfoLabel = new Label

        {

            Text = "Note: OCR extracts text from screenshots to improve AI context understanding. May slow down processing.",

            Location = new Point(10, 265),

            Size = new Size(550, 30),

            ForeColor = SystemColors.GrayText

        };



        tab.Controls.AddRange(new Control[] { modeLabel, _fullScreenRadio, _activeWindowRadio, _regionSelectionRadio, _showPreviewCheckBox, _requireConfirmationCheckBox, _autoTypeIntoCursorCheckBox, _requireConfirmationBeforeTypingCheckBox, monitorSelectionLabel, _primaryMonitorRadio, _activeWindowMonitorRadio, _specificMonitorRadio, _monitorComboBox, _ocrEnabledCheckBox, ocrInfoLabel });



        return tab;

    }



    private TabPage CreateAppsTab()

    {

        var tab = new TabPage("Applications");



        var allowedLabel = new Label

        {

            Text = "Allowed Applications (leave empty to allow all):",

            Location = new Point(10, 15),

            Size = new Size(250, 20)

        };



        _allowedAppsListBox = new ListBox

        {

            Location = new Point(10, 40),

            Size = new Size(250, 150)

        };



        _removeFromAllowedButton = new Button

        {

            Text = "Remove",

            Location = new Point(10, 200),

            Size = new Size(75, 30)

        };

        _removeFromAllowedButton.Click += RemoveFromAllowedButton_Click;



        var blockedLabel = new Label

        {

            Text = "Blocked Applications:",

            Location = new Point(280, 15),

            Size = new Size(200, 20)

        };



        _blockedAppsListBox = new ListBox

        {

            Location = new Point(280, 40),

            Size = new Size(250, 150)

        };



        _removeFromBlockedButton = new Button

        {

            Text = "Remove",

            Location = new Point(280, 200),

            Size = new Size(75, 30)

        };

        _removeFromBlockedButton.Click += RemoveFromBlockedButton_Click;



        var newAppLabel = new Label

        {

            Text = "Application name or process:",

            Location = new Point(10, 250),

            Size = new Size(200, 20)

        };



        _newAppTextBox = new TextBox

        {

            Location = new Point(10, 275),

            Size = new Size(300, 25)

        };



        _addToAllowedButton = new Button

        {

            Text = "Add to Allowed",

            Location = new Point(320, 273),

            Size = new Size(100, 30)

        };

        _addToAllowedButton.Click += AddToAllowedButton_Click;



        _addToBlockedButton = new Button

        {

            Text = "Add to Blocked",

            Location = new Point(430, 273),

            Size = new Size(100, 30)

        };

        _addToBlockedButton.Click += AddToBlockedButton_Click;



        tab.Controls.AddRange(new Control[]

        {

            allowedLabel, _allowedAppsListBox, _removeFromAllowedButton,

            blockedLabel, _blockedAppsListBox, _removeFromBlockedButton,

            newAppLabel, _newAppTextBox, _addToAllowedButton, _addToBlockedButton

        });



        return tab;

    }



    private TabPage CreateHotkeyTab()

    {

        var tab = new TabPage("Hotkey");



        var modifiersLabel = new Label

        {

            Text = "Modifier Keys:",

            Location = new Point(10, 15),

            Size = new Size(120, 20)

        };



        _hotkeyCtrlCheckBox = new CheckBox

        {

            Text = "Ctrl",

            Location = new Point(140, 13),

            Size = new Size(60, 20)

        };



        _hotkeyAltCheckBox = new CheckBox

        {

            Text = "Alt",

            Location = new Point(210, 13),

            Size = new Size(60, 20)

        };



        _hotkeyShiftCheckBox = new CheckBox

        {

            Text = "Shift",

            Location = new Point(280, 13),

            Size = new Size(60, 20)

        };



        _hotkeyWinCheckBox = new CheckBox

        {

            Text = "Win",

            Location = new Point(350, 13),

            Size = new Size(60, 20)

        };



        var keyLabel = new Label

        {

            Text = "Key:",

            Location = new Point(10, 50),

            Size = new Size(120, 20)

        };



        _hotkeyKeyTextBox = new TextBox

        {

            Location = new Point(140, 47),

            Size = new Size(200, 25),

            ReadOnly = true

        };

        _hotkeyKeyTextBox.KeyDown += HotkeyKeyTextBox_KeyDown;

        _hotkeyKeyTextBox.GotFocus += (s, e) => _hotkeyKeyTextBox.Text = "Press a key...";

        _hotkeyKeyTextBox.LostFocus += (s, e) => { if (_hotkeyKeyTextBox.Text == "Press a key...") _hotkeyKeyTextBox.Text = _settings.HotkeyKey.ToString(); };



        var testHotkeyLabel = new Label

        {

            Text = "Test the hotkey registration before saving:",

            Location = new Point(10, 85),

            Size = new Size(300, 20)

        };



        _testHotkeyButton = new Button

        {

            Text = "Test Hotkey",

            Location = new Point(140, 110),

            Size = new Size(100, 30)

        };

        _testHotkeyButton.Click += TestHotkeyButton_Click;



        var infoLabel = new Label

        {

            Text = "Note: At least one modifier key must be selected. The hotkey will take effect immediately after saving.",

            Location = new Point(10, 150),

            Size = new Size(550, 40),

            ForeColor = SystemColors.GrayText

        };



        tab.Controls.AddRange(new Control[]

        {

            modifiersLabel, _hotkeyCtrlCheckBox, _hotkeyAltCheckBox, _hotkeyShiftCheckBox, _hotkeyWinCheckBox,

            keyLabel, _hotkeyKeyTextBox,

            testHotkeyLabel, _testHotkeyButton,

            infoLabel

        });



        return tab;

    }



    private void HotkeyKeyTextBox_KeyDown(object? sender, KeyEventArgs e)

    {

        e.Handled = true;

        e.SuppressKeyPress = true;



        // Ignore modifier keys as the main key

        if (e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.Menu || e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.LWin || e.KeyCode == Keys.RWin)

        {

            return;

        }



        _hotkeyKeyTextBox.Text = e.KeyCode.ToString();

        _hotkeyKeyTextBox.Tag = e.KeyCode;

    }



    private void TestHotkeyButton_Click(object? sender, EventArgs e)

    {

        try

        {

            var modifiers = GetSelectedModifiers();

            var key = GetSelectedKey();



            if (modifiers == HotkeyModifiers.None)

            {

                MessageBox.Show(

                    "Please select at least one modifier key.",

                    "Invalid Hotkey",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Warning

                );

                return;

            }



            // Create a temporary hotkey service to test registration

            using var testService = new Services.HotkeyService();

            testService.Register(modifiers, key);

            testService.Unregister();



            MessageBox.Show(

                $"Hotkey {GetHotkeyString(modifiers, key)} is available and can be registered.",

                "Hotkey Test",

                MessageBoxButtons.OK,

                MessageBoxIcon.Information

            );

        }

        catch (Exception ex)

        {

            MessageBox.Show(

                $"Failed to register hotkey: {ex.Message}",

                "Hotkey Test Failed",

                MessageBoxButtons.OK,

                MessageBoxIcon.Error

            );

        }

    }



    private HotkeyModifiers GetSelectedModifiers()

    {

        HotkeyModifiers modifiers = HotkeyModifiers.None;

        if (_hotkeyCtrlCheckBox.Checked) modifiers |= HotkeyModifiers.Control;

        if (_hotkeyAltCheckBox.Checked) modifiers |= HotkeyModifiers.Alt;

        if (_hotkeyShiftCheckBox.Checked) modifiers |= HotkeyModifiers.Shift;

        if (_hotkeyWinCheckBox.Checked) modifiers |= HotkeyModifiers.Win;

        return modifiers;

    }



    private Keys GetSelectedKey()

    {

        if (_hotkeyKeyTextBox.Tag is Keys key)

        {

            return key;

        }

        return _settings.HotkeyKey;

    }



    private string GetHotkeyString(HotkeyModifiers modifiers, Keys key)

    {

        var parts = new System.Collections.Generic.List<string>();

        if ((modifiers & HotkeyModifiers.Control) != 0) parts.Add("Ctrl");

        if ((modifiers & HotkeyModifiers.Alt) != 0) parts.Add("Alt");

        if ((modifiers & HotkeyModifiers.Shift) != 0) parts.Add("Shift");

        if ((modifiers & HotkeyModifiers.Win) != 0) parts.Add("Win");

        parts.Add(key.ToString());

        return string.Join(" + ", parts);

    }



    private void ClearHistoryButton_Click(object? sender, EventArgs e)

    {

        var result = MessageBox.Show(

            "Are you sure you want to clear all prompt history?",

            "Clear History",

            MessageBoxButtons.YesNo,

            MessageBoxIcon.Question

        );

        if (result == DialogResult.Yes)

        {

            _settingsService.ClearPromptHistory();

            _settings = _settingsService.GetSettings();

            MessageBox.Show(

                "Prompt history has been cleared.",

                "History Cleared",

                MessageBoxButtons.OK,

                MessageBoxIcon.Information

            );

        }

    }

    private void ViewLogsButton_Click(object? sender, EventArgs e)

    {

        using var logViewer = new LogViewerForm(_loggingService);

        logViewer.ShowDialog();

    }



    private void AIProviderComboBox_SelectedIndexChanged(object? sender, EventArgs e)

    {

        var selectedProvider = (AIProvider)_aiProviderComboBox.SelectedIndex;

        bool isOpenAI = selectedProvider == AIProvider.OpenAI;

        _modelComboBox.Visible = isOpenAI;

        _apiKeyTextBox.Visible = isOpenAI;

        _anthropicModelComboBox.Visible = !isOpenAI;

        _anthropicApiKeyTextBox.Visible = !isOpenAI;

    }

    private void SetModelSelection(string modelName, ComboBox comboBox)

    {

        if (string.IsNullOrWhiteSpace(modelName) || comboBox == null)

        {

            return;

        }

        // Find the model in the combo box items and select it

        for (int i = 0; i < comboBox.Items.Count; i++)

        {

            var item = comboBox.Items[i];

            if (item != null && item.ToString() == modelName)

            {

                comboBox.SelectedIndex = i;

                return;

            }

        }

        // If model not found, select first item as fallback

        if (comboBox.Items.Count > 0)

        {

            comboBox.SelectedIndex = 0;

        }

    }

    private void LoadSettings()

    {

        _aiProviderComboBox.SelectedIndex = (int)_settings.AIProvider;

        AIProviderComboBox_SelectedIndexChanged(null, EventArgs.Empty);

        // Set model after provider combo boxes are shown/hidden
        SetModelSelection(_settings.OpenAIModel, _modelComboBox);

        _apiKeyTextBox.Text = _settings.OpenAIApiKey ?? string.Empty;

        SetModelSelection(_settings.AnthropicModel, _anthropicModelComboBox);

        _anthropicApiKeyTextBox.Text = _settings.AnthropicApiKey ?? string.Empty;

        _promptStyleComboBox.SelectedIndex = (int)_settings.DefaultPromptStyle;

        _fullScreenRadio.Checked = _settings.CaptureMode == CaptureMode.FullScreen;

        _activeWindowRadio.Checked = _settings.CaptureMode == CaptureMode.ActiveWindow;

        _regionSelectionRadio.Checked = _settings.CaptureMode == CaptureMode.RegionSelection;

        _showPreviewCheckBox.Checked = _settings.ShowPreviewBeforeSending;

        _requireConfirmationCheckBox.Checked = _settings.RequireConfirmationForBlockedApps;

        _autoTypeIntoCursorCheckBox.Checked = _settings.AutoTypeIntoCursor;

        _requireConfirmationBeforeTypingCheckBox.Checked = _settings.RequireConfirmationBeforeTyping;

        _ocrEnabledCheckBox.Checked = _settings.OCREnabled;



        // Load hotkey settings

        _hotkeyCtrlCheckBox.Checked = (_settings.HotkeyModifiers & HotkeyModifiers.Control) != 0;

        _hotkeyAltCheckBox.Checked = (_settings.HotkeyModifiers & HotkeyModifiers.Alt) != 0;

        _hotkeyShiftCheckBox.Checked = (_settings.HotkeyModifiers & HotkeyModifiers.Shift) != 0;

        _hotkeyWinCheckBox.Checked = (_settings.HotkeyModifiers & HotkeyModifiers.Win) != 0;

        _hotkeyKeyTextBox.Text = _settings.HotkeyKey.ToString();

        _hotkeyKeyTextBox.Tag = _settings.HotkeyKey;



        // Load logging settings

        _loggingEnabledCheckBox.Checked = _settings.LoggingEnabled;

        _logLevelComboBox.SelectedIndex = (int)_settings.LogLevel;



        // Load monitor selection settings

        switch (_settings.MonitorSelection)

        {

            case MonitorSelection.PrimaryMonitor:

                _primaryMonitorRadio.Checked = true;

                break;

            case MonitorSelection.ActiveWindowMonitor:

                _activeWindowMonitorRadio.Checked = true;

                break;

            case MonitorSelection.SpecificMonitor:

                _specificMonitorRadio.Checked = true;

                _monitorComboBox.Enabled = true;

                if (!string.IsNullOrEmpty(_settings.SelectedMonitorName))

                {

                    for (int i = 0; i < _monitorComboBox.Items.Count; i++)

                    {

                        var item = _monitorComboBox.Items[i];

                        if (item == null) continue;

                        var deviceNameProperty = item.GetType().GetProperty("DeviceName");

                        if (deviceNameProperty != null && deviceNameProperty.GetValue(item)?.ToString() == _settings.SelectedMonitorName)

                        {

                            _monitorComboBox.SelectedIndex = i;

                            break;

                        }

                    }

                }

                break;

        }



        _allowedAppsListBox.Items.Clear();

        foreach (var app in _settings.AllowedApplications)

        {

            _allowedAppsListBox.Items.Add(app);

        }



        _blockedAppsListBox.Items.Clear();

        foreach (var app in _settings.BlockedApplications)

        {

            _blockedAppsListBox.Items.Add(app);

        }

    }



    private void SaveButton_Click(object? sender, EventArgs e)

    {

        _settings.AIProvider = (AIProvider)_aiProviderComboBox.SelectedIndex;

        _settings.OpenAIModel = _modelComboBox.Text;

        if (!string.IsNullOrWhiteSpace(_apiKeyTextBox.Text))

        {

            _settings.OpenAIApiKey = _apiKeyTextBox.Text;

        }

        _settings.AnthropicModel = _anthropicModelComboBox.Text;

        if (!string.IsNullOrWhiteSpace(_anthropicApiKeyTextBox.Text))

        {

            _settings.AnthropicApiKey = _anthropicApiKeyTextBox.Text;

        }

        _settings.DefaultPromptStyle = (PromptStyle)_promptStyleComboBox.SelectedIndex;

        if (_fullScreenRadio.Checked)

        {

            _settings.CaptureMode = CaptureMode.FullScreen;

        }

        else if (_activeWindowRadio.Checked)

        {

            _settings.CaptureMode = CaptureMode.ActiveWindow;

        }

        else if (_regionSelectionRadio.Checked)

        {

            _settings.CaptureMode = CaptureMode.RegionSelection;

        }

        _settings.ShowPreviewBeforeSending = _showPreviewCheckBox.Checked;

        _settings.RequireConfirmationForBlockedApps = _requireConfirmationCheckBox.Checked;

        _settings.AutoTypeIntoCursor = _autoTypeIntoCursorCheckBox.Checked;

        _settings.RequireConfirmationBeforeTyping = _requireConfirmationBeforeTypingCheckBox.Checked;

        _settings.OCREnabled = _ocrEnabledCheckBox.Checked;



        // Save hotkey settings

        var modifiers = GetSelectedModifiers();

        var key = GetSelectedKey();



        if (modifiers == HotkeyModifiers.None)

        {

            MessageBox.Show(

                "Please select at least one modifier key for the hotkey.",

                "Invalid Hotkey",

                MessageBoxButtons.OK,

                MessageBoxIcon.Warning

            );

            return;

        }



        _settings.HotkeyModifiers = modifiers;

        _settings.HotkeyKey = key;



        _settings.AllowedApplications.Clear();

        foreach (string item in _allowedAppsListBox.Items)

        {

            _settings.AllowedApplications.Add(item);

        }



        _settings.BlockedApplications.Clear();

        foreach (string item in _blockedAppsListBox.Items)

        {

            _settings.BlockedApplications.Add(item);

        }



        // Save monitor selection settings

        if (_primaryMonitorRadio.Checked)

        {

            _settings.MonitorSelection = MonitorSelection.PrimaryMonitor;

        }

        else if (_activeWindowMonitorRadio.Checked)

        {

            _settings.MonitorSelection = MonitorSelection.ActiveWindowMonitor;

        }

        else if (_specificMonitorRadio.Checked)

        {

            _settings.MonitorSelection = MonitorSelection.SpecificMonitor;

            if (_monitorComboBox.SelectedItem != null)

            {

                var deviceNameProperty = _monitorComboBox.SelectedItem.GetType().GetProperty("DeviceName");

                _settings.SelectedMonitorName = deviceNameProperty?.GetValue(_monitorComboBox.SelectedItem)?.ToString();

            }

        }



        _settingsService.SaveSettings(_settings);

        DialogResult = DialogResult.OK;

        Close();

    }



    private void AddToAllowedButton_Click(object? sender, EventArgs e)

    {

        var app = _newAppTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(app))

        {

            return;

        }

        if (!_allowedAppsListBox.Items.Contains(app))

        {

            _allowedAppsListBox.Items.Add(app);

            _newAppTextBox.Clear();

        }

    }



    private void AddToBlockedButton_Click(object? sender, EventArgs e)

    {

        var app = _newAppTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(app))

        {

            return;

        }

        if (!_blockedAppsListBox.Items.Contains(app))

        {

            _blockedAppsListBox.Items.Add(app);

            _newAppTextBox.Clear();

        }

    }



    private void RemoveFromAllowedButton_Click(object? sender, EventArgs e)

    {

        if (_allowedAppsListBox.SelectedItem != null)

        {

            _allowedAppsListBox.Items.Remove(_allowedAppsListBox.SelectedItem);

        }

    }



    private void RemoveFromBlockedButton_Click(object? sender, EventArgs e)

    {

        if (_blockedAppsListBox.SelectedItem != null)

        {

            _blockedAppsListBox.Items.Remove(_blockedAppsListBox.SelectedItem);

        }

    }

}

