using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_Stocks
{
    internal class Produit
    {
            // Attributs
            public int IdProduit { get; set; }
            public string Nom { get; set; }
            public string Categorie { get; set; }
            public decimal Prix { get; set; }
            public int Quantite { get; set; }
            public DateTime? DatePeremption { get; set; }

            // Constructeur par défaut
            public Produit()
            {
            }

            // Constructeur avec paramètres
            public Produit(int idProduit, string nom, string categorie, decimal prix, int quantite, DateTime? datePeremption = null)
            {
                IdProduit = idProduit;
                Nom = nom;
                Categorie = categorie;
                Prix = prix;
                Quantite = quantite;
                DatePeremption = datePeremption;
            }

            // Méthode de validation
            public bool EstValide()
            {
                return !string.IsNullOrWhiteSpace(Nom) &&
                       !string.IsNullOrWhiteSpace(Categorie) &&
                       Prix >= 0 &&
                       Quantite >= 0;
            }

            public override string ToString()
            {
                return $"{IdProduit} - {Nom} ({Categorie}) - {Prix}FCFA - Stock: {Quantite}";
            }
        }
}
