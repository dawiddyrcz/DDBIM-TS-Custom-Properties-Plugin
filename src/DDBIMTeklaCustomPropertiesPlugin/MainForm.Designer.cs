namespace DDBIMTeklaCustomPropertiesPlugin
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.valueValue_label = new System.Windows.Forms.Label();
            this.listBox1 = new DDBIMTeklaCustomPropertiesPlugin.ListBoxWithAutosize();
            this.copy_button = new System.Windows.Forms.Button();
            this.name_textBox = new System.Windows.Forms.TextBox();
            this.description_textBox = new System.Windows.Forms.TextBox();
            this.valueText_label = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.list_tabPage = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.list_tabPage.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.structuresExtender.SetAttributeName(this.tableLayoutPanel1, null);
            this.structuresExtender.SetAttributeTypeName(this.tableLayoutPanel1, null);
            this.structuresExtender.SetBindPropertyName(this.tableLayoutPanel1, null);
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.Controls.Add(this.valueValue_label, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.listBox1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.copy_button, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.name_textBox, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.description_textBox, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.valueText_label, 1, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.Size = new System.Drawing.Size(571, 353);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // valueValue_label
            // 
            this.valueValue_label.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.structuresExtender.SetAttributeName(this.valueValue_label, null);
            this.structuresExtender.SetAttributeTypeName(this.valueValue_label, null);
            this.valueValue_label.AutoSize = true;
            this.structuresExtender.SetBindPropertyName(this.valueValue_label, null);
            this.tableLayoutPanel1.SetColumnSpan(this.valueValue_label, 2);
            this.valueValue_label.Location = new System.Drawing.Point(331, 333);
            this.valueValue_label.Margin = new System.Windows.Forms.Padding(20, 3, 3, 3);
            this.valueValue_label.Name = "valueValue_label";
            this.valueValue_label.Size = new System.Drawing.Size(17, 17);
            this.valueValue_label.TabIndex = 5;
            this.valueValue_label.Text = "...";
            // 
            // listBox1
            // 
            this.listBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.structuresExtender.SetAttributeName(this.listBox1, null);
            this.structuresExtender.SetAttributeTypeName(this.listBox1, null);
            this.structuresExtender.SetBindPropertyName(this.listBox1, null);
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 17;
            this.listBox1.Location = new System.Drawing.Point(0, 0);
            this.listBox1.Margin = new System.Windows.Forms.Padding(0);
            this.listBox1.MinimumSize = new System.Drawing.Size(150, 0);
            this.listBox1.Name = "listBox1";
            this.tableLayoutPanel1.SetRowSpan(this.listBox1, 3);
            this.listBox1.ScrollAlwaysVisible = true;
            this.listBox1.Size = new System.Drawing.Size(150, 344);
            this.listBox1.TabIndex = 0;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.ListBox1_SelectedIndexChanged);
            // 
            // copy_button
            // 
            this.copy_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.structuresExtender.SetAttributeName(this.copy_button, null);
            this.structuresExtender.SetAttributeTypeName(this.copy_button, null);
            this.copy_button.AutoSize = true;
            this.copy_button.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.structuresExtender.SetBindPropertyName(this.copy_button, null);
            this.copy_button.Location = new System.Drawing.Point(495, 1);
            this.copy_button.Margin = new System.Windows.Forms.Padding(1);
            this.copy_button.MinimumSize = new System.Drawing.Size(75, 0);
            this.copy_button.Name = "copy_button";
            this.copy_button.Size = new System.Drawing.Size(75, 27);
            this.copy_button.TabIndex = 1;
            this.copy_button.Text = "Copy";
            this.copy_button.UseVisualStyleBackColor = true;
            this.copy_button.Click += new System.EventHandler(this.Copy_button_Click);
            // 
            // name_textBox
            // 
            this.name_textBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.structuresExtender.SetAttributeName(this.name_textBox, null);
            this.structuresExtender.SetAttributeTypeName(this.name_textBox, null);
            this.structuresExtender.SetBindPropertyName(this.name_textBox, null);
            this.tableLayoutPanel1.SetColumnSpan(this.name_textBox, 2);
            this.name_textBox.Location = new System.Drawing.Point(151, 2);
            this.name_textBox.Margin = new System.Windows.Forms.Padding(1);
            this.name_textBox.Name = "name_textBox";
            this.name_textBox.ReadOnly = true;
            this.name_textBox.Size = new System.Drawing.Size(342, 25);
            this.name_textBox.TabIndex = 2;
            // 
            // description_textBox
            // 
            this.description_textBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.structuresExtender.SetAttributeName(this.description_textBox, null);
            this.structuresExtender.SetAttributeTypeName(this.description_textBox, null);
            this.structuresExtender.SetBindPropertyName(this.description_textBox, null);
            this.tableLayoutPanel1.SetColumnSpan(this.description_textBox, 3);
            this.description_textBox.Location = new System.Drawing.Point(153, 32);
            this.description_textBox.Multiline = true;
            this.description_textBox.Name = "description_textBox";
            this.description_textBox.ReadOnly = true;
            this.description_textBox.Size = new System.Drawing.Size(415, 295);
            this.description_textBox.TabIndex = 3;
            // 
            // valueText_label
            // 
            this.valueText_label.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.structuresExtender.SetAttributeName(this.valueText_label, null);
            this.structuresExtender.SetAttributeTypeName(this.valueText_label, null);
            this.valueText_label.AutoSize = true;
            this.structuresExtender.SetBindPropertyName(this.valueText_label, null);
            this.valueText_label.Location = new System.Drawing.Point(153, 333);
            this.valueText_label.Margin = new System.Windows.Forms.Padding(3);
            this.valueText_label.Name = "valueText_label";
            this.valueText_label.Size = new System.Drawing.Size(155, 17);
            this.valueText_label.TabIndex = 4;
            this.valueText_label.Text = "Value for selected object:";
            // 
            // tabControl1
            // 
            this.structuresExtender.SetAttributeName(this.tabControl1, null);
            this.structuresExtender.SetAttributeTypeName(this.tabControl1, null);
            this.structuresExtender.SetBindPropertyName(this.tabControl1, null);
            this.tabControl1.Controls.Add(this.list_tabPage);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(579, 383);
            this.tabControl1.TabIndex = 1;
            // 
            // list_tabPage
            // 
            this.structuresExtender.SetAttributeName(this.list_tabPage, null);
            this.structuresExtender.SetAttributeTypeName(this.list_tabPage, null);
            this.structuresExtender.SetBindPropertyName(this.list_tabPage, null);
            this.list_tabPage.Controls.Add(this.tableLayoutPanel1);
            this.list_tabPage.Location = new System.Drawing.Point(4, 26);
            this.list_tabPage.Margin = new System.Windows.Forms.Padding(0);
            this.list_tabPage.Name = "list_tabPage";
            this.list_tabPage.Size = new System.Drawing.Size(571, 353);
            this.list_tabPage.TabIndex = 0;
            this.list_tabPage.Text = "List";
            this.list_tabPage.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            this.structuresExtender.SetAttributeName(this, null);
            this.structuresExtender.SetAttributeTypeName(this, null);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.structuresExtender.SetBindPropertyName(this, null);
            this.ClientSize = new System.Drawing.Size(579, 383);
            this.Controls.Add(this.tabControl1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(595, 422);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DDBIM Custom Properties";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.list_tabPage.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private DDBIMTeklaCustomPropertiesPlugin.ListBoxWithAutosize listBox1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage list_tabPage;
        private System.Windows.Forms.Button copy_button;
        private System.Windows.Forms.TextBox name_textBox;
        private System.Windows.Forms.TextBox description_textBox;
        private System.Windows.Forms.Label valueText_label;
        private System.Windows.Forms.Label valueValue_label;
    }
}