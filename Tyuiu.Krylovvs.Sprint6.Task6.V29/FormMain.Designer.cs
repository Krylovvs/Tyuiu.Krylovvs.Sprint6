namespace Tyuiu.Krylovvs.Sprint6.Task6.V29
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBoxYslovie_KVS = new GroupBox();
            labelYslovie_KVS = new Label();
            groupBoxVivod_KVS = new GroupBox();
            textBoxOut = new TextBox();
            textBoxIn = new TextBox();
            buttonRez_KVS = new Button();
            buttonHelp_KVS = new Button();
            groupBoxVivod_KVS.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxYslovie_KVS
            // 
            groupBoxYslovie_KVS.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxYslovie_KVS.Location = new Point(15, 36);
            groupBoxYslovie_KVS.Margin = new Padding(2);
            groupBoxYslovie_KVS.Name = "groupBoxYslovie_KVS";
            groupBoxYslovie_KVS.Padding = new Padding(2);
            groupBoxYslovie_KVS.Size = new Size(793, 122);
            groupBoxYslovie_KVS.TabIndex = 0;
            groupBoxYslovie_KVS.TabStop = false;
            groupBoxYslovie_KVS.Text = resources.GetString("groupBoxYslovie_KVS.Text");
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
            // groupBoxVivod_KVS
            // 
            groupBoxVivod_KVS.Controls.Add(textBoxOut);
            groupBoxVivod_KVS.Controls.Add(textBoxIn);
            groupBoxVivod_KVS.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxVivod_KVS.Location = new Point(8, 225);
            groupBoxVivod_KVS.Margin = new Padding(2);
            groupBoxVivod_KVS.Name = "groupBoxVivod_KVS";
            groupBoxVivod_KVS.Padding = new Padding(2);
            groupBoxVivod_KVS.Size = new Size(807, 208);
            groupBoxVivod_KVS.TabIndex = 2;
            groupBoxVivod_KVS.TabStop = false;
            groupBoxVivod_KVS.Text = "Вывод данных";
            // 
            // textBoxOut
            // 
            textBoxOut.Location = new Point(7, 173);
            textBoxOut.Name = "textBoxOut";
            textBoxOut.Size = new Size(793, 25);
            textBoxOut.TabIndex = 1;
            // 
            // textBoxIn
            // 
            textBoxIn.Location = new Point(7, 23);
            textBoxIn.Name = "textBoxIn";
            textBoxIn.Size = new Size(793, 25);
            textBoxIn.TabIndex = 0;
            // 
            // buttonRez_KVS
            // 
            buttonRez_KVS.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonRez_KVS.Location = new Point(162, 176);
            buttonRez_KVS.Margin = new Padding(2);
            buttonRez_KVS.Name = "buttonRez_KVS";
            buttonRez_KVS.Size = new Size(343, 38);
            buttonRez_KVS.TabIndex = 3;
            buttonRez_KVS.Text = "a big, friendly button";
            buttonRez_KVS.UseVisualStyleBackColor = true;
            buttonRez_KVS.Click += buttonRez_KVS_Click;
            // 
            // buttonHelp_KVS
            // 
            buttonHelp_KVS.BackColor = SystemColors.Control;
            buttonHelp_KVS.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonHelp_KVS.Location = new Point(509, 176);
            buttonHelp_KVS.Margin = new Padding(2);
            buttonHelp_KVS.Name = "buttonHelp_KVS";
            buttonHelp_KVS.Size = new Size(38, 38);
            buttonHelp_KVS.TabIndex = 4;
            buttonHelp_KVS.Text = "?";
            buttonHelp_KVS.UseVisualStyleBackColor = false;
            buttonHelp_KVS.Click += buttonHelp_KVS_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 435);
            Controls.Add(buttonHelp_KVS);
            Controls.Add(buttonRez_KVS);
            Controls.Add(groupBoxVivod_KVS);
            Controls.Add(labelYslovie_KVS);
            Controls.Add(groupBoxYslovie_KVS);
            Margin = new Padding(2);
            MaximizeBox = false;
            Name = "FormMain";
            Text = "Спринт 6 | Task 4 | Вариант 10";
            groupBoxVivod_KVS.ResumeLayout(false);
            groupBoxVivod_KVS.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxYslovie_KVS;
        private Label labelYslovie_KVS;
        private GroupBox groupBoxVivod_KVS;
        private Button buttonRez_KVS;
        private Button buttonHelp_KVS;
        private TextBox textBoxOut;
        private TextBox textBoxIn;
    }
}
