namespace WinFormsApp1
{
    partial class Form1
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
            btnAdd = new Button();
            txtNum1 = new TextBox();
            txtNum2 = new TextBox();
            btnMessage = new Button();
            txtMessage = new TextBox();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(153, 224);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(125, 43);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "CALCULATE";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtNum1
            // 
            txtNum1.Font = new Font("Segoe UI", 12F);
            txtNum1.Location = new Point(86, 133);
            txtNum1.Name = "txtNum1";
            txtNum1.Size = new Size(403, 29);
            txtNum1.TabIndex = 1;
            // 
            // txtNum2
            // 
            txtNum2.Font = new Font("Segoe UI", 12F);
            txtNum2.Location = new Point(86, 180);
            txtNum2.Name = "txtNum2";
            txtNum2.Size = new Size(403, 29);
            txtNum2.TabIndex = 2;
            // 
            // btnMessage
            // 
            btnMessage.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMessage.Location = new Point(296, 224);
            btnMessage.Name = "btnMessage";
            btnMessage.Size = new Size(125, 43);
            btnMessage.TabIndex = 3;
            btnMessage.Text = "SHOW MESSAGE";
            btnMessage.UseVisualStyleBackColor = true;
            btnMessage.Click += btnMessage_Click;
            // 
            // txtMessage
            // 
            txtMessage.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMessage.Location = new Point(242, 26);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(90, 66);
            txtMessage.TabIndex = 4;
            txtMessage.TextAlign = HorizontalAlignment.Center;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(594, 384);
            Controls.Add(txtMessage);
            Controls.Add(btnMessage);
            Controls.Add(txtNum2);
            Controls.Add(txtNum1);
            Controls.Add(btnAdd);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdd;
        private TextBox txtNum1;
        private TextBox txtNum2;
        private Button btnMessage;
        private TextBox txtMessage;
    }
}
