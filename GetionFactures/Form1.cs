using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace GetionFactures
{
    public partial class Form1 : Form
    {
        private List<Facture> factures = new List<Facture>();
        private int selectedIndex = -1;
        private int compteurFactures = 0;

        public Form1()
        {
            InitializeComponent();
            InitializeUI();
            RefreshGrid();
        }

        private void InitializeUI()
        {
            cboDevise.Items.Clear();
            cboDevise.Items.AddRange(new[] { "MAD", "EUR", "USD", "GBP" });
            cboDevise.SelectedIndex = 0;

            cboMoyen.Items.Clear();
            cboMoyen.Items.AddRange(new[] { "Espèces", "Virement", "Chèque", "Carte bancaire" });
            cboMoyen.SelectedIndex = 0;

            txtNumero.Text = GenerateNumero();
        }

        private string GenerateNumero()
        {
            return "FAC-" + (compteurFactures + 1).ToString("D4");
        }

        private void RefreshGrid()
        {
            dgvFactures.DataSource = null;
            dgvFactures.DataSource = new BindingList<Facture>(factures);
            dgvFactures.ClearSelection();
            selectedIndex = -1;
        }

        // ── AJOUTER ──────────────────────────────────────────────────
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            compteurFactures++;
            var f = new Facture
            {
                Numero = GenerateNumero(),
                Date = dtpDate.Value,
                Montant = decimal.Parse(txtMontant.Text),
                Devise = cboDevise.SelectedItem.ToString(),
                DelaiPaiement = int.Parse(txtDelai.Text),
                MoyenPaiement = cboMoyen.SelectedItem.ToString(),
                Observation = txtObservation.Text
            };

            factures.Add(f);
            RefreshGrid();
            ViderChamps();
            MessageBox.Show("Facture ajoutée avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ── SELECTION LIGNE (CORRIGÉE ET SÉCURISÉE) ─────────────────
        private void dgvFactures_SelectionChanged(object sender, EventArgs e)
        {
            // On vérifie si une ligne complète est bien sélectionnée
            if (dgvFactures.SelectedRows.Count > 0)
            {
                selectedIndex = dgvFactures.SelectedRows[0].Index;

                if (selectedIndex >= 0 && selectedIndex < factures.Count)
                {
                    var f = factures[selectedIndex];
                    txtNumero.Text = f.Numero;
                    dtpDate.Value = f.Date;
                    txtMontant.Text = f.Montant.ToString();
                    cboDevise.SelectedItem = f.Devise;
                    txtDelai.Text = f.DelaiPaiement.ToString();
                    cboMoyen.SelectedItem = f.MoyenPaiement;
                    txtObservation.Text = f.Observation;
                }
            }
        }

        // ── MODIFIER (LOGIQUE FIXÉE) ─────────────────────────────────
        private void btnModifier_Click(object sender, EventArgs e)
        {
            // Si l'index est perdu, on tente de le récupérer à la volée depuis la sélection du tableau
            if (selectedIndex < 0 && dgvFactures.SelectedRows.Count > 0)
            {
                selectedIndex = dgvFactures.SelectedRows[0].Index;
            }

            if (selectedIndex < 0 || selectedIndex >= factures.Count)
            {
                MessageBox.Show("Veuillez sélectionner explicitement une ligne dans le tableau.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs()) return;

            var f = factures[selectedIndex];
            f.Date = dtpDate.Value;
            f.Montant = decimal.Parse(txtMontant.Text);
            f.Devise = cboDevise.SelectedItem.ToString();
            f.DelaiPaiement = int.Parse(txtDelai.Text);
            f.MoyenPaiement = cboMoyen.SelectedItem.ToString();
            f.Observation = txtObservation.Text;

            RefreshGrid();
            ViderChamps();
            MessageBox.Show("Facture modifiée avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ── SUPPRIMER (LOGIQUE FIXÉE) ───────────────────────────────
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (selectedIndex < 0 && dgvFactures.SelectedRows.Count > 0)
            {
                selectedIndex = dgvFactures.SelectedRows[0].Index;
            }

            if (selectedIndex < 0 || selectedIndex >= factures.Count)
            {
                MessageBox.Show("Veuillez sélectionner une facture à supprimer.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Voulez-vous vraiment supprimer cette facture ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                factures.RemoveAt(selectedIndex);
                RefreshGrid();
                ViderChamps();
                MessageBox.Show("Facture supprimée.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ── VIDER ────────────────────────────────────────────────────
        private void btnVider_Click(object sender, EventArgs e) => ViderChamps();

        private void ViderChamps()
        {
            txtNumero.Text = GenerateNumero();
            dtpDate.Value = DateTime.Today;
            txtMontant.Text = "";
            cboDevise.SelectedIndex = 0;
            txtDelai.Text = "";
            cboMoyen.SelectedIndex = 0;
            txtObservation.Text = "";
            selectedIndex = -1;
            dgvFactures.ClearSelection();
        }

        // ── VALIDATION ───────────────────────────────────────────────
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtMontant.Text) || !decimal.TryParse(txtMontant.Text, out _))
            {
                MessageBox.Show("Veuillez entrer un montant valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMontant.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtDelai.Text) || !int.TryParse(txtDelai.Text, out _))
            {
                MessageBox.Show("Veuillez entrer un délai de paiement valide (nombre entier).", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDelai.Focus();
                return false;
            }
            return true;
        }
    }
}