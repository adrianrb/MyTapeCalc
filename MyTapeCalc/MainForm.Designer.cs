#nullable disable
namespace CalcTape.App;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel _body;
    private System.Windows.Forms.GroupBox _tapePanel;
    private System.Windows.Forms.ListView _tape;
    private System.Windows.Forms.ColumnHeader _tapeExpressionColumn;
    private System.Windows.Forms.ColumnHeader _tapeResultColumn;
    private System.Windows.Forms.TableLayoutPanel _keypadPanel;
    private System.Windows.Forms.Panel _displayPanel;
    private System.Windows.Forms.Label _expressionLabel;
    private System.Windows.Forms.TextBox _display;
    private System.Windows.Forms.TableLayoutPanel _buttonGrid;
    private System.Windows.Forms.Button Key_back;
    private System.Windows.Forms.Button Key_ce;
    private System.Windows.Forms.Button Key_clear;
    private System.Windows.Forms.Button Key_percent;
    private System.Windows.Forms.Button Key_open;
    private System.Windows.Forms.Button Key_close;
    private System.Windows.Forms.Button Key_div;
    private System.Windows.Forms.Button Key_mul;
    private System.Windows.Forms.Button Key_7;
    private System.Windows.Forms.Button Key_8;
    private System.Windows.Forms.Button Key_9;
    private System.Windows.Forms.Button Key_sub;
    private System.Windows.Forms.Button Key_4;
    private System.Windows.Forms.Button Key_5;
    private System.Windows.Forms.Button Key_6;
    private System.Windows.Forms.Button Key_add;
    private System.Windows.Forms.Button Key_1;
    private System.Windows.Forms.Button Key_2;
    private System.Windows.Forms.Button Key_3;
    private System.Windows.Forms.Button Key_equals;
    private System.Windows.Forms.Button Key_0;
    private System.Windows.Forms.Button Key_dot;
    private System.Windows.Forms.Button Key_sign;
    private System.Windows.Forms.Button Key_gt;
    private System.Windows.Forms.Button Key_memo;
    private System.Windows.Forms.Button Key_subtotal;
    private System.Windows.Forms.MenuStrip _menu;
    private System.Windows.Forms.ToolStripMenuItem MenuFile;
    private System.Windows.Forms.ToolStripMenuItem MenuSave;
    private System.Windows.Forms.ToolStripMenuItem MenuCopy;
    private System.Windows.Forms.ToolStripSeparator menuFileSeparator;
    private System.Windows.Forms.ToolStripMenuItem MenuExit;
    private System.Windows.Forms.ToolStripMenuItem MenuEdit;
    private System.Windows.Forms.ToolStripMenuItem MenuClearTape;
    private System.Windows.Forms.ToolStripMenuItem MenuAddMemo;
    private System.Windows.Forms.ToolStripSeparator menuEditSeparator;
    private System.Windows.Forms.ToolStripMenuItem MenuSettings;
    private System.Windows.Forms.ToolStripMenuItem MenuHelp;
    private System.Windows.Forms.ToolStripMenuItem MenuAbout;
    private System.Windows.Forms.StatusStrip _status;
    private System.Windows.Forms.ToolStripStatusLabel _statusLabel;
    private System.Windows.Forms.ToolStripStatusLabel _grandTotalLabel;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this._body = new System.Windows.Forms.Panel();
        this._tapePanel = new System.Windows.Forms.GroupBox();
        this._tape = new System.Windows.Forms.ListView();
        this._tapeExpressionColumn = new System.Windows.Forms.ColumnHeader();
        this._tapeResultColumn = new System.Windows.Forms.ColumnHeader();
        this._keypadPanel = new System.Windows.Forms.TableLayoutPanel();
        this._displayPanel = new System.Windows.Forms.Panel();
        this._expressionLabel = new System.Windows.Forms.Label();
        this._display = new System.Windows.Forms.TextBox();
        this._buttonGrid = new System.Windows.Forms.TableLayoutPanel();
        this.Key_back = new System.Windows.Forms.Button();
        this.Key_ce = new System.Windows.Forms.Button();
        this.Key_clear = new System.Windows.Forms.Button();
        this.Key_percent = new System.Windows.Forms.Button();
        this.Key_open = new System.Windows.Forms.Button();
        this.Key_close = new System.Windows.Forms.Button();
        this.Key_div = new System.Windows.Forms.Button();
        this.Key_mul = new System.Windows.Forms.Button();
        this.Key_7 = new System.Windows.Forms.Button();
        this.Key_8 = new System.Windows.Forms.Button();
        this.Key_9 = new System.Windows.Forms.Button();
        this.Key_sub = new System.Windows.Forms.Button();
        this.Key_4 = new System.Windows.Forms.Button();
        this.Key_5 = new System.Windows.Forms.Button();
        this.Key_6 = new System.Windows.Forms.Button();
        this.Key_add = new System.Windows.Forms.Button();
        this.Key_1 = new System.Windows.Forms.Button();
        this.Key_2 = new System.Windows.Forms.Button();
        this.Key_3 = new System.Windows.Forms.Button();
        this.Key_equals = new System.Windows.Forms.Button();
        this.Key_0 = new System.Windows.Forms.Button();
        this.Key_dot = new System.Windows.Forms.Button();
        this.Key_sign = new System.Windows.Forms.Button();
        this.Key_gt = new System.Windows.Forms.Button();
        this.Key_memo = new System.Windows.Forms.Button();
        this.Key_subtotal = new System.Windows.Forms.Button();
        this._menu = new System.Windows.Forms.MenuStrip();
        this.MenuFile = new System.Windows.Forms.ToolStripMenuItem();
        this.MenuSave = new System.Windows.Forms.ToolStripMenuItem();
        this.MenuCopy = new System.Windows.Forms.ToolStripMenuItem();
        this.menuFileSeparator = new System.Windows.Forms.ToolStripSeparator();
        this.MenuExit = new System.Windows.Forms.ToolStripMenuItem();
        this.MenuEdit = new System.Windows.Forms.ToolStripMenuItem();
        this.MenuClearTape = new System.Windows.Forms.ToolStripMenuItem();
        this.MenuAddMemo = new System.Windows.Forms.ToolStripMenuItem();
        this.menuEditSeparator = new System.Windows.Forms.ToolStripSeparator();
        this.MenuSettings = new System.Windows.Forms.ToolStripMenuItem();
        this.MenuHelp = new System.Windows.Forms.ToolStripMenuItem();
        this.MenuAbout = new System.Windows.Forms.ToolStripMenuItem();
        this._status = new System.Windows.Forms.StatusStrip();
        this._statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
        this._grandTotalLabel = new System.Windows.Forms.ToolStripStatusLabel();
        this._body.SuspendLayout();
        this._tapePanel.SuspendLayout();
        this._keypadPanel.SuspendLayout();
        this._displayPanel.SuspendLayout();
        this._buttonGrid.SuspendLayout();
        this._menu.SuspendLayout();
        this._status.SuspendLayout();
        this.SuspendLayout();
        // 
        // _body
        // 
        this._body.BackColor = System.Drawing.Color.White;
        this._body.Controls.Add(this._tapePanel);
        this._body.Controls.Add(this._keypadPanel);
        this._body.Dock = System.Windows.Forms.DockStyle.Fill;
        this._body.Location = new System.Drawing.Point(0, 24);
        this._body.Name = "RootLayout";
        this._body.Padding = new System.Windows.Forms.Padding(8);
        this._body.Size = new System.Drawing.Size(300, 554);
        this._body.TabIndex = 0;
        this._body.Resize += new System.EventHandler(this.RootLayout_Resize);
        // 
        // _tapePanel
        // 
        this._tapePanel.BackColor = System.Drawing.Color.White;
        this._tapePanel.Controls.Add(this._tape);
        this._tapePanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
        this._tapePanel.Location = new System.Drawing.Point(8, 8);
        this._tapePanel.Name = "TapePanel";
        this._tapePanel.Padding = new System.Windows.Forms.Padding(8);
        this._tapePanel.Size = new System.Drawing.Size(284, 150);
        this._tapePanel.TabIndex = 0;
        this._tapePanel.TabStop = false;
        this._tapePanel.Text = "Tape";
        // 
        // _tape
        // 
        this._tape.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(247)))));
        this._tape.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this._tapeExpressionColumn,
            this._tapeResultColumn});
        this._tape.Dock = System.Windows.Forms.DockStyle.Fill;
        this._tape.Font = new System.Drawing.Font("Consolas", 10F);
        this._tape.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
        this._tape.FullRowSelect = true;
        this._tape.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
        this._tape.HideSelection = false;
        this._tape.Location = new System.Drawing.Point(8, 23);
        this._tape.MultiSelect = false;
        this._tape.Name = "TapeList";
        this._tape.Size = new System.Drawing.Size(268, 119);
        this._tape.TabIndex = 0;
        this._tape.UseCompatibleStateImageBehavior = false;
        this._tape.View = System.Windows.Forms.View.Details;
        this._tape.Resize += new System.EventHandler(this.TapeList_Resize);
        // 
        // _tapeExpressionColumn
        // 
        this._tapeExpressionColumn.Text = "Expression";
        this._tapeExpressionColumn.Width = 300;
        // 
        // _tapeResultColumn
        // 
        this._tapeResultColumn.Text = "Result";
        this._tapeResultColumn.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        this._tapeResultColumn.Width = 120;
        // 
        // _keypadPanel
        // 
        this._keypadPanel.BackColor = System.Drawing.Color.White;
        this._keypadPanel.ColumnCount = 1;
        this._keypadPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this._keypadPanel.Controls.Add(this._displayPanel, 0, 0);
        this._keypadPanel.Controls.Add(this._buttonGrid, 0, 1);
        this._keypadPanel.Location = new System.Drawing.Point(8, 166);
        this._keypadPanel.Margin = new System.Windows.Forms.Padding(0);
        this._keypadPanel.Name = "KeypadPanel";
        this._keypadPanel.RowCount = 2;
        this._keypadPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 108F));
        this._keypadPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this._keypadPanel.Size = new System.Drawing.Size(284, 492);
        this._keypadPanel.TabIndex = 1;
        // 
        // _displayPanel
        // 
        this._displayPanel.BackColor = System.Drawing.Color.White;
        this._displayPanel.Controls.Add(this._display);
        this._displayPanel.Controls.Add(this._expressionLabel);
        this._displayPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this._displayPanel.Location = new System.Drawing.Point(0, 0);
        this._displayPanel.Margin = new System.Windows.Forms.Padding(0);
        this._displayPanel.Name = "DisplayPanel";
        this._displayPanel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
        this._displayPanel.Size = new System.Drawing.Size(284, 108);
        this._displayPanel.TabIndex = 0;
        // 
        // _expressionLabel
        // 
        this._expressionLabel.BackColor = System.Drawing.Color.White;
        this._expressionLabel.Dock = System.Windows.Forms.DockStyle.Top;
        this._expressionLabel.Font = new System.Drawing.Font("Consolas", 10F);
        this._expressionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
        this._expressionLabel.Location = new System.Drawing.Point(0, 0);
        this._expressionLabel.Name = "ExpressionLabel";
        this._expressionLabel.Size = new System.Drawing.Size(284, 26);
        this._expressionLabel.TabIndex = 1;
        this._expressionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // _display
        // 
        this._display.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
        this._display.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this._display.Dock = System.Windows.Forms.DockStyle.Fill;
        this._display.Font = new System.Drawing.Font("Consolas", 26F, System.Drawing.FontStyle.Bold);
        this._display.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(93)))), ((int)(((byte)(138)))));
        this._display.Location = new System.Drawing.Point(0, 26);
        this._display.Name = "Display";
        this._display.ReadOnly = true;
        this._display.Size = new System.Drawing.Size(284, 74);
        this._display.TabIndex = 0;
        this._display.TabStop = false;
        this._display.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        // 
        // _buttonGrid
        // 
        this._buttonGrid.BackColor = System.Drawing.Color.White;
        this._buttonGrid.ColumnCount = 4;
        this._buttonGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this._buttonGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this._buttonGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this._buttonGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this._buttonGrid.Controls.Add(this.Key_back, 0, 0);
        this._buttonGrid.Controls.Add(this.Key_ce, 1, 0);
        this._buttonGrid.Controls.Add(this.Key_clear, 2, 0);
        this._buttonGrid.Controls.Add(this.Key_percent, 3, 0);
        this._buttonGrid.Controls.Add(this.Key_open, 0, 1);
        this._buttonGrid.Controls.Add(this.Key_close, 1, 1);
        this._buttonGrid.Controls.Add(this.Key_div, 2, 1);
        this._buttonGrid.Controls.Add(this.Key_mul, 3, 1);
        this._buttonGrid.Controls.Add(this.Key_7, 0, 2);
        this._buttonGrid.Controls.Add(this.Key_8, 1, 2);
        this._buttonGrid.Controls.Add(this.Key_9, 2, 2);
        this._buttonGrid.Controls.Add(this.Key_sub, 3, 2);
        this._buttonGrid.Controls.Add(this.Key_4, 0, 3);
        this._buttonGrid.Controls.Add(this.Key_5, 1, 3);
        this._buttonGrid.Controls.Add(this.Key_6, 2, 3);
        this._buttonGrid.Controls.Add(this.Key_add, 3, 3);
        this._buttonGrid.Controls.Add(this.Key_1, 0, 4);
        this._buttonGrid.Controls.Add(this.Key_2, 1, 4);
        this._buttonGrid.Controls.Add(this.Key_3, 2, 4);
        this._buttonGrid.Controls.Add(this.Key_equals, 3, 4);
        this._buttonGrid.Controls.Add(this.Key_0, 0, 5);
        this._buttonGrid.Controls.Add(this.Key_dot, 1, 5);
        this._buttonGrid.Controls.Add(this.Key_sign, 2, 5);
        this._buttonGrid.Controls.Add(this.Key_gt, 3, 5);
        this._buttonGrid.Controls.Add(this.Key_memo, 0, 6);
        this._buttonGrid.Controls.Add(this.Key_subtotal, 2, 6);
        this._buttonGrid.Dock = System.Windows.Forms.DockStyle.Fill;
        this._buttonGrid.Location = new System.Drawing.Point(0, 108);
        this._buttonGrid.Margin = new System.Windows.Forms.Padding(0);
        this._buttonGrid.Name = "ButtonGrid";
        this._buttonGrid.RowCount = 7;
        this._buttonGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
        this._buttonGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
        this._buttonGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
        this._buttonGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
        this._buttonGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
        this._buttonGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
        this._buttonGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
        this._buttonGrid.Size = new System.Drawing.Size(284, 384);
        this._buttonGrid.TabIndex = 1;
        this._buttonGrid.SetColumnSpan(this.Key_memo, 2);
        this._buttonGrid.SetColumnSpan(this.Key_subtotal, 2);
        // 
        // Key_back
        // 
        this.Key_back.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_back.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_back.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_back.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_back.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_back.Location = new System.Drawing.Point(3, 3);
        this.Key_back.Margin = new System.Windows.Forms.Padding(3);
        this.Key_back.Name = "Key_back";
        this.Key_back.Size = new System.Drawing.Size(65, 49);
        this.Key_back.TabIndex = 0;
        this.Key_back.Tag = "back";
        this.Key_back.Text = "\u2190";
        this.Key_back.UseVisualStyleBackColor = false;
        this.Key_back.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_ce
        // 
        this.Key_ce.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_ce.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_ce.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_ce.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_ce.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_ce.Location = new System.Drawing.Point(74, 3);
        this.Key_ce.Margin = new System.Windows.Forms.Padding(3);
        this.Key_ce.Name = "Key_ce";
        this.Key_ce.Size = new System.Drawing.Size(65, 49);
        this.Key_ce.TabIndex = 1;
        this.Key_ce.Tag = "ce";
        this.Key_ce.Text = "CE";
        this.Key_ce.UseVisualStyleBackColor = false;
        this.Key_ce.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_clear
        // 
        this.Key_clear.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_clear.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_clear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_clear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_clear.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_clear.Location = new System.Drawing.Point(145, 3);
        this.Key_clear.Margin = new System.Windows.Forms.Padding(3);
        this.Key_clear.Name = "Key_clear";
        this.Key_clear.Size = new System.Drawing.Size(65, 49);
        this.Key_clear.TabIndex = 2;
        this.Key_clear.Tag = "clear";
        this.Key_clear.Text = "C";
        this.Key_clear.UseVisualStyleBackColor = false;
        this.Key_clear.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_percent
        // 
        this.Key_percent.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_percent.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_percent.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_percent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_percent.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_percent.Location = new System.Drawing.Point(216, 3);
        this.Key_percent.Margin = new System.Windows.Forms.Padding(3);
        this.Key_percent.Name = "Key_percent";
        this.Key_percent.Size = new System.Drawing.Size(65, 49);
        this.Key_percent.TabIndex = 3;
        this.Key_percent.Tag = "percent";
        this.Key_percent.Text = "%";
        this.Key_percent.UseVisualStyleBackColor = false;
        this.Key_percent.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_open
        // 
        this.Key_open.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_open.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_open.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_open.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_open.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_open.Location = new System.Drawing.Point(3, 58);
        this.Key_open.Margin = new System.Windows.Forms.Padding(3);
        this.Key_open.Name = "Key_open";
        this.Key_open.Size = new System.Drawing.Size(65, 49);
        this.Key_open.TabIndex = 4;
        this.Key_open.Tag = "open";
        this.Key_open.Text = "(";
        this.Key_open.UseVisualStyleBackColor = false;
        this.Key_open.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_close
        // 
        this.Key_close.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_close.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_close.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_close.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_close.Location = new System.Drawing.Point(74, 58);
        this.Key_close.Margin = new System.Windows.Forms.Padding(3);
        this.Key_close.Name = "Key_close";
        this.Key_close.Size = new System.Drawing.Size(65, 49);
        this.Key_close.TabIndex = 5;
        this.Key_close.Tag = "close";
        this.Key_close.Text = ")";
        this.Key_close.UseVisualStyleBackColor = false;
        this.Key_close.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_div
        // 
        this.Key_div.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(93)))), ((int)(((byte)(138)))));
        this.Key_div.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_div.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_div.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_div.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_div.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_div.ForeColor = System.Drawing.Color.White;
        this.Key_div.Location = new System.Drawing.Point(145, 58);
        this.Key_div.Margin = new System.Windows.Forms.Padding(3);
        this.Key_div.Name = "Key_div";
        this.Key_div.Size = new System.Drawing.Size(65, 49);
        this.Key_div.TabIndex = 6;
        this.Key_div.Tag = "div";
        this.Key_div.Text = "\u00f7";
        this.Key_div.UseVisualStyleBackColor = false;
        this.Key_div.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_mul
        // 
        this.Key_mul.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(93)))), ((int)(((byte)(138)))));
        this.Key_mul.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_mul.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_mul.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_mul.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_mul.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_mul.ForeColor = System.Drawing.Color.White;
        this.Key_mul.Location = new System.Drawing.Point(216, 58);
        this.Key_mul.Margin = new System.Windows.Forms.Padding(3);
        this.Key_mul.Name = "Key_mul";
        this.Key_mul.Size = new System.Drawing.Size(65, 49);
        this.Key_mul.TabIndex = 7;
        this.Key_mul.Tag = "mul";
        this.Key_mul.Text = "\u00d7";
        this.Key_mul.UseVisualStyleBackColor = false;
        this.Key_mul.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_7
        // 
        this.Key_7.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_7.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_7.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_7.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_7.Location = new System.Drawing.Point(3, 113);
        this.Key_7.Margin = new System.Windows.Forms.Padding(3);
        this.Key_7.Name = "Key_7";
        this.Key_7.Size = new System.Drawing.Size(65, 49);
        this.Key_7.TabIndex = 8;
        this.Key_7.Tag = "7";
        this.Key_7.Text = "7";
        this.Key_7.UseVisualStyleBackColor = false;
        this.Key_7.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_8
        // 
        this.Key_8.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_8.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_8.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_8.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_8.Location = new System.Drawing.Point(74, 113);
        this.Key_8.Margin = new System.Windows.Forms.Padding(3);
        this.Key_8.Name = "Key_8";
        this.Key_8.Size = new System.Drawing.Size(65, 49);
        this.Key_8.TabIndex = 9;
        this.Key_8.Tag = "8";
        this.Key_8.Text = "8";
        this.Key_8.UseVisualStyleBackColor = false;
        this.Key_8.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_9
        // 
        this.Key_9.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_9.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_9.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_9.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_9.Location = new System.Drawing.Point(145, 113);
        this.Key_9.Margin = new System.Windows.Forms.Padding(3);
        this.Key_9.Name = "Key_9";
        this.Key_9.Size = new System.Drawing.Size(65, 49);
        this.Key_9.TabIndex = 10;
        this.Key_9.Tag = "9";
        this.Key_9.Text = "9";
        this.Key_9.UseVisualStyleBackColor = false;
        this.Key_9.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_sub
        // 
        this.Key_sub.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(93)))), ((int)(((byte)(138)))));
        this.Key_sub.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_sub.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_sub.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_sub.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_sub.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_sub.ForeColor = System.Drawing.Color.White;
        this.Key_sub.Location = new System.Drawing.Point(216, 113);
        this.Key_sub.Margin = new System.Windows.Forms.Padding(3);
        this.Key_sub.Name = "Key_sub";
        this.Key_sub.Size = new System.Drawing.Size(65, 49);
        this.Key_sub.TabIndex = 11;
        this.Key_sub.Tag = "sub";
        this.Key_sub.Text = "\u2212";
        this.Key_sub.UseVisualStyleBackColor = false;
        this.Key_sub.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_4
        // 
        this.Key_4.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_4.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_4.Location = new System.Drawing.Point(3, 168);
        this.Key_4.Margin = new System.Windows.Forms.Padding(3);
        this.Key_4.Name = "Key_4";
        this.Key_4.Size = new System.Drawing.Size(65, 49);
        this.Key_4.TabIndex = 12;
        this.Key_4.Tag = "4";
        this.Key_4.Text = "4";
        this.Key_4.UseVisualStyleBackColor = false;
        this.Key_4.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_5
        // 
        this.Key_5.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_5.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_5.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_5.Location = new System.Drawing.Point(74, 168);
        this.Key_5.Margin = new System.Windows.Forms.Padding(3);
        this.Key_5.Name = "Key_5";
        this.Key_5.Size = new System.Drawing.Size(65, 49);
        this.Key_5.TabIndex = 13;
        this.Key_5.Tag = "5";
        this.Key_5.Text = "5";
        this.Key_5.UseVisualStyleBackColor = false;
        this.Key_5.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_6
        // 
        this.Key_6.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_6.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_6.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_6.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_6.Location = new System.Drawing.Point(145, 168);
        this.Key_6.Margin = new System.Windows.Forms.Padding(3);
        this.Key_6.Name = "Key_6";
        this.Key_6.Size = new System.Drawing.Size(65, 49);
        this.Key_6.TabIndex = 14;
        this.Key_6.Tag = "6";
        this.Key_6.Text = "6";
        this.Key_6.UseVisualStyleBackColor = false;
        this.Key_6.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_add
        // 
        this.Key_add.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(93)))), ((int)(((byte)(138)))));
        this.Key_add.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_add.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_add.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_add.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_add.ForeColor = System.Drawing.Color.White;
        this.Key_add.Location = new System.Drawing.Point(216, 168);
        this.Key_add.Margin = new System.Windows.Forms.Padding(3);
        this.Key_add.Name = "Key_add";
        this.Key_add.Size = new System.Drawing.Size(65, 49);
        this.Key_add.TabIndex = 15;
        this.Key_add.Tag = "add";
        this.Key_add.Text = "+";
        this.Key_add.UseVisualStyleBackColor = false;
        this.Key_add.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_1
        // 
        this.Key_1.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_1.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_1.Location = new System.Drawing.Point(3, 223);
        this.Key_1.Margin = new System.Windows.Forms.Padding(3);
        this.Key_1.Name = "Key_1";
        this.Key_1.Size = new System.Drawing.Size(65, 49);
        this.Key_1.TabIndex = 16;
        this.Key_1.Tag = "1";
        this.Key_1.Text = "1";
        this.Key_1.UseVisualStyleBackColor = false;
        this.Key_1.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_2
        // 
        this.Key_2.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_2.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_2.Location = new System.Drawing.Point(74, 223);
        this.Key_2.Margin = new System.Windows.Forms.Padding(3);
        this.Key_2.Name = "Key_2";
        this.Key_2.Size = new System.Drawing.Size(65, 49);
        this.Key_2.TabIndex = 17;
        this.Key_2.Tag = "2";
        this.Key_2.Text = "2";
        this.Key_2.UseVisualStyleBackColor = false;
        this.Key_2.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_3
        // 
        this.Key_3.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_3.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_3.Location = new System.Drawing.Point(145, 223);
        this.Key_3.Margin = new System.Windows.Forms.Padding(3);
        this.Key_3.Name = "Key_3";
        this.Key_3.Size = new System.Drawing.Size(65, 49);
        this.Key_3.TabIndex = 18;
        this.Key_3.Tag = "3";
        this.Key_3.Text = "3";
        this.Key_3.UseVisualStyleBackColor = false;
        this.Key_3.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_equals
        // 
        this.Key_equals.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(93)))), ((int)(((byte)(138)))));
        this.Key_equals.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_equals.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_equals.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_equals.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_equals.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_equals.ForeColor = System.Drawing.Color.White;
        this.Key_equals.Location = new System.Drawing.Point(216, 223);
        this.Key_equals.Margin = new System.Windows.Forms.Padding(3);
        this.Key_equals.Name = "Key_equals";
        this.Key_equals.Size = new System.Drawing.Size(65, 49);
        this.Key_equals.TabIndex = 19;
        this.Key_equals.Tag = "equals";
        this.Key_equals.Text = "=";
        this.Key_equals.UseVisualStyleBackColor = false;
        this.Key_equals.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_0
        // 
        this.Key_0.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_0.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_0.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_0.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_0.Location = new System.Drawing.Point(3, 278);
        this.Key_0.Margin = new System.Windows.Forms.Padding(3);
        this.Key_0.Name = "Key_0";
        this.Key_0.Size = new System.Drawing.Size(65, 49);
        this.Key_0.TabIndex = 20;
        this.Key_0.Tag = "0";
        this.Key_0.Text = "0";
        this.Key_0.UseVisualStyleBackColor = false;
        this.Key_0.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_dot
        // 
        this.Key_dot.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_dot.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_dot.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_dot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_dot.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_dot.Location = new System.Drawing.Point(74, 278);
        this.Key_dot.Margin = new System.Windows.Forms.Padding(3);
        this.Key_dot.Name = "Key_.";
        this.Key_dot.Size = new System.Drawing.Size(65, 49);
        this.Key_dot.TabIndex = 21;
        this.Key_dot.Tag = ".";
        this.Key_dot.Text = ".";
        this.Key_dot.UseVisualStyleBackColor = false;
        this.Key_dot.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_sign
        // 
        this.Key_sign.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_sign.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_sign.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_sign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_sign.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_sign.Location = new System.Drawing.Point(145, 278);
        this.Key_sign.Margin = new System.Windows.Forms.Padding(3);
        this.Key_sign.Name = "Key_sign";
        this.Key_sign.Size = new System.Drawing.Size(65, 49);
        this.Key_sign.TabIndex = 22;
        this.Key_sign.Tag = "sign";
        this.Key_sign.Text = "\u00b1";
        this.Key_sign.UseVisualStyleBackColor = false;
        this.Key_sign.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_gt
        // 
        this.Key_gt.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_gt.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_gt.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_gt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_gt.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_gt.Location = new System.Drawing.Point(216, 278);
        this.Key_gt.Margin = new System.Windows.Forms.Padding(3);
        this.Key_gt.Name = "Key_gt";
        this.Key_gt.Size = new System.Drawing.Size(65, 49);
        this.Key_gt.TabIndex = 23;
        this.Key_gt.Tag = "gt";
        this.Key_gt.Text = "GT";
        this.Key_gt.UseVisualStyleBackColor = false;
        this.Key_gt.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_memo
        // 
        this.Key_memo.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_memo.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_memo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_memo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_memo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_memo.Location = new System.Drawing.Point(3, 333);
        this.Key_memo.Margin = new System.Windows.Forms.Padding(3);
        this.Key_memo.Name = "Key_memo";
        this.Key_memo.Size = new System.Drawing.Size(136, 48);
        this.Key_memo.TabIndex = 24;
        this.Key_memo.Tag = "memo";
        this.Key_memo.Text = "Memo";
        this.Key_memo.UseVisualStyleBackColor = false;
        this.Key_memo.Click += new System.EventHandler(this.KeypadClick);
        // 
        // Key_subtotal
        // 
        this.Key_subtotal.Cursor = System.Windows.Forms.Cursors.Hand;
        this.Key_subtotal.Dock = System.Windows.Forms.DockStyle.Fill;
        this.Key_subtotal.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(226)))));
        this.Key_subtotal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.Key_subtotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.Key_subtotal.Location = new System.Drawing.Point(145, 333);
        this.Key_subtotal.Margin = new System.Windows.Forms.Padding(3);
        this.Key_subtotal.Name = "Key_subtotal";
        this.Key_subtotal.Size = new System.Drawing.Size(136, 48);
        this.Key_subtotal.TabIndex = 25;
        this.Key_subtotal.Tag = "subtotal";
        this.Key_subtotal.Text = "Subtotal";
        this.Key_subtotal.UseVisualStyleBackColor = false;
        this.Key_subtotal.Click += new System.EventHandler(this.KeypadClick);
        // 
        // _menu
        // 
        this._menu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(247)))), ((int)(((byte)(247)))));
        this._menu.Font = new System.Drawing.Font("Segoe UI", 9F);
        this._menu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
        this._menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuFile,
            this.MenuEdit,
            this.MenuHelp});
        this._menu.Location = new System.Drawing.Point(0, 0);
        this._menu.Name = "MainMenu";
        this._menu.Size = new System.Drawing.Size(300, 24);
        this._menu.TabIndex = 1;
        // 
        // MenuFile
        // 
        this.MenuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuSave,
            this.MenuCopy,
            this.menuFileSeparator,
            this.MenuExit});
        this.MenuFile.Name = "MenuFile";
        this.MenuFile.Size = new System.Drawing.Size(37, 20);
        this.MenuFile.Text = "&File";
        // 
        // MenuSave
        // 
        this.MenuSave.Name = "MenuSave";
        this.MenuSave.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
        this.MenuSave.Size = new System.Drawing.Size(194, 22);
        this.MenuSave.Text = "&Save tape...";
        this.MenuSave.Click += new System.EventHandler(this.MenuSave_Click);
        // 
        // MenuCopy
        // 
        this.MenuCopy.Name = "MenuCopy";
        this.MenuCopy.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
        this.MenuCopy.Size = new System.Drawing.Size(194, 22);
        this.MenuCopy.Text = "&Copy tape";
        this.MenuCopy.Click += new System.EventHandler(this.MenuCopy_Click);
        // 
        // menuFileSeparator
        // 
        this.menuFileSeparator.Name = "menuFileSeparator";
        this.menuFileSeparator.Size = new System.Drawing.Size(191, 6);
        // 
        // MenuExit
        // 
        this.MenuExit.Name = "MenuExit";
        this.MenuExit.Size = new System.Drawing.Size(194, 22);
        this.MenuExit.Text = "E&xit";
        this.MenuExit.Click += new System.EventHandler(this.MenuExit_Click);
        // 
        // MenuEdit
        // 
        this.MenuEdit.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuClearTape,
            this.MenuAddMemo,
            this.menuEditSeparator,
            this.MenuSettings});
        this.MenuEdit.Name = "MenuEdit";
        this.MenuEdit.Size = new System.Drawing.Size(39, 20);
        this.MenuEdit.Text = "&Edit";
        // 
        // MenuClearTape
        // 
        this.MenuClearTape.Name = "MenuClearTape";
        this.MenuClearTape.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Delete)));
        this.MenuClearTape.Size = new System.Drawing.Size(194, 22);
        this.MenuClearTape.Text = "&Clear tape";
        this.MenuClearTape.Click += new System.EventHandler(this.MenuClearTape_Click);
        // 
        // MenuAddMemo
        // 
        this.MenuAddMemo.Name = "MenuAddMemo";
        this.MenuAddMemo.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.M)));
        this.MenuAddMemo.Size = new System.Drawing.Size(194, 22);
        this.MenuAddMemo.Text = "Add &memo...";
        this.MenuAddMemo.Click += new System.EventHandler(this.MenuAddMemo_Click);
        // 
        // menuEditSeparator
        // 
        this.menuEditSeparator.Name = "menuEditSeparator";
        this.menuEditSeparator.Size = new System.Drawing.Size(191, 6);
        // 
        // MenuSettings
        // 
        this.MenuSettings.Name = "MenuSettings";
        this.MenuSettings.ShortcutKeyDisplayString = "Ctrl+,";
        this.MenuSettings.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Oemcomma)));
        this.MenuSettings.Size = new System.Drawing.Size(194, 22);
        this.MenuSettings.Text = "&Settings...";
        this.MenuSettings.Click += new System.EventHandler(this.MenuSettings_Click);
        // 
        // MenuHelp
        // 
        this.MenuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuAbout});
        this.MenuHelp.Name = "MenuHelp";
        this.MenuHelp.Size = new System.Drawing.Size(44, 20);
        this.MenuHelp.Text = "&Help";
        // 
        // MenuAbout
        // 
        this.MenuAbout.Name = "MenuAbout";
        this.MenuAbout.Size = new System.Drawing.Size(194, 22);
        this.MenuAbout.Text = "&About";
        this.MenuAbout.Click += new System.EventHandler(this.MenuAbout_Click);
        // 
        // _status
        // 
        this._status.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(247)))), ((int)(((byte)(247)))));
        this._status.Font = new System.Drawing.Font("Segoe UI", 9F);
        this._status.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
        this._status.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._statusLabel,
            this._grandTotalLabel});
        this._status.Location = new System.Drawing.Point(0, 578);
        this._status.Name = "MainStatus";
        this._status.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
        this._status.Size = new System.Drawing.Size(300, 22);
        this._status.SizingGrip = false;
        this._status.TabIndex = 2;
        // 
        // _statusLabel
        // 
        this._statusLabel.Name = "StatusLabel";
        this._statusLabel.Size = new System.Drawing.Size(153, 17);
        this._statusLabel.Spring = true;
        this._statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // _grandTotalLabel
        // 
        this._grandTotalLabel.Name = "GrandTotalLabel";
        this._grandTotalLabel.Size = new System.Drawing.Size(132, 17);
        this._grandTotalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // MainForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(300, 600);
        this.Controls.Add(this._body);
        this.Controls.Add(this._status);
        this.Controls.Add(this._menu);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
        this.KeyPreview = true;
        this.MainMenuStrip = this._menu;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "MyTapeCalc";
        this._body.ResumeLayout(false);
        this._tapePanel.ResumeLayout(false);
        this._keypadPanel.ResumeLayout(false);
        this._displayPanel.ResumeLayout(false);
        this._displayPanel.PerformLayout();
        this._buttonGrid.ResumeLayout(false);
        this._menu.ResumeLayout(false);
        this._menu.PerformLayout();
        this._status.ResumeLayout(false);
        this._status.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
