namespace PRYLayungestioncontacto
{
    partial class Frm1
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
            Lbl1 = new Label();
            Lbl2 = new Label();
            Txtbox = new TextBox();
            MTB = new MaskedTextBox();
            LST = new ListBox();
            Btn1 = new Button();
            btn2 = new Button();
            LBL3 = new Label();
            SuspendLayout();
            // 
            // Lbl1
            // 
            Lbl1.AutoSize = true;
            Lbl1.Location = new Point(76, 74);
            Lbl1.Name = "Lbl1";
            Lbl1.Size = new Size(54, 15);
            Lbl1.TabIndex = 0;
            Lbl1.Text = "contacto";
            // 
            // Lbl2
            // 
            Lbl2.AutoSize = true;
            Lbl2.Location = new Point(76, 134);
            Lbl2.Name = "Lbl2";
            Lbl2.Size = new Size(51, 15);
            Lbl2.TabIndex = 1;
            Lbl2.Text = "Numero";
            // 
            // Txtbox
            // 
            Txtbox.Location = new Point(191, 71);
            Txtbox.Name = "Txtbox";
            Txtbox.Size = new Size(136, 23);
            Txtbox.TabIndex = 3;
            // 
            // MTB
            // 
            MTB.Location = new Point(191, 131);
            MTB.Mask = "000-000-0000";
            MTB.Name = "MTB";
            MTB.Size = new Size(73, 23);
            MTB.TabIndex = 4;
            MTB.MaskInputRejected += maskedTextBox1_MaskInputRejected;
            // 
            // LST
            // 
            LST.FormattingEnabled = true;
            LST.ItemHeight = 15;
            LST.Location = new Point(126, 245);
            LST.Name = "LST";
            LST.Size = new Size(257, 94);
            LST.TabIndex = 5;
            // 
            // Btn1
            // 
            Btn1.Location = new Point(135, 183);
            Btn1.Name = "Btn1";
            Btn1.Size = new Size(75, 23);
            Btn1.TabIndex = 6;
            Btn1.Text = "cancelar";
            Btn1.UseVisualStyleBackColor = true;
            // 
            // btn2
            // 
            btn2.Location = new Point(279, 183);
            btn2.Name = "btn2";
            btn2.Size = new Size(75, 23);
            btn2.TabIndex = 7;
            btn2.Text = "registrar";
            btn2.UseVisualStyleBackColor = true;
            // 
            // LBL3
            // 
            LBL3.AutoSize = true;
            LBL3.Location = new Point(209, 21);
            LBL3.Name = "LBL3";
            LBL3.Size = new Size(124, 15);
            LBL3.TabIndex = 8;
            LBL3.Text = "GESTION CONTACTOS";
            // 
            // Frm1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(540, 390);
            Controls.Add(LBL3);
            Controls.Add(btn2);
            Controls.Add(Btn1);
            Controls.Add(LST);
            Controls.Add(MTB);
            Controls.Add(Txtbox);
            Controls.Add(Lbl2);
            Controls.Add(Lbl1);
            Name = "Frm1";
            Text = "gestioncontacto";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Lbl1;
        private Label Lbl2;
        private TextBox Txtbox;
        private MaskedTextBox MTB;
        private ListBox LST;
        private Button Btn1;
        private Button btn2;
        private Label LBL3;
    }
}
