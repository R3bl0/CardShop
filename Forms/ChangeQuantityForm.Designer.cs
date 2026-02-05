namespace MAS_32_Laskowski_Michał_s27642.Forms
{
    partial class ChangeQuantityForm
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
            btnChange = new Button();
            btnCancel = new Button();
            nudQuantity = new NumericUpDown();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            SuspendLayout();
            // 
            // btnChange
            // 
            btnChange.Font = new Font("Segoe UI", 10F);
            btnChange.Location = new Point(181, 57);
            btnChange.Margin = new Padding(3, 4, 3, 4);
            btnChange.Name = "btnChange";
            btnChange.Size = new Size(160, 55);
            btnChange.TabIndex = 0;
            btnChange.Text = "Zmień ilość";
            btnChange.UseVisualStyleBackColor = true;
            btnChange.Click += btnChange_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.Location = new Point(14, 57);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(160, 55);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Anuluj";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // nudQuantity
            // 
            nudQuantity.Font = new Font("Segoe UI", 10F);
            nudQuantity.Location = new Point(82, 16);
            nudQuantity.Margin = new Padding(3, 4, 3, 4);
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(253, 30);
            nudQuantity.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(24, 19);
            label1.Name = "label1";
            label1.Size = new Size(44, 23);
            label1.TabIndex = 3;
            label1.Text = "Ilość";
            label1.Click += label1_Click;
            // 
            // ChangeQuantityForm
            // 
            AcceptButton = btnChange;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            CancelButton = btnCancel;
            ClientSize = new Size(349, 120);
            Controls.Add(label1);
            Controls.Add(nudQuantity);
            Controls.Add(btnCancel);
            Controls.Add(btnChange);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ChangeQuantityForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Edycja zamawianego produktu";
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnChange;
        private Button btnCancel;
        private NumericUpDown nudQuantity;
        private Label label1;
    }
}