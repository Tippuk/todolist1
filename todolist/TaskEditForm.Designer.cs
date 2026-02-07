namespace todolist;

partial class TaskEditForm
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
        textName = new TextBox();
        labelName = new Label();
        labelPriority = new Label();
        comboPriority = new ComboBox();
        labelCategory = new Label();
        comboCategory = new ComboBox();
        labelDue = new Label();
        dateDue = new DateTimePicker();
        checkCompleted = new CheckBox();
        btnOk = new Button();
        btnCancel = new Button();
        SuspendLayout();
        //
        // labelName
        //
        labelName = new Label
        {
            AutoSize = true,
            Location = new Point(12, 15),
            Name = "labelName",
            Text = "Название:"
        };
        //
        // textName
        //
        textName = new TextBox
        {
            Location = new Point(12, 33),
            Name = "textName",
            Size = new Size(360, 23),
            TabIndex = 0
        };
        //
        // labelPriority
        //
        labelPriority = new Label
        {
            AutoSize = true,
            Location = new Point(12, 65),
            Name = "labelPriority",
            Text = "Приоритет:"
        };
        //
        // comboPriority
        //
        comboPriority = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(12, 83),
            Name = "comboPriority",
            Size = new Size(180, 23),
            TabIndex = 1
        };
        //
        // labelCategory
        //
        labelCategory = new Label
        {
            AutoSize = true,
            Location = new Point(12, 115),
            Name = "labelCategory",
            Text = "Категория:"
        };
        //
        // comboCategory
        //
        comboCategory = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(12, 133),
            Name = "comboCategory",
            Size = new Size(180, 23),
            TabIndex = 2
        };
        //
        // labelDue
        //
        labelDue = new Label
        {
            AutoSize = true,
            Location = new Point(12, 165),
            Name = "labelDue",
            Text = "Срок выполнения:"
        };
        //
        // dateDue
        //
        dateDue = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            Location = new Point(12, 183),
            Name = "dateDue",
            Size = new Size(180, 23),
            TabIndex = 3
        };
        //
        // checkCompleted
        //
        checkCompleted = new CheckBox
        {
            AutoSize = true,
            Location = new Point(12, 218),
            Name = "checkCompleted",
            Size = new Size(120, 19),
            TabIndex = 4,
            Text = "Выполнена"
        };
        //
        // btnOk
        //
        btnOk = new Button
        {
            Location = new Point(216, 255),
            Name = "btnOk",
            Size = new Size(75, 25),
            TabIndex = 5,
            Text = "OK",
            DialogResult = DialogResult.OK
        };
        btnOk.Click += btnOk_Click;
        //
        // btnCancel
        //
        btnCancel = new Button
        {
            Location = new Point(297, 255),
            Name = "btnCancel",
            Size = new Size(75, 25),
            TabIndex = 6,
            Text = "Отмена",
            DialogResult = DialogResult.Cancel
        };
        btnCancel.Click += btnCancel_Click;
        //
        // TaskEditForm
        //
        AcceptButton = btnOk;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(384, 291);
        Controls.Add(labelName);
        Controls.Add(textName);
        Controls.Add(labelPriority);
        Controls.Add(comboPriority);
        Controls.Add(labelCategory);
        Controls.Add(comboCategory);
        Controls.Add(labelDue);
        Controls.Add(dateDue);
        Controls.Add(checkCompleted);
        Controls.Add(btnOk);
        Controls.Add(btnCancel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "TaskEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Задача";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TextBox textName;
    private Label labelName;
    private Label labelPriority;
    private ComboBox comboPriority;
    private Label labelCategory;
    private ComboBox comboCategory;
    private Label labelDue;
    private DateTimePicker dateDue;
    private CheckBox checkCompleted;
    private Button btnOk;
    private Button btnCancel;
}
