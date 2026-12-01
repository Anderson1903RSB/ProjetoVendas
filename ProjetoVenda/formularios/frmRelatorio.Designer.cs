namespace ProjetoVenda.formularios
{
    partial class frmRelatorio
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
            txtMes = new TextBox();
            txtAno = new TextBox();
            label1 = new Label();
            label2 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // txtMes
            // 
            txtMes.Location = new Point(12, 31);
            txtMes.Name = "txtMes";
            txtMes.Size = new Size(115, 23);
            txtMes.TabIndex = 0;
            // 
            // txtAno
            // 
            txtAno.Location = new Point(255, 31);
            txtAno.Name = "txtAno";
            txtAno.Size = new Size(115, 23);
            txtAno.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 12);
            label1.Name = "label1";
            label1.Size = new Size(29, 15);
            label1.TabIndex = 2;
            label1.Text = "Mês";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(255, 13);
            label2.Name = "label2";
            label2.Size = new Size(29, 15);
            label2.TabIndex = 3;
            label2.Text = "Ano";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.Location = new Point(89, 77);
            button1.Name = "button1";
            button1.Size = new Size(195, 30);
            button1.TabIndex = 4;
            button1.Text = "RELATORIO";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // frmRelatorio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 123);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtAno);
            Controls.Add(txtMes);
            Name = "frmRelatorio";
            Text = "Relatório Gerencial";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMes;
        private TextBox txtAno;
        private Label label1;
        private Label label2;
        private Button button1;
    }
}