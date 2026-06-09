namespace Calculatrice
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtEcran = new System.Windows.Forms.TextBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnClearEntry = new System.Windows.Forms.Button();
            this.btnBackspace = new System.Windows.Forms.Button();
            this.btnDiviser = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();
            this.btnMultiplier = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btnMoins = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btnPlus = new System.Windows.Forms.Button();
            this.btnPlusMoins = new System.Windows.Forms.Button();
            this.btn0 = new System.Windows.Forms.Button();
            this.btnPoint = new System.Windows.Forms.Button();
            this.btnEgal = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // ── txtEcran ──────────────────────────────────────────────────
            this.txtEcran.BackColor = System.Drawing.Color.White;
            this.txtEcran.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.txtEcran.Location = new System.Drawing.Point(12, 12);
            this.txtEcran.Name = "txtEcran";
            this.txtEcran.ReadOnly = true;
            this.txtEcran.Size = new System.Drawing.Size(300, 60);
            this.txtEcran.TabIndex = 0;
            this.txtEcran.Text = "0";
            this.txtEcran.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            // ── Rangée 1 : C | CE | ← | ÷   (y=85) ─────────────────────
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(255, 224, 224); // #FFE0E0
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btnClear.Location = new System.Drawing.Point(12, 85);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(70, 60);
            this.btnClear.Text = "C";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.btnClearEntry.BackColor = System.Drawing.Color.FromArgb(255, 224, 224); // #FFE0E0
            this.btnClearEntry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearEntry.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btnClearEntry.Location = new System.Drawing.Point(87, 85);
            this.btnClearEntry.Name = "btnClearEntry";
            this.btnClearEntry.Size = new System.Drawing.Size(70, 60);
            this.btnClearEntry.Text = "CE";
            this.btnClearEntry.Click += new System.EventHandler(this.btnClearEntry_Click);

            this.btnBackspace.BackColor = System.Drawing.Color.FromArgb(224, 224, 224); // #E0E0E0
            this.btnBackspace.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackspace.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btnBackspace.Location = new System.Drawing.Point(162, 85);
            this.btnBackspace.Name = "btnBackspace";
            this.btnBackspace.Size = new System.Drawing.Size(70, 60);
            this.btnBackspace.Text = "←";
            this.btnBackspace.Click += new System.EventHandler(this.btnBackspace_Click);

            this.btnDiviser.BackColor = System.Drawing.Color.FromArgb(224, 240, 255); // #E0F0FF
            this.btnDiviser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDiviser.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btnDiviser.Location = new System.Drawing.Point(237, 85);
            this.btnDiviser.Name = "btnDiviser";
            this.btnDiviser.Size = new System.Drawing.Size(70, 60);
            this.btnDiviser.Text = "÷";

            // ── Rangée 2 : 7 | 8 | 9 | ×   (y=150) ─────────────────────
            this.btn7.BackColor = System.Drawing.Color.White;
            this.btn7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn7.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btn7.Location = new System.Drawing.Point(12, 150);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(70, 60);
            this.btn7.Text = "7";

            this.btn8.BackColor = System.Drawing.Color.White;
            this.btn8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn8.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btn8.Location = new System.Drawing.Point(87, 150);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(70, 60);
            this.btn8.Text = "8";

            this.btn9.BackColor = System.Drawing.Color.White;
            this.btn9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn9.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btn9.Location = new System.Drawing.Point(162, 150);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(70, 60);
            this.btn9.Text = "9";

            this.btnMultiplier.BackColor = System.Drawing.Color.FromArgb(224, 240, 255); // #E0F0FF
            this.btnMultiplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMultiplier.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btnMultiplier.Location = new System.Drawing.Point(237, 150);
            this.btnMultiplier.Name = "btnMultiplier";
            this.btnMultiplier.Size = new System.Drawing.Size(70, 60);
            this.btnMultiplier.Text = "×";

            // ── Rangée 3 : 4 | 5 | 6 | −   (y=215) ─────────────────────
            this.btn4.BackColor = System.Drawing.Color.White;
            this.btn4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn4.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btn4.Location = new System.Drawing.Point(12, 215);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(70, 60);
            this.btn4.Text = "4";

            this.btn5.BackColor = System.Drawing.Color.White;
            this.btn5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn5.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btn5.Location = new System.Drawing.Point(87, 215);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(70, 60);
            this.btn5.Text = "5";

            this.btn6.BackColor = System.Drawing.Color.White;
            this.btn6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn6.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btn6.Location = new System.Drawing.Point(162, 215);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(70, 60);
            this.btn6.Text = "6";

            this.btnMoins.BackColor = System.Drawing.Color.FromArgb(224, 240, 255); // #E0F0FF
            this.btnMoins.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoins.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btnMoins.Location = new System.Drawing.Point(237, 215);
            this.btnMoins.Name = "btnMoins";
            this.btnMoins.Size = new System.Drawing.Size(70, 60);
            this.btnMoins.Text = "−"; // tiret Unicode du tableau TP

            // ── Rangée 4 : 1 | 2 | 3 | +   (y=280) ─────────────────────
            this.btn1.BackColor = System.Drawing.Color.White;
            this.btn1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn1.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btn1.Location = new System.Drawing.Point(12, 280);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(70, 60);
            this.btn1.Text = "1";

            this.btn2.BackColor = System.Drawing.Color.White;
            this.btn2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn2.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btn2.Location = new System.Drawing.Point(87, 280);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(70, 60);
            this.btn2.Text = "2";

            this.btn3.BackColor = System.Drawing.Color.White;
            this.btn3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn3.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btn3.Location = new System.Drawing.Point(162, 280);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(70, 60);
            this.btn3.Text = "3";

            this.btnPlus.BackColor = System.Drawing.Color.FromArgb(224, 240, 255); // #E0F0FF
            this.btnPlus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlus.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btnPlus.Location = new System.Drawing.Point(237, 280);
            this.btnPlus.Name = "btnPlus";
            this.btnPlus.Size = new System.Drawing.Size(70, 60);
            this.btnPlus.Text = "+";

            // ── Rangée 5 : +/− | 0 (large) | . | =   (y=345) ───────────
            // btnPlusMoins = bonus exercice 8
            this.btnPlusMoins.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
            this.btnPlusMoins.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlusMoins.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.btnPlusMoins.Location = new System.Drawing.Point(12, 345);
            this.btnPlusMoins.Name = "btnPlusMoins";
            this.btnPlusMoins.Size = new System.Drawing.Size(70, 60);
            this.btnPlusMoins.Text = "+/-";
            this.btnPlusMoins.Click += new System.EventHandler(this.btnPlusMoins_Click);

            // btn0 — dans le tableau du TP : Location 12,345 et Size 145,60 (2 colonnes)
            // Ici on place btn0 à côté de btnPlusMoins
            this.btn0.BackColor = System.Drawing.Color.White;
            this.btn0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn0.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btn0.Location = new System.Drawing.Point(87, 345);
            this.btn0.Name = "btn0";
            this.btn0.Size = new System.Drawing.Size(70, 60);
            this.btn0.Text = "0";

            // btnPoint — point décimal
            this.btnPoint.BackColor = System.Drawing.Color.White;
            this.btnPoint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPoint.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btnPoint.Location = new System.Drawing.Point(162, 345);
            this.btnPoint.Name = "btnPoint";
            this.btnPoint.Size = new System.Drawing.Size(70, 60);
            this.btnPoint.Text = ".";
            this.btnPoint.Click += new System.EventHandler(this.btnPoint_Click);

            // btnEgal — fond bleu #D0E8FF
            this.btnEgal.BackColor = System.Drawing.Color.FromArgb(208, 232, 255); // #D0E8FF
            this.btnEgal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEgal.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btnEgal.Location = new System.Drawing.Point(237, 345);
            this.btnEgal.Name = "btnEgal";
            this.btnEgal.Size = new System.Drawing.Size(70, 60);
            this.btnEgal.Text = "=";
            this.btnEgal.Click += new System.EventHandler(this.btnEgal_Click);

            // ── Formulaire ───────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(324, 420);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "frmCalculatrice";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Calculatrice";

            // Ajout de tous les contrôles
            this.Controls.Add(this.txtEcran);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnClearEntry);
            this.Controls.Add(this.btnBackspace);
            this.Controls.Add(this.btnDiviser);
            this.Controls.Add(this.btn7);
            this.Controls.Add(this.btn8);
            this.Controls.Add(this.btn9);
            this.Controls.Add(this.btnMultiplier);
            this.Controls.Add(this.btn4);
            this.Controls.Add(this.btn5);
            this.Controls.Add(this.btn6);
            this.Controls.Add(this.btnMoins);
            this.Controls.Add(this.btn1);
            this.Controls.Add(this.btn2);
            this.Controls.Add(this.btn3);
            this.Controls.Add(this.btnPlus);
            this.Controls.Add(this.btnPlusMoins);
            this.Controls.Add(this.btn0);
            this.Controls.Add(this.btnPoint);
            this.Controls.Add(this.btnEgal);

            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Form1_KeyPress);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        // ── Déclarations des contrôles ───────────────────────────────────
        private System.Windows.Forms.TextBox txtEcran;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnClearEntry;
        private System.Windows.Forms.Button btnBackspace;
        private System.Windows.Forms.Button btnDiviser;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.Button btnMultiplier;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btnMoins;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btnPlus;
        private System.Windows.Forms.Button btn0;
        private System.Windows.Forms.Button btnPoint;
        private System.Windows.Forms.Button btnEgal;
        private System.Windows.Forms.Button btnPlusMoins;
    }
}