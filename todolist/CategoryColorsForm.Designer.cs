namespace todolist;

partial class CategoryColorsForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        panelMain = new Panel();
        btnClose = new Button();
        SuspendLayout();
        //
        // panelMain
        //
        panelMain = new Panel
        {
            Location = new Point(12, 12),
            Name = "panelMain",
            Size = new Size(260, 280),
            BorderStyle = BorderStyle.FixedSingle,
            AutoScroll = true
        };
        //
        // btnClose
        //
        btnClose = new Button
        {
            Location = new Point(197, 298),
            Name = "btnClose",
            Size = new Size(75, 28),
            TabIndex = 0,
            Text = "Закрыть"
        };
        btnClose.Click += btnClose_Click;
        //
        // CategoryColorsForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(284, 336);
        Controls.Add(panelMain);
        Controls.Add(btnClose);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "CategoryColorsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Цвета категорий";
        ResumeLayout(false);
    }

    #endregion

    private Panel panelMain;
    private Button btnClose;
}
