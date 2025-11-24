using System;

using System.Collections.Generic;

using System.Drawing;

using System.Linq;

using System.Windows.Forms;

using DesktopCursorCopilot.Services;



namespace DesktopCursorCopilot.UI;



public partial class LogViewerForm : Form

{

    private readonly LoggingService? _loggingService;

    private ListBox _logListBox = null!;

    private TextBox _detailsTextBox = null!;

    private Button _refreshButton = null!;

    private Button _clearButton = null!;

    private RadioButton _allLogsRadio = null!;

    private RadioButton _errorsOnlyRadio = null!;



    public LogViewerForm(LoggingService? loggingService)

    {

        _loggingService = loggingService;

        InitializeComponent();

        LoadLogs();

    }



    private void InitializeComponent()

    {

        Text = "Log Viewer";

        Size = new Size(900, 600);

        FormBorderStyle = FormBorderStyle.Sizable;

        StartPosition = FormStartPosition.CenterScreen;



        var filterPanel = new Panel

        {

            Dock = DockStyle.Top,

            Height = 50

        };



        _allLogsRadio = new RadioButton

        {

            Text = "All Logs",

            Location = new Point(10, 15),

            Size = new Size(100, 20),

            Checked = true

        };

        _allLogsRadio.CheckedChanged += (s, e) => LoadLogs();



        _errorsOnlyRadio = new RadioButton

        {

            Text = "Errors Only",

            Location = new Point(120, 15),

            Size = new Size(100, 20)

        };

        _errorsOnlyRadio.CheckedChanged += (s, e) => LoadLogs();



        _refreshButton = new Button

        {

            Text = "Refresh",

            Location = new Point(230, 10),

            Size = new Size(75, 30)

        };

        _refreshButton.Click += (s, e) => LoadLogs();



        _clearButton = new Button

        {

            Text = "Clear Display",

            Location = new Point(315, 10),

            Size = new Size(100, 30)

        };

        _clearButton.Click += (s, e) =>

        {

            _logListBox.Items.Clear();

            _detailsTextBox.Clear();

        };



        filterPanel.Controls.AddRange(new Control[] { _allLogsRadio, _errorsOnlyRadio, _refreshButton, _clearButton });



        var splitContainer = new SplitContainer

        {

            Dock = DockStyle.Fill,

            Orientation = Orientation.Horizontal,

            SplitterDistance = 300

        };



        _logListBox = new ListBox

        {

            Dock = DockStyle.Fill,

            Font = new Font("Consolas", 9)

        };

        _logListBox.SelectedIndexChanged += LogListBox_SelectedIndexChanged;



        _detailsTextBox = new TextBox

        {

            Dock = DockStyle.Fill,

            Multiline = true,

            ReadOnly = true,

            ScrollBars = ScrollBars.Both,

            Font = new Font("Consolas", 9)

        };



        splitContainer.Panel1.Controls.Add(_logListBox);

        splitContainer.Panel2.Controls.Add(_detailsTextBox);



        Controls.Add(filterPanel);

        Controls.Add(splitContainer);

    }



    private void LoadLogs()

    {

        if (_loggingService == null)

        {

            _logListBox.Items.Clear();

            _logListBox.Items.Add("Logging service not available");

            return;

        }



        _logListBox.Items.Clear();



        try

        {

            List<LogEntry> logs;

            if (_errorsOnlyRadio.Checked)

            {

                logs = _loggingService.GetRecentErrors(100);

            }

            else

            {

                logs = _loggingService.GetRecentLogs(100);

            }



            foreach (var log in logs)

            {

                var displayText = $"[{log.Timestamp:yyyy-MM-dd HH:mm:ss}] [{log.Level}] {log.Message.Split('\n')[0]}";

                _logListBox.Items.Add(new LogItem { Entry = log, DisplayText = displayText });

            }

        }

        catch (Exception ex)

        {

            _logListBox.Items.Add($"Error loading logs: {ex.Message}");

        }

    }



    private void LogListBox_SelectedIndexChanged(object? sender, EventArgs e)

    {

        if (_logListBox.SelectedItem is LogItem item)

        {

            var entry = item.Entry;

            _detailsTextBox.Text = $"Timestamp: {entry.Timestamp:yyyy-MM-dd HH:mm:ss.fff}\r\n" +

                                  $"Level: {entry.Level}\r\n" +

                                  $"Source: {entry.SourceFile}\r\n\r\n" +

                                  $"Message:\r\n{entry.Message}";

        }

        else

        {

            _detailsTextBox.Clear();

        }

    }



    private class LogItem

    {

        public LogEntry Entry { get; set; } = null!;

        public string DisplayText { get; set; } = string.Empty;



        public override string ToString() => DisplayText;

    }

}

