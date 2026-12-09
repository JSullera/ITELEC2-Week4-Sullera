using Microsoft.Data.SqlClient;
using StudentCrud.Data;

namespace StudentCrud.Forms;

public sealed class StudentForm : Form
{
    private static readonly Color Ink = Color.FromArgb(29, 43, 61);
    private static readonly Color Muted = Color.FromArgb(105, 121, 139);
    private static readonly Color Canvas = Color.FromArgb(244, 247, 251);
    private static readonly Color Accent = Color.FromArgb(35, 112, 184);
    private static readonly Color Border = Color.FromArgb(222, 230, 238);

    private readonly StudentRepository _repository;
    private readonly TextBox _nameInput = new();
    private readonly ComboBox _courseInput = new();
    private readonly ComboBox _yearInput = new();
    private readonly DataGridView _studentsGrid = new();
    private readonly Label _statusLabel = new();
    private readonly Label _formHeading = new();
    private int? _selectedStudentId;

    public StudentForm(StudentRepository repository)
    {
        _repository = repository;

        Text = "Student Records | NTC BSIT";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(900, 600);
        Size = new Size(1120, 740);
        BackColor = Canvas;
        Font = new Font("Segoe UI", 10F);

        BuildLayout();
        Shown += (_, _) => RefreshStudents();
    }

    private void BuildLayout()
    {
        var page = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Canvas,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(26, 20, 26, 16)
        };
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
        page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        Controls.Add(page);

        var header = new Panel { Dock = DockStyle.Fill, BackColor = Canvas };
        var title = new Label
        {
            Text = "Student Records",
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 23F, FontStyle.Bold),
            ForeColor = Ink,
            Location = new Point(0, 2)
        };
        var subtitle = new Label
        {
            Text = "WEEK 4  /  CRUD MANAGEMENT",
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Muted,
            Location = new Point(3, 54)
        };
        header.Controls.Add(title);
        header.Controls.Add(subtitle);
        page.Controls.Add(header, 0, 0);

        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Canvas,
            Padding = new Padding(0, 4, 0, 4)
        };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 330));
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        page.Controls.Add(content, 0, 1);

        content.Controls.Add(BuildEditorCard(), 0, 0);
        content.Controls.Add(BuildListCard(), 1, 0);

        _statusLabel.Text = "Ready";
        _statusLabel.Dock = DockStyle.Fill;
        _statusLabel.ForeColor = Muted;
        _statusLabel.Font = new Font("Segoe UI", 9F);
        page.Controls.Add(_statusLabel, 0, 2);
    }

    private Control BuildEditorCard()
    {
        var card = CreateCard();
        card.Dock = DockStyle.Fill;
        card.Margin = new Padding(0, 0, 16, 0);

        var heading = new Label
        {
            Text = "Student details",
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold),
            ForeColor = Ink,
            Location = new Point(22, 22)
        };
        _formHeading.Text = "Add a new student";
        _formHeading.AutoSize = true;
        _formHeading.ForeColor = Muted;
        _formHeading.Font = new Font("Segoe UI", 9F);
        _formHeading.Location = new Point(24, 54);
        card.Controls.Add(heading);
        card.Controls.Add(_formHeading);

        AddFieldLabel(card, "FULL NAME", 92);
        _nameInput.Location = new Point(24, 116);
        _nameInput.Size = new Size(256, 34);
        _nameInput.MaxLength = 100;
        StyleInput(_nameInput);
        card.Controls.Add(_nameInput);

        AddFieldLabel(card, "COURSE", 166);
        _courseInput.Location = new Point(24, 190);
        _courseInput.Size = new Size(256, 34);
        _courseInput.DropDownStyle = ComboBoxStyle.DropDownList;
        _courseInput.Items.AddRange(["BSIT", "BSCS", "BSBA", "BSED"]);
        _courseInput.SelectedIndex = 0;
        StyleInput(_courseInput);
        card.Controls.Add(_courseInput);

        AddFieldLabel(card, "YEAR LEVEL", 240);
        _yearInput.Location = new Point(24, 264);
        _yearInput.Size = new Size(256, 34);
        _yearInput.DropDownStyle = ComboBoxStyle.DropDownList;
        _yearInput.Items.AddRange(["1", "2", "3", "4"]);
        _yearInput.SelectedIndex = 0;
        StyleInput(_yearInput);
        card.Controls.Add(_yearInput);

        var saveButton = CreateButton("Save student", Accent, Color.White);
        saveButton.Location = new Point(24, 326);
        saveButton.Size = new Size(256, 42);
        saveButton.Click += SaveStudent;
        card.Controls.Add(saveButton);

        var newButton = CreateButton("Clear / New", Color.FromArgb(235, 241, 247), Ink);
        newButton.Location = new Point(24, 378);
        newButton.Size = new Size(256, 40);
        newButton.Click += (_, _) => ClearEditor();
        card.Controls.Add(newButton);

        var hint = new Label
        {
            Text = "Select a row to edit it.\r\nApostrophes are supported.",
            AutoSize = true,
            ForeColor = Muted,
            Font = new Font("Segoe UI", 9F),
            Location = new Point(24, 438)
        };
        card.Controls.Add(hint);
        return card;
    }

    private Control BuildListCard()
    {
        var card = CreateCard();
        card.Dock = DockStyle.Fill;
        card.Margin = new Padding(0);
        card.Padding = new Padding(20);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.White,
            Margin = new Padding(0)
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        card.Controls.Add(layout);

        var header = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        var heading = new Label
        {
            Text = "All students",
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold),
            ForeColor = Ink,
            Location = new Point(0, 0)
        };
        var countLabel = new Label
        {
            Text = "Select a student to update or delete",
            AutoSize = true,
            ForeColor = Muted,
            Font = new Font("Segoe UI", 9F),
            Location = new Point(2, 32)
        };
        header.Controls.Add(heading);
        header.Controls.Add(countLabel);
        layout.Controls.Add(header, 0, 0);

        _studentsGrid.Dock = DockStyle.Fill;
        _studentsGrid.BackgroundColor = Color.White;
        _studentsGrid.BorderStyle = BorderStyle.None;
        _studentsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _studentsGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        _studentsGrid.EnableHeadersVisualStyles = false;
        _studentsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(239, 244, 249);
        _studentsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
        _studentsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _studentsGrid.ColumnHeadersHeight = 38;
        _studentsGrid.DefaultCellStyle.BackColor = Color.White;
        _studentsGrid.DefaultCellStyle.ForeColor = Ink;
        _studentsGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 239, 252);
        _studentsGrid.DefaultCellStyle.SelectionForeColor = Ink;
        _studentsGrid.DefaultCellStyle.Padding = new Padding(8, 3, 4, 3);
        _studentsGrid.RowTemplate.Height = 36;
        _studentsGrid.AllowUserToAddRows = false;
        _studentsGrid.AllowUserToDeleteRows = false;
        _studentsGrid.AllowUserToResizeRows = false;
        _studentsGrid.MultiSelect = false;
        _studentsGrid.ReadOnly = true;
        _studentsGrid.RowHeadersVisible = false;
        _studentsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _studentsGrid.AutoGenerateColumns = false;
        _studentsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(StudentRecord.StudentId),
            HeaderText = "ID",
            Width = 70
        });
        _studentsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(StudentRecord.FullName),
            HeaderText = "FULL NAME",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            MinimumWidth = 140
        });
        _studentsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(StudentRecord.Course),
            HeaderText = "COURSE",
            Width = 110
        });
        _studentsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(StudentRecord.YearLevel),
            HeaderText = "YEAR",
            Width = 85
        });
        _studentsGrid.SelectionChanged += StudentSelectionChanged;
        layout.Controls.Add(_studentsGrid, 0, 1);

        var actions = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        var deleteButton = CreateButton("Delete selected", Color.FromArgb(190, 62, 62), Color.White);
        deleteButton.Size = new Size(160, 40);
        deleteButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        deleteButton.Location = new Point(actions.Width - deleteButton.Width, 4);
        actions.Resize += (_, _) => deleteButton.Location = new Point(actions.ClientSize.Width - deleteButton.Width, 4);
        deleteButton.Click += DeleteSelected;
        actions.Controls.Add(deleteButton);
        layout.Controls.Add(actions, 0, 2);

        return card;
    }

    private void SaveStudent(object? sender, EventArgs e)
    {
        string fullName = _nameInput.Text.Trim();
        if (fullName.Length == 0)
        {
            ShowValidation("Enter a student name.", _nameInput);
            return;
        }

        if (fullName.Length > 100)
        {
            ShowValidation("Name must be 100 characters or fewer.", _nameInput);
            return;
        }

        if (_courseInput.SelectedItem is not string course)
        {
            ShowValidation("Choose a course from the list.", _courseInput);
            return;
        }

        if (_yearInput.SelectedItem is not string yearText ||
            !int.TryParse(yearText, out int yearLevel) || yearLevel is < 1 or > 4)
        {
            ShowValidation("Choose a year level from 1 through 4.", _yearInput);
            return;
        }

        var student = new StudentData(fullName, course, yearLevel);
        try
        {
            if (_selectedStudentId is int selectedId)
            {
                if (!_repository.Update(selectedId, student))
                {
                    ShowStatus("That student no longer exists. Refresh and select a row again.", true);
                    RefreshStudents();
                    return;
                }

                ShowStatus("Student updated successfully.");
            }
            else
            {
                int newId = _repository.Add(student);
                ShowStatus($"Student added successfully (ID {newId}).");
            }

            RefreshStudents();
            ClearEditor();
        }
        catch (SqlException exception)
        {
            ShowDatabaseError(exception);
        }
        catch (InvalidOperationException exception)
        {
            ShowStatus($"The operation could not be completed: {exception.Message}", true);
        }
    }

    private void DeleteSelected(object? sender, EventArgs e)
    {
        if (_selectedStudentId is not int studentId)
        {
            ShowStatus("Select a student row before deleting.", true);
            return;
        }

        DialogResult confirmation = MessageBox.Show(
            this,
            $"Delete student ID {studentId}? This cannot be undone.",
            "Confirm delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);
        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        try
        {
            if (!_repository.Delete(studentId))
            {
                ShowStatus("That student no longer exists.", true);
            }
            else
            {
                ShowStatus("Student deleted successfully.");
            }

            RefreshStudents();
            ClearEditor();
        }
        catch (SqlException exception)
        {
            ShowDatabaseError(exception);
        }
        catch (InvalidOperationException exception)
        {
            ShowStatus($"The operation could not be completed: {exception.Message}", true);
        }
    }

    private void RefreshStudents()
    {
        try
        {
            _studentsGrid.DataSource = _repository.GetAll().ToList();
            ShowStatus(_studentsGrid.Rows.Count == 0
                ? "No student records yet. Add one using the form."
                : $"Loaded {_studentsGrid.Rows.Count} student record(s).");
        }
        catch (SqlException exception)
        {
            _studentsGrid.DataSource = null;
            ShowDatabaseError(exception);
        }
    }

    private void StudentSelectionChanged(object? sender, EventArgs e)
    {
        if (_studentsGrid.CurrentRow?.DataBoundItem is not StudentRecord student)
        {
            return;
        }

        _selectedStudentId = student.StudentId;
        _nameInput.Text = student.FullName;
        _courseInput.SelectedItem = student.Course;
        _yearInput.SelectedItem = student.YearLevel.ToString();
        _formHeading.Text = $"Editing student ID {student.StudentId}";
    }

    private void ClearEditor()
    {
        _selectedStudentId = null;
        _studentsGrid.ClearSelection();
        _studentsGrid.CurrentCell = null;
        _nameInput.Clear();
        _courseInput.SelectedIndex = 0;
        _yearInput.SelectedIndex = 0;
        _formHeading.Text = "Add a new student";
        _nameInput.Focus();
    }

    private void ShowValidation(string message, Control control)
    {
        ShowStatus(message, true);
        control.Focus();
    }

    private void ShowStatus(string message, bool isError = false)
    {
        _statusLabel.Text = message;
        _statusLabel.ForeColor = isError ? Color.FromArgb(177, 52, 52) : Muted;
    }

    private void ShowDatabaseError(SqlException exception)
    {
        string message =
            $"Database operation failed (SQL error {exception.Number}). " +
            "Check that LocalDB is running and Database\\setup.sql has been executed. " +
            "Connection details are not shown.";
        ShowStatus(message, true);
        MessageBox.Show(this, message, "Database unavailable", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private static Panel CreateCard() => new()
    {
        BackColor = Color.White,
        Padding = new Padding(0),
        BorderStyle = BorderStyle.FixedSingle
    };

    private static void AddFieldLabel(Control parent, string text, int top)
    {
        parent.Controls.Add(new Label
        {
            Text = text,
            AutoSize = true,
            ForeColor = Muted,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            Location = new Point(25, top)
        });
    }

    private static void StyleInput(Control input)
    {
        input.Font = new Font("Segoe UI", 10F);
        input.BackColor = Color.White;
        input.ForeColor = Ink;
    }

    private static Button CreateButton(string text, Color backColor, Color foreColor) => new()
    {
        Text = text,
        FlatStyle = FlatStyle.Flat,
        BackColor = backColor,
        ForeColor = foreColor,
        Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
        Cursor = Cursors.Hand,
        UseVisualStyleBackColor = false
    };
}
