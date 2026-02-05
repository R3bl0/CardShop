namespace MAS_32_Laskowski_Michał_s27642.Forms
{
    partial class OrderDetailsForm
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
            OrderDetailsList = new ListView();
            btnCancel = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            SuspendLayout();
            // 
            // OrderDetailsList
            // 
            OrderDetailsList.Font = new Font("Segoe UI", 12F);
            OrderDetailsList.FullRowSelect = true;
            OrderDetailsList.GridLines = true;
            OrderDetailsList.Location = new Point(14, 16);
            OrderDetailsList.Margin = new Padding(3, 4, 3, 4);
            OrderDetailsList.MultiSelect = false;
            OrderDetailsList.Name = "OrderDetailsList";
            OrderDetailsList.Size = new Size(525, 385);
            OrderDetailsList.TabIndex = 3;
            OrderDetailsList.UseCompatibleStateImageBehavior = false;
            OrderDetailsList.View = View.Details;
            OrderDetailsList.MouseDoubleClick += OrderDetailsList_MouseDoubleClick;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.Location = new Point(14, 411);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(160, 55);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Anuluj";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnEdit
            // 
            btnEdit.Font = new Font("Segoe UI", 10F);
            btnEdit.Location = new Point(379, 411);
            btnEdit.Margin = new Padding(3, 4, 3, 4);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(160, 55);
            btnEdit.TabIndex = 5;
            btnEdit.Text = "Edytuj";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Segoe UI", 10F);
            btnDelete.Location = new Point(213, 411);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(160, 55);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Usuń produkt";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // OrderDetailsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            CancelButton = btnCancel;
            ClientSize = new Size(553, 481);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnCancel);
            Controls.Add(OrderDetailsList);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "OrderDetailsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lista produktów";
            ResumeLayout(false);
        }

        #endregion

        private ListView OrderDetailsList;
        private Button btnCancel;
        private Button btnEdit;
        private Button btnDelete;
    }
}