using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System;
using System.Windows.Forms;

namespace Calculatrice
{
    public partial class Form1 : Form
    {
        // Stocke le premier nombre saisi avant l'opération
        double nombre1 = 0;

        // Stocke l'opération choisie : +, −, ×, ÷
        string operation = "";

        // Vrai = le prochain chiffre REMPLACE l'écran
        bool nouvelleEntree = false;

        public Form1()
        {
            InitializeComponent();

            // Un seul événement pour tous les boutons chiffres (méthode élégante)
            btn0.Click += BtnChiffre_Click;
            btn1.Click += BtnChiffre_Click;
            btn2.Click += BtnChiffre_Click;
            btn3.Click += BtnChiffre_Click;
            btn4.Click += BtnChiffre_Click;
            btn5.Click += BtnChiffre_Click;
            btn6.Click += BtnChiffre_Click;
            btn7.Click += BtnChiffre_Click;
            btn8.Click += BtnChiffre_Click;
            btn9.Click += BtnChiffre_Click;

            // Un seul événement pour les 4 opérations
            btnPlus.Click += BtnOperation_Click;
            btnMoins.Click += BtnOperation_Click;
            btnMultiplier.Click += BtnOperation_Click;
            btnDiviser.Click += BtnOperation_Click;
        }

        // ─────────────────────────────────────────────
        // BOUTONS CHIFFRES 0 à 9
        // sender = le bouton cliqué, on le cast en Button pour lire .Text
        // ─────────────────────────────────────────────
        private void BtnChiffre_Click(object sender, EventArgs e)
        {
            Button bouton = (Button)sender;

            if (txtEcran.Text == "0" || nouvelleEntree)
            {
                txtEcran.Text = bouton.Text;
                nouvelleEntree = false;
            }
            else
            {
                txtEcran.Text += bouton.Text;
            }
        }

        // ─────────────────────────────────────────────
        // BOUTON POINT DÉCIMAL (btnPoint)
        // ─────────────────────────────────────────────
        private void btnPoint_Click(object sender, EventArgs e)
        {
            if (nouvelleEntree)
            {
                txtEcran.Text = "0";
                nouvelleEntree = false;
            }

            // Ajoute le point seulement s'il n'existe pas déjà
            if (!txtEcran.Text.Contains("."))
            {
                txtEcran.Text += ".";
            }
        }

        // ─────────────────────────────────────────────
        // BOUTONS OPÉRATIONS  + − × ÷
        // ─────────────────────────────────────────────
        private void BtnOperation_Click(object sender, EventArgs e)
        {
            Button bouton = (Button)sender;

            if (!double.TryParse(txtEcran.Text, out nombre1))
            {
                txtEcran.Text = "Erreur";
                return;
            }

            operation = bouton.Text; // "+", "−", "×" ou "÷"
            nouvelleEntree = true;
        }

        // ─────────────────────────────────────────────
        // BOUTON ÉGAL « = »
        // ─────────────────────────────────────────────
        private void btnEgal_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(operation))
                return;

            if (!double.TryParse(txtEcran.Text, out double nombre2))
            {
                txtEcran.Text = "Erreur";
                return;
            }

            double resultat = 0;

            try
            {
                switch (operation)
                {
                    case "+":
                        resultat = nombre1 + nombre2;
                        break;

                    case "−": // tiret Unicode (celui du tableau du TP)
                        resultat = nombre1 - nombre2;
                        break;

                    case "×":
                        resultat = nombre1 * nombre2;
                        break;

                    case "÷":
                        if (nombre2 == 0)
                        {
                            txtEcran.Text = "Division par 0 !";
                            operation = "";
                            return;
                        }
                        resultat = nombre1 / nombre2;
                        break;

                    default:
                        return;
                }

                txtEcran.Text = resultat.ToString();
                nombre1 = resultat; // permet les calculs enchaînés
                operation = "";
                nouvelleEntree = true;
            }
            catch (Exception ex)
            {
                txtEcran.Text = "Erreur";
                MessageBox.Show(ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────
        // BOUTON C — Tout réinitialiser
        // ─────────────────────────────────────────────
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtEcran.Text = "0";
            nombre1 = 0;
            operation = "";
            nouvelleEntree = false;
        }

        // ─────────────────────────────────────────────
        // BOUTON CE — Efface l'écran seulement
        // ─────────────────────────────────────────────
        private void btnClearEntry_Click(object sender, EventArgs e)
        {
            txtEcran.Text = "0";
            nouvelleEntree = false;
        }

        // ─────────────────────────────────────────────
        // BOUTON ← — Efface le dernier caractère
        // ─────────────────────────────────────────────
        private void btnBackspace_Click(object sender, EventArgs e)
        {
            if (txtEcran.Text.Length > 1)
                txtEcran.Text = txtEcran.Text.Substring(0, txtEcran.Text.Length - 1);
            else
                txtEcran.Text = "0";
        }

        // ─────────────────────────────────────────────
        // BOUTON +/− — Inverse le signe (bonus exercice 8)
        // ─────────────────────────────────────────────
        private void btnPlusMoins_Click(object sender, EventArgs e)
        {
            if (txtEcran.Text != "0")
            {
                if (txtEcran.Text.StartsWith("-"))
                    txtEcran.Text = txtEcran.Text.Substring(1);
                else
                    txtEcran.Text = "-" + txtEcran.Text;
            }
        }

        // ─────────────────────────────────────────────
        // RACCOURCIS CLAVIER (extension exercice 9)
        // ─────────────────────────────────────────────
        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
            {
                if (txtEcran.Text == "0" || nouvelleEntree)
                {
                    txtEcran.Text = e.KeyChar.ToString();
                    nouvelleEntree = false;
                }
                else
                {
                    txtEcran.Text += e.KeyChar;
                }
                e.Handled = true;
            }
            else if (e.KeyChar == (char)Keys.Enter)
            {
                btnEgal.PerformClick();
                e.Handled = true;
            }
            else if (e.KeyChar == (char)Keys.Escape)
            {
                btnClear.PerformClick();
                e.Handled = true;
            }
        }
    }
}