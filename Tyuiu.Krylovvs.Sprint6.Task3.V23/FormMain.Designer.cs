namespace Tyuiu.Krylovvs.Sprint6.Task3.V23
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBoxYslovie_KVS = new GroupBox();
            labelYslovie_KVS = new Label();
            groupBoxVvod_KVS = new GroupBox();
            groupBoxVivod_KVS = new GroupBox();
            buttonRez_KVS = new Button();
            buttonHelp_KVS = new Button();
            dataGridView1 = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridView2 = new DataGridView();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
            groupBoxVvod_KVS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // groupBoxYslovie_KVS
            // 
            groupBoxYslovie_KVS.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxYslovie_KVS.Location = new Point(15, 36);
            groupBoxYslovie_KVS.Margin = new Padding(2);
            groupBoxYslovie_KVS.Name = "groupBoxYslovie_KVS";
            groupBoxYslovie_KVS.Padding = new Padding(2);
            groupBoxYslovie_KVS.Size = new Size(345, 122);
            groupBoxYslovie_KVS.TabIndex = 0;
            groupBoxYslovie_KVS.TabStop = false;
            groupBoxYslovie_KVS.Text = "Дан массив 5 на 5 элементов. Выполнить сортировку по возрастанию во втором столбце.";
            // 
            // labelYslovie_KVS
            // 
            labelYslovie_KVS.AutoSize = true;
            labelYslovie_KVS.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelYslovie_KVS.Location = new Point(8, 5);
            labelYslovie_KVS.Margin = new Padding(2, 0, 2, 0);
            labelYslovie_KVS.Name = "labelYslovie_KVS";
            labelYslovie_KVS.Size = new Size(119, 32);
            labelYslovie_KVS.TabIndex = 2;
            labelYslovie_KVS.Text = "Условия:";
            // 
            // groupBoxVvod_KVS
            // 
            groupBoxVvod_KVS.Controls.Add(dataGridView1);
            groupBoxVvod_KVS.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxVvod_KVS.Location = new Point(15, 161);
            groupBoxVvod_KVS.Margin = new Padding(2);
            groupBoxVvod_KVS.Name = "groupBoxVvod_KVS";
            groupBoxVvod_KVS.Padding = new Padding(2);
            groupBoxVvod_KVS.Size = new Size(345, 248);
            groupBoxVvod_KVS.TabIndex = 1;
            groupBoxVvod_KVS.TabStop = false;
            groupBoxVvod_KVS.Text = "Ввод данных";
            // 
            // groupBoxVivod_KVS
            // 
            groupBoxVivod_KVS.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxVivod_KVS.Location = new Point(364, 161);
            groupBoxVivod_KVS.Margin = new Padding(2);
            groupBoxVivod_KVS.Name = "groupBoxVivod_KVS";
            groupBoxVivod_KVS.Padding = new Padding(2);
            groupBoxVivod_KVS.Size = new Size(372, 248);
            groupBoxVivod_KVS.TabIndex = 2;
            groupBoxVivod_KVS.TabStop = false;
            groupBoxVivod_KVS.Text = "Вывод данных";
            // 
            // buttonRez_KVS
            // 
            buttonRez_KVS.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonRez_KVS.Location = new Point(364, 225);
            buttonRez_KVS.Margin = new Padding(2);
            buttonRez_KVS.Name = "buttonRez_KVS";
            buttonRez_KVS.Size = new Size(188, 38);
            buttonRez_KVS.TabIndex = 3;
            buttonRez_KVS.Text = "Вычислить";
            buttonRez_KVS.UseVisualStyleBackColor = true;
            buttonRez_KVS.Click += buttonRez_KVS_Click;
            // 
            // buttonHelp_KVS
            // 
            buttonHelp_KVS.BackColor = SystemColors.Control;
            buttonHelp_KVS.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonHelp_KVS.Location = new Point(321, 225);
            buttonHelp_KVS.Margin = new Padding(2);
            buttonHelp_KVS.Name = "buttonHelp_KVS";
            buttonHelp_KVS.Size = new Size(38, 38);
            buttonHelp_KVS.TabIndex = 4;
            buttonHelp_KVS.Text = "?";
            buttonHelp_KVS.UseVisualStyleBackColor = false;
            buttonHelp_KVS.Click += buttonHelp_KVS_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.ColumnHeadersVisible = false;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5 });
            dataGridView1.Location = new Point(5, 23);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.Size = new Size(236, 130);
            dataGridView1.TabIndex = 5;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridView2
            // 
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.ColumnHeadersVisible = false;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8, dataGridViewTextBoxColumn9, dataGridViewTextBoxColumn10 });
            dataGridView2.Location = new Point(364, 268);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersVisible = false;
            dataGridView2.Size = new Size(236, 130);
            dataGridView2.TabIndex = 5;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            // 
            // dataGridViewTextBoxColumn9
            // 
            dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            // 
            // dataGridViewTextBoxColumn10
            // 
            dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(747, 420);
            Controls.Add(dataGridView2);
            Controls.Add(buttonHelp_KVS);
            Controls.Add(buttonRez_KVS);
            Controls.Add(groupBoxVivod_KVS);
            Controls.Add(groupBoxVvod_KVS);
            Controls.Add(labelYslovie_KVS);
            Controls.Add(groupBoxYslovie_KVS);
            Margin = new Padding(2);
            MaximizeBox = false;
            Name = "FormMain";
            Text = "Спринт 6 | Task 3 | Вариант 23";
            groupBoxVvod_KVS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxYslovie_KVS;
        private Label labelYslovie_KVS;
        private GroupBox groupBoxVvod_KVS;
        private GroupBox groupBoxVivod_KVS;
        private Button buttonRez_KVS;
        private Button buttonHelp_KVS;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridView dataGridView2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
    }
}
