namespace todolist;

partial class MainForm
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
        gridTasks = new DataGridView();
        listSubtasks = new ListBox();
        labelTasks = new Label();
        labelSubtasks = new Label();
        btnAdd = new Button();
        btnEdit = new Button();
        btnDelete = new Button();
        btnMarkCompleted = new Button();
        btnSubtask = new Button();
        btnEditSubtask = new Button();
        labelSort = new Label();
        btnSortName = new Button();
        btnSortPriority = new Button();
        btnSortCategory = new Button();
        btnSortDue = new Button();
        btnSortCompleted = new Button();
        labelFilter = new Label();
        comboFilter = new ComboBox();
        btnCategoryColors = new Button();
        ((System.ComponentModel.ISupportInitialize)gridTasks).BeginInit();
        SuspendLayout();
        //
        // gridTasks
        //
        gridTasks.AllowUserToAddRows = false;
        gridTasks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridTasks.Columns.Add("Name", "Название");
        gridTasks.Columns.Add("Priority", "Приоритет");
        gridTasks.Columns.Add("Category", "Категория");
        gridTasks.Columns.Add("DueDate", "Срок");
        gridTasks.Columns.Add("Done", "Выполнена");
        gridTasks.Columns.Add("Subs", "Подзадачи");
        gridTasks.Location = new Point(12, 35);
        gridTasks.MultiSelect = false;
        gridTasks.Name = "gridTasks";
        gridTasks.ReadOnly = true;
        gridTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridTasks.Size = new Size(620, 320);
        gridTasks.TabIndex = 0;
        gridTasks.SelectionChanged += gridTasks_SelectionChanged;
        //
        // listSubtasks
        //
        listSubtasks.FormattingEnabled = true;
        listSubtasks.ItemHeight = 15;
        listSubtasks.Location = new Point(638, 35);
        listSubtasks.Name = "listSubtasks";
        listSubtasks.Size = new Size(240, 319);
        listSubtasks.TabIndex = 1;
        //
        // labelTasks
        //
        labelTasks = new Label
        {
            AutoSize = true,
            Location = new Point(12, 9),
            Name = "labelTasks",
            Text = "Задачи:"
        };
        //
        // labelSubtasks
        //
        labelSubtasks = new Label
        {
            AutoSize = true,
            Location = new Point(638, 9),
            Name = "labelSubtasks",
            Text = "Подзадачи выбранной задачи:"
        };
        //
        // btnAdd
        //
        btnAdd = new Button
        {
            Location = new Point(12, 368),
            Name = "btnAdd",
            Size = new Size(90, 28),
            TabIndex = 2,
            Text = "Добавить"
        };
        btnAdd.Click += btnAdd_Click;
        //
        // btnEdit
        //
        btnEdit = new Button
        {
            Location = new Point(108, 368),
            Name = "btnEdit",
            Size = new Size(90, 28),
            TabIndex = 3,
            Text = "Изменить"
        };
        btnEdit.Click += btnEdit_Click;
        //
        // btnDelete
        //
        btnDelete = new Button
        {
            Location = new Point(204, 368),
            Name = "btnDelete",
            Size = new Size(90, 28),
            TabIndex = 4,
            Text = "Удалить"
        };
        btnDelete.Click += btnDelete_Click;
        //
        // btnMarkCompleted
        //
        btnMarkCompleted = new Button
        {
            Location = new Point(300, 368),
            Name = "btnMarkCompleted",
            Size = new Size(120, 28),
            TabIndex = 5,
            Text = "Выполнена ✓"
        };
        btnMarkCompleted.Click += btnMarkCompleted_Click;
        //
        // btnSubtask
        //
        btnSubtask = new Button
        {
            Location = new Point(638, 368),
            Name = "btnSubtask",
            Size = new Size(115, 28),
            TabIndex = 6,
            Text = "Добавить подзадачу"
        };
        btnSubtask.Click += btnSubtask_Click;
        //
        // btnEditSubtask
        //
        btnEditSubtask = new Button
        {
            Location = new Point(759, 368),
            Name = "btnEditSubtask",
            Size = new Size(119, 28),
            TabIndex = 7,
            Text = "Изменить подзадачу"
        };
        btnEditSubtask.Click += btnEditSubtask_Click;
        //
        // btnDeleteSubtask
        //
        btnDeleteSubtask = new Button
        {
            Location = new Point(638, 402),
            Name = "btnDeleteSubtask",
            Size = new Size(240, 28),
            TabIndex = 15,
            Text = "Удалить подзадачу"
        };
        btnDeleteSubtask.Click += btnDeleteSubtask_Click;
        //
        // labelSort
        //
        labelSort = new Label
        {
            AutoSize = true,
            Location = new Point(12, 408),
            Name = "labelSort",
            Text = "Сортировка:"
        };
        //
        // btnSortName
        //
        btnSortName = new Button
        {
            Location = new Point(12, 430),
            Name = "btnSortName",
            Size = new Size(75, 26),
            TabIndex = 8,
            Text = "По имени"
        };
        btnSortName.Click += btnSortName_Click;
        //
        // btnSortPriority
        //
        btnSortPriority = new Button
        {
            Location = new Point(93, 430),
            Name = "btnSortPriority",
            Size = new Size(85, 26),
            TabIndex = 9,
            Text = "По приоритету"
        };
        btnSortPriority.Click += btnSortPriority_Click;
        //
        // btnSortCategory
        //
        btnSortCategory = new Button
        {
            Location = new Point(184, 430),
            Name = "btnSortCategory",
            Size = new Size(90, 26),
            TabIndex = 10,
            Text = "По категории"
        };
        btnSortCategory.Click += btnSortCategory_Click;
        //
        // btnSortDue
        //
        btnSortDue = new Button
        {
            Location = new Point(280, 430),
            Name = "btnSortDue",
            Size = new Size(75, 26),
            TabIndex = 11,
            Text = "По сроку"
        };
        btnSortDue.Click += btnSortDue_Click;
        //
        // btnSortCompleted
        //
        btnSortCompleted = new Button
        {
            Location = new Point(361, 430),
            Name = "btnSortCompleted",
            Size = new Size(95, 26),
            TabIndex = 12,
            Text = "По выполнению"
        };
        btnSortCompleted.Click += btnSortCompleted_Click;
        //
        // labelFilter
        //
        labelFilter = new Label
        {
            AutoSize = true,
            Location = new Point(12, 468),
            Name = "labelFilter",
            Text = "Фильтр по категории:"
        };
        //
        // comboFilter
        //
        comboFilter = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(12, 486),
            Name = "comboFilter",
            Size = new Size(180, 23),
            TabIndex = 13
        };
        comboFilter.SelectedIndexChanged += comboFilter_SelectedIndexChanged;
        //
        // btnCategoryColors
        //
        btnCategoryColors = new Button
        {
            Location = new Point(638, 436),
            Name = "btnCategoryColors",
            Size = new Size(240, 28),
            TabIndex = 14,
            Text = "Настроить цвета категорий"
        };
        btnCategoryColors.Click += btnCategoryColors_Click;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(894, 521);
        Controls.Add(gridTasks);
        Controls.Add(listSubtasks);
        Controls.Add(labelTasks);
        Controls.Add(labelSubtasks);
        Controls.Add(btnAdd);
        Controls.Add(btnEdit);
        Controls.Add(btnDelete);
        Controls.Add(btnMarkCompleted);
        Controls.Add(btnSubtask);
        Controls.Add(btnEditSubtask);
        Controls.Add(btnDeleteSubtask);
        Controls.Add(labelSort);
        Controls.Add(btnSortName);
        Controls.Add(btnSortPriority);
        Controls.Add(btnSortCategory);
        Controls.Add(btnSortDue);
        Controls.Add(btnSortCompleted);
        Controls.Add(labelFilter);
        Controls.Add(comboFilter);
        Controls.Add(btnCategoryColors);
        FormClosing += MainForm_FormClosing;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Список задач";
        ((System.ComponentModel.ISupportInitialize)gridTasks).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView gridTasks;
    private ListBox listSubtasks;
    private Label labelTasks;
    private Label labelSubtasks;
    private Button btnAdd;
    private Button btnEdit;
    private Button btnDelete;
    private Button btnMarkCompleted;
    private Button btnSubtask;
    private Button btnEditSubtask;
    private Label labelSort;
    private Button btnSortName;
    private Button btnSortPriority;
    private Button btnSortCategory;
    private Button btnSortDue;
    private Button btnSortCompleted;
    private Label labelFilter;
    private ComboBox comboFilter;
    private Button btnCategoryColors;
    private Button btnDeleteSubtask;
}
