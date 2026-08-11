namespace Repetidores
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
            BtnWhile = new Button();
            BtnDoWhile = new Button();
            BtnFor = new Button();
            BtnForEach = new Button();
            BtnContinue = new Button();
            BtnBreak = new Button();
            BtnCalc = new Button();
            BtnNotepad = new Button();
            BtnGoogle = new Button();
            BtnUsuario = new Button();
            LstMostra = new ListBox();
            SuspendLayout();
            // 
            // BtnWhile
            // 
            BtnWhile.Location = new Point(48, 170);
            BtnWhile.Name = "BtnWhile";
            BtnWhile.Size = new Size(100, 50);
            BtnWhile.TabIndex = 0;
            BtnWhile.Text = "While";
            BtnWhile.UseVisualStyleBackColor = true;
            BtnWhile.Click += BtnWhile_Click;
            // 
            // BtnDoWhile
            // 
            BtnDoWhile.Location = new Point(48, 226);
            BtnDoWhile.Name = "BtnDoWhile";
            BtnDoWhile.Size = new Size(100, 50);
            BtnDoWhile.TabIndex = 1;
            BtnDoWhile.Text = "Do While";
            BtnDoWhile.UseVisualStyleBackColor = true;
            BtnDoWhile.Click += BtnDoWhile_Click;
            // 
            // BtnFor
            // 
            BtnFor.Location = new Point(48, 282);
            BtnFor.Name = "BtnFor";
            BtnFor.Size = new Size(100, 50);
            BtnFor.TabIndex = 2;
            BtnFor.Text = "For";
            BtnFor.UseVisualStyleBackColor = true;
            BtnFor.Click += BtnFor_Click;
            // 
            // BtnForEach
            // 
            BtnForEach.Location = new Point(48, 342);
            BtnForEach.Name = "BtnForEach";
            BtnForEach.Size = new Size(100, 50);
            BtnForEach.TabIndex = 3;
            BtnForEach.Text = "For Each";
            BtnForEach.UseVisualStyleBackColor = true;
            // 
            // BtnContinue
            // 
            BtnContinue.Location = new Point(48, 403);
            BtnContinue.Name = "BtnContinue";
            BtnContinue.Size = new Size(100, 50);
            BtnContinue.TabIndex = 4;
            BtnContinue.Text = "Continue";
            BtnContinue.UseVisualStyleBackColor = true;
            // 
            // BtnBreak
            // 
            BtnBreak.Location = new Point(178, 170);
            BtnBreak.Name = "BtnBreak";
            BtnBreak.Size = new Size(100, 50);
            BtnBreak.TabIndex = 5;
            BtnBreak.Text = "Break";
            BtnBreak.UseVisualStyleBackColor = true;
            // 
            // BtnCalc
            // 
            BtnCalc.Location = new Point(178, 226);
            BtnCalc.Name = "BtnCalc";
            BtnCalc.Size = new Size(100, 50);
            BtnCalc.TabIndex = 6;
            BtnCalc.Text = "Calculate";
            BtnCalc.UseVisualStyleBackColor = true;
            // 
            // BtnNotepad
            // 
            BtnNotepad.Location = new Point(178, 282);
            BtnNotepad.Name = "BtnNotepad";
            BtnNotepad.Size = new Size(100, 50);
            BtnNotepad.TabIndex = 7;
            BtnNotepad.Text = "Notepad";
            BtnNotepad.UseVisualStyleBackColor = true;
            // 
            // BtnGoogle
            // 
            BtnGoogle.Location = new Point(178, 342);
            BtnGoogle.Name = "BtnGoogle";
            BtnGoogle.Size = new Size(100, 50);
            BtnGoogle.TabIndex = 8;
            BtnGoogle.Text = "Google";
            BtnGoogle.UseVisualStyleBackColor = true;
            // 
            // BtnUsuario
            // 
            BtnUsuario.Location = new Point(178, 403);
            BtnUsuario.Name = "BtnUsuario";
            BtnUsuario.Size = new Size(100, 50);
            BtnUsuario.TabIndex = 9;
            BtnUsuario.Text = "User";
            BtnUsuario.UseVisualStyleBackColor = true;
            // 
            // LstMostra
            // 
            LstMostra.FormattingEnabled = true;
            LstMostra.Location = new Point(320, 175);
            LstMostra.Name = "LstMostra";
            LstMostra.Size = new Size(485, 284);
            LstMostra.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(890, 632);
            Controls.Add(LstMostra);
            Controls.Add(BtnUsuario);
            Controls.Add(BtnGoogle);
            Controls.Add(BtnNotepad);
            Controls.Add(BtnCalc);
            Controls.Add(BtnBreak);
            Controls.Add(BtnContinue);
            Controls.Add(BtnForEach);
            Controls.Add(BtnFor);
            Controls.Add(BtnDoWhile);
            Controls.Add(BtnWhile);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button BtnWhile;
        private Button BtnDoWhile;
        private Button BtnFor;
        private Button BtnForEach;
        private Button BtnContinue;
        private Button BtnBreak;
        private Button BtnCalc;
        private Button BtnNotepad;
        private Button BtnGoogle;
        private Button BtnUsuario;
        private ListBox LstMostra;
    }
}
