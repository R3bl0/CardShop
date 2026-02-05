namespace MAS_32_Laskowski_Michał_s27642
{
    partial class OrderForm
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
            btnCancel = new Button();
            OrderList = new ListView();
            btnNext = new Button();
            button1 = new Button();
            btnAccept = new Button();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.Location = new Point(12, 308);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(140, 41);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Anuluj";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += button1_Click;
            // 
            // OrderList
            // 
            OrderList.Anchor = AnchorStyles.Top;
            OrderList.Font = new Font("Segoe UI", 12F);
            OrderList.FullRowSelect = true;
            OrderList.GridLines = true;
            OrderList.Location = new Point(12, 12);
            OrderList.MultiSelect = false;
            OrderList.Name = "OrderList";
            OrderList.Size = new Size(560, 290);
            OrderList.TabIndex = 2;
            OrderList.UseCompatibleStateImageBehavior = false;
            OrderList.View = View.Details;
            // 
            // btnNext
            // 
            btnNext.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnNext.BackColor = Color.WhiteSmoke;
            btnNext.Font = new Font("Segoe UI", 10F);
            btnNext.Location = new Point(447, 308);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(140, 41);
            btnNext.TabIndex = 3;
            btnNext.Text = "Edytuj";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click_1;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button1.BackColor = Color.WhiteSmoke;
            button1.Font = new Font("Segoe UI", 10F);
            button1.Location = new Point(158, 308);
            button1.Name = "button1";
            button1.Size = new Size(140, 41);
            button1.TabIndex = 4;
            button1.Text = "Usuń";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // btnAccept
            // 
            btnAccept.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAccept.BackColor = Color.WhiteSmoke;
            btnAccept.Font = new Font("Segoe UI", 10F);
            btnAccept.Location = new Point(301, 308);
            btnAccept.Name = "btnAccept";
            btnAccept.Size = new Size(140, 41);
            btnAccept.TabIndex = 5;
            btnAccept.Text = "Akceptuj";
            btnAccept.UseVisualStyleBackColor = false;
            btnAccept.Click += btnAccept_Click;
            // 
            // OrderForm
            // 
            AcceptButton = btnNext;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            CancelButton = btnCancel;
            ClientSize = new Size(599, 361);
            Controls.Add(btnAccept);
            Controls.Add(button1);
            Controls.Add(btnNext);
            Controls.Add(OrderList);
            Controls.Add(btnCancel);
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "OrderForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lista zamówień";
            ResumeLayout(false);
        }

        #endregion
        private Button btnCancel;
        private ListView OrderList;
        private Button btnNext;
        private Button button1;
        private Button btnAccept;
    }
}
