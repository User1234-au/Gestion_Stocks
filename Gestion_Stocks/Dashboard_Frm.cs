using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Gestion_Stocks
{
    public partial class Dashboard_Frm : Form
    {
        public Dashboard_Frm()
        {
            InitializeComponent();
        }

        //Procédure permettant de mettre en forme les boutons du menu pendant utilisation
        private void SelectMenuButton(Button selectedButton)
        {
            foreach (Control ctrl in pnlMenu.Controls)
            {
                if (ctrl is Button btn)
                {
                    // Style normal
                    btn.BackColor = Color.CadetBlue;   // couleur de base
                    btn.ForeColor = Color.White;
                    btn.Font = new Font(btn.Font, FontStyle.Bold);
                }
            }

            // Style bouton sélectionné
            selectedButton.BackColor = Color.DarkSlateGray;
            selectedButton.ForeColor = Color.White;
            selectedButton.Font = new Font(selectedButton.Font, FontStyle.Bold);
        }


        //collection manuelle pour charger le graphique
        private void manualCollection()
        {
            chartMvtStock.Series.Clear();

            // Création de la série
            Series serieStock = new Series("Stock");
            serieStock.ChartType = SeriesChartType.Column; // Colonnes
            serieStock.IsValueShownAsLabel = true;          // Afficher les valeurs

            // Ajout manuel des données
            serieStock.Points.AddXY("Riz", 120);
            serieStock.Points.AddXY("Huile", 45);
            serieStock.Points.AddXY("Sucre", 0);
            serieStock.Points.AddXY("Lait", 18);

            // Ajout au graphique
            chartMvtStock.Series.Add(serieStock);
        }


        private void Dashboard_Frm_Load(object sender, EventArgs e)
        {
            //Appel de la procédure qui met en forme les boutons
            SelectMenuButton(btnDasboard);
            // Affichage du dashboard
            pnlDashboard.Visible = true;
            pnlDashboard.BringToFront();
            pnlPdts.Visible = false;

            //Appel de la collection manuelle
            manualCollection();

        }

        private void btnPdts_Click(object sender, EventArgs e)
        {
            //Appel de la procédure qui met en forme les boutons
            SelectMenuButton(btnPdts);
            // Affichage du dashboard
            pnlDashboard.Visible = false;
            pnlPdts.BringToFront();
            pnlPdts.Visible = true;
        }

        private void btnDasboard_Click(object sender, EventArgs e)
        {
            SelectMenuButton(btnDasboard);
            // Affichage du dashboard
            pnlDashboard.Visible = true;
            pnlDashboard.BringToFront();
            pnlPdts.Visible = false;
        }
    }
}
