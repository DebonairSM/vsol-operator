using System;

using System.Drawing;

using System.Windows.Forms;



namespace DesktopCursorCopilot.UI;



public partial class CapturePreviewForm : Form

{

    private PictureBox _previewPictureBox = null!;

    private Label _infoLabel = null!;

    private Button _sendButton = null!;

    private Button _cancelButton = null!;



    public bool ShouldSend { get; private set; }



    public CapturePreviewForm(Bitmap screenshot, string windowInfo)

    {

        InitializeComponent();

        _previewPictureBox.Image = screenshot;

        _infoLabel.Text = windowInfo;

    }



    private void InitializeComponent()

    {

        Text = "Preview Capture";

        Size = new Size(800, 600);

        FormBorderStyle = FormBorderStyle.FixedDialog;

        MaximizeBox = false;

        MinimizeBox = false;

        StartPosition = FormStartPosition.CenterScreen;



        _infoLabel = new Label

        {

            Text = "Preview of what will be sent to OpenAI API:",

            Location = new Point(10, 10),

            Size = new Size(760, 20),

            AutoSize = false

        };



        _previewPictureBox = new PictureBox

        {

            Location = new Point(10, 40),

            Size = new Size(760, 480),

            SizeMode = PictureBoxSizeMode.Zoom,

            BorderStyle = BorderStyle.FixedSingle

        };



        var buttonPanel = new Panel

        {

            Dock = DockStyle.Bottom,

            Height = 50

        };



        _sendButton = new Button

        {

            Text = "Send to API",

            DialogResult = DialogResult.OK,

            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,

            Location = new Point(620, 10),

            Size = new Size(100, 30)

        };

        _sendButton.Click += SendButton_Click;



        _cancelButton = new Button

        {

            Text = "Cancel",

            DialogResult = DialogResult.Cancel,

            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,

            Location = new Point(730, 10),

            Size = new Size(60, 30)

        };



        buttonPanel.Controls.Add(_sendButton);

        buttonPanel.Controls.Add(_cancelButton);



        Controls.Add(_infoLabel);

        Controls.Add(_previewPictureBox);

        Controls.Add(buttonPanel);

    }



    private void SendButton_Click(object? sender, EventArgs e)

    {

        ShouldSend = true;

    }



    protected override void Dispose(bool disposing)

    {

        if (disposing)

        {

            _previewPictureBox?.Image?.Dispose();

        }

        base.Dispose(disposing);

    }

}

