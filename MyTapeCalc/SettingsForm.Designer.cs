#nullable disable
namespace CalcTape.App;

partial class SettingsForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.GroupBox ThemeGroup;
    private System.Windows.Forms.RadioButton Theme_System;
    private System.Windows.Forms.RadioButton Theme_Light;
    private System.Windows.Forms.RadioButton Theme_Dark;
    private System.Windows.Forms.GroupBox TapeGroup;
    private System.Windows.Forms.RadioButton Tape_Left;
    private System.Windows.Forms.RadioButton Tape_Top;
    private System.Windows.Forms.GroupBox SizeGroup;
    private System.Windows.Forms.RadioButton Size_Small;
    private System.Windows.Forms.RadioButton Size_Medium;
    private System.Windows.Forms.RadioButton Size_Large;
    private System.Windows.Forms.CheckBox AlwaysVisible;
    private System.Windows.Forms.GroupBox LanguageGroup;
    private System.Windows.Forms.ComboBox _language;
    private System.Windows.Forms.CheckBox SpeakResults;
    private System.Windows.Forms.Button CloseSettings;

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
        this.ThemeGroup = new System.Windows.Forms.GroupBox();
        this.Theme_System = new System.Windows.Forms.RadioButton();
        this.Theme_Light = new System.Windows.Forms.RadioButton();
        this.Theme_Dark = new System.Windows.Forms.RadioButton();
        this.TapeGroup = new System.Windows.Forms.GroupBox();
        this.Tape_Left = new System.Windows.Forms.RadioButton();
        this.Tape_Top = new System.Windows.Forms.RadioButton();
        this.SizeGroup = new System.Windows.Forms.GroupBox();
        this.Size_Small = new System.Windows.Forms.RadioButton();
        this.Size_Medium = new System.Windows.Forms.RadioButton();
        this.Size_Large = new System.Windows.Forms.RadioButton();
        this.AlwaysVisible = new System.Windows.Forms.CheckBox();
        this.LanguageGroup = new System.Windows.Forms.GroupBox();
        this._language = new System.Windows.Forms.ComboBox();
        this.SpeakResults = new System.Windows.Forms.CheckBox();
        this.CloseSettings = new System.Windows.Forms.Button();
        this.ThemeGroup.SuspendLayout();
        this.TapeGroup.SuspendLayout();
        this.SizeGroup.SuspendLayout();
        this.LanguageGroup.SuspendLayout();
        this.SuspendLayout();
        // 
        // ThemeGroup
        // 
        this.ThemeGroup.Controls.Add(this.Theme_System);
        this.ThemeGroup.Controls.Add(this.Theme_Light);
        this.ThemeGroup.Controls.Add(this.Theme_Dark);
        this.ThemeGroup.Location = new System.Drawing.Point(12, 12);
        this.ThemeGroup.Name = "ThemeGroup";
        this.ThemeGroup.Size = new System.Drawing.Size(336, 96);
        this.ThemeGroup.TabIndex = 0;
        this.ThemeGroup.TabStop = false;
        this.ThemeGroup.Text = "Theme";
        // 
        // Theme_System
        // 
        this.Theme_System.AutoSize = true;
        this.Theme_System.Location = new System.Drawing.Point(14, 24);
        this.Theme_System.Name = "Theme_System";
        this.Theme_System.Size = new System.Drawing.Size(68, 19);
        this.Theme_System.TabIndex = 0;
        this.Theme_System.Text = "System";
        this.Theme_System.UseVisualStyleBackColor = true;
        this.Theme_System.CheckedChanged += new System.EventHandler(this.ThemeCheckedChanged);
        // 
        // Theme_Light
        // 
        this.Theme_Light.AutoSize = true;
        this.Theme_Light.Location = new System.Drawing.Point(14, 48);
        this.Theme_Light.Name = "Theme_Light";
        this.Theme_Light.Size = new System.Drawing.Size(55, 19);
        this.Theme_Light.TabIndex = 1;
        this.Theme_Light.Text = "Light";
        this.Theme_Light.UseVisualStyleBackColor = true;
        this.Theme_Light.CheckedChanged += new System.EventHandler(this.ThemeCheckedChanged);
        // 
        // Theme_Dark
        // 
        this.Theme_Dark.AutoSize = true;
        this.Theme_Dark.Location = new System.Drawing.Point(14, 72);
        this.Theme_Dark.Name = "Theme_Dark";
        this.Theme_Dark.Size = new System.Drawing.Size(52, 19);
        this.Theme_Dark.TabIndex = 2;
        this.Theme_Dark.Text = "Dark";
        this.Theme_Dark.UseVisualStyleBackColor = true;
        this.Theme_Dark.CheckedChanged += new System.EventHandler(this.ThemeCheckedChanged);
        // 
        // TapeGroup
        // 
        this.TapeGroup.Controls.Add(this.Tape_Left);
        this.TapeGroup.Controls.Add(this.Tape_Top);
        this.TapeGroup.Location = new System.Drawing.Point(12, 116);
        this.TapeGroup.Name = "TapeGroup";
        this.TapeGroup.Size = new System.Drawing.Size(160, 76);
        this.TapeGroup.TabIndex = 1;
        this.TapeGroup.TabStop = false;
        this.TapeGroup.Text = "Tape";
        // 
        // Tape_Left
        // 
        this.Tape_Left.AutoSize = true;
        this.Tape_Left.Location = new System.Drawing.Point(14, 24);
        this.Tape_Left.Name = "Tape_Left";
        this.Tape_Left.Size = new System.Drawing.Size(45, 19);
        this.Tape_Left.TabIndex = 0;
        this.Tape_Left.Text = "Left";
        this.Tape_Left.UseVisualStyleBackColor = true;
        this.Tape_Left.CheckedChanged += new System.EventHandler(this.TapeCheckedChanged);
        // 
        // Tape_Top
        // 
        this.Tape_Top.AutoSize = true;
        this.Tape_Top.Location = new System.Drawing.Point(14, 48);
        this.Tape_Top.Name = "Tape_Top";
        this.Tape_Top.Size = new System.Drawing.Size(46, 19);
        this.Tape_Top.TabIndex = 1;
        this.Tape_Top.Text = "Top";
        this.Tape_Top.UseVisualStyleBackColor = true;
        this.Tape_Top.CheckedChanged += new System.EventHandler(this.TapeCheckedChanged);
        // 
        // SizeGroup
        // 
        this.SizeGroup.Controls.Add(this.Size_Small);
        this.SizeGroup.Controls.Add(this.Size_Medium);
        this.SizeGroup.Controls.Add(this.Size_Large);
        this.SizeGroup.Location = new System.Drawing.Point(12, 200);
        this.SizeGroup.Name = "SizeGroup";
        this.SizeGroup.Size = new System.Drawing.Size(336, 96);
        this.SizeGroup.TabIndex = 2;
        this.SizeGroup.TabStop = false;
        this.SizeGroup.Text = "Size";
        // 
        // Size_Small
        // 
        this.Size_Small.AutoSize = true;
        this.Size_Small.Location = new System.Drawing.Point(14, 24);
        this.Size_Small.Name = "Size_Small";
        this.Size_Small.Size = new System.Drawing.Size(54, 19);
        this.Size_Small.TabIndex = 0;
        this.Size_Small.Text = "Small";
        this.Size_Small.UseVisualStyleBackColor = true;
        this.Size_Small.CheckedChanged += new System.EventHandler(this.SizeCheckedChanged);
        // 
        // Size_Medium
        // 
        this.Size_Medium.AutoSize = true;
        this.Size_Medium.Location = new System.Drawing.Point(14, 48);
        this.Size_Medium.Name = "Size_Medium";
        this.Size_Medium.Size = new System.Drawing.Size(69, 19);
        this.Size_Medium.TabIndex = 1;
        this.Size_Medium.Text = "Medium";
        this.Size_Medium.UseVisualStyleBackColor = true;
        this.Size_Medium.CheckedChanged += new System.EventHandler(this.SizeCheckedChanged);
        // 
        // Size_Large
        // 
        this.Size_Large.AutoSize = true;
        this.Size_Large.Location = new System.Drawing.Point(14, 72);
        this.Size_Large.Name = "Size_Large";
        this.Size_Large.Size = new System.Drawing.Size(54, 19);
        this.Size_Large.TabIndex = 2;
        this.Size_Large.Text = "Large";
        this.Size_Large.UseVisualStyleBackColor = true;
        this.Size_Large.CheckedChanged += new System.EventHandler(this.SizeCheckedChanged);
        // 
        // AlwaysVisible
        // 
        this.AlwaysVisible.AutoSize = true;
        this.AlwaysVisible.Location = new System.Drawing.Point(12, 304);
        this.AlwaysVisible.Name = "AlwaysVisible";
        this.AlwaysVisible.Size = new System.Drawing.Size(94, 19);
        this.AlwaysVisible.TabIndex = 3;
        this.AlwaysVisible.Text = "Always visible";
        this.AlwaysVisible.UseVisualStyleBackColor = true;
        this.AlwaysVisible.CheckedChanged += new System.EventHandler(this.AlwaysVisible_CheckedChanged);
        // 
        // LanguageGroup
        // 
        this.LanguageGroup.Controls.Add(this._language);
        this.LanguageGroup.Location = new System.Drawing.Point(12, 328);
        this.LanguageGroup.Name = "LanguageGroup";
        this.LanguageGroup.Size = new System.Drawing.Size(336, 64);
        this.LanguageGroup.TabIndex = 4;
        this.LanguageGroup.TabStop = false;
        this.LanguageGroup.Text = "Language";
        // 
        // _language
        // 
        this._language.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._language.FormattingEnabled = true;
        this._language.Location = new System.Drawing.Point(14, 26);
        this._language.Name = "Language";
        this._language.Size = new System.Drawing.Size(306, 23);
        this._language.TabIndex = 0;
        this._language.SelectedIndexChanged += new System.EventHandler(this.Language_SelectedIndexChanged);
        // 
        // SpeakResults
        // 
        this.SpeakResults.AutoSize = true;
        this.SpeakResults.Location = new System.Drawing.Point(14, 400);
        this.SpeakResults.Name = "SpeakResults";
        this.SpeakResults.Size = new System.Drawing.Size(95, 19);
        this.SpeakResults.TabIndex = 5;
        this.SpeakResults.Text = "Speak results";
        this.SpeakResults.UseVisualStyleBackColor = true;
        this.SpeakResults.CheckedChanged += new System.EventHandler(this.SpeakResults_CheckedChanged);
        // 
        // CloseSettings
        // 
        this.CloseSettings.DialogResult = System.Windows.Forms.DialogResult.OK;
        this.CloseSettings.Location = new System.Drawing.Point(273, 432);
        this.CloseSettings.Name = "CloseSettings";
        this.CloseSettings.Size = new System.Drawing.Size(75, 23);
        this.CloseSettings.TabIndex = 6;
        this.CloseSettings.Text = "Close";
        this.CloseSettings.UseVisualStyleBackColor = true;
        // 
        // SettingsForm
        // 
        this.AcceptButton = this.CloseSettings;
        this.CancelButton = this.CloseSettings;
        this.ClientSize = new System.Drawing.Size(360, 472);
        this.Controls.Add(this.ThemeGroup);
        this.Controls.Add(this.TapeGroup);
        this.Controls.Add(this.AlwaysVisible);
        this.Controls.Add(this.SizeGroup);
        this.Controls.Add(this.LanguageGroup);
        this.Controls.Add(this.SpeakResults);
        this.Controls.Add(this.CloseSettings);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "SettingsForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Settings";
        this.ThemeGroup.ResumeLayout(false);
        this.ThemeGroup.PerformLayout();
        this.TapeGroup.ResumeLayout(false);
        this.TapeGroup.PerformLayout();
        this.SizeGroup.ResumeLayout(false);
        this.SizeGroup.PerformLayout();
        this.LanguageGroup.ResumeLayout(false);
        this.LanguageGroup.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
