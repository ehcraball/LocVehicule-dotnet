using System;

namespace LocationVehicules.Clients
{
    public sealed class ClientPremium : Client
    {
        public string NumeroAbonnement { get; private set; }
        public DateTime DateDebutAbonnement { get; private set; }

        /// <summary>
        /// Exemple: remise premium (5%). Mets 0 si tu ne veux pas cette règle.
        /// </summary>
        public override decimal TauxRemiseClient => 0.05m;

        /// <summary>
        /// Exemple: dépôt réduit de 20% pour premium.
        /// </summary>
        public override decimal CoefficientDepotGarantie => 0.80m;

        public ClientPremium(
            string nom,
            string prenom,
            string email,
            string numeroAbonnement,
            DateTime? dateDebutAbonnement = null)
            : base(nom, prenom, email)
        {
            SetNumeroAbonnement(numeroAbonnement);
            DateDebutAbonnement = dateDebutAbonnement ?? DateTime.UtcNow;
        }

        public void RenouvelerAbonnement(string nouveauNumeroAbonnement, DateTime? dateDebut = null)
        {
            SetNumeroAbonnement(nouveauNumeroAbonnement);
            DateDebutAbonnement = dateDebut ?? DateTime.UtcNow;
        }

        private void SetNumeroAbonnement(string numero)
        {
            if (string.IsNullOrWhiteSpace(numero))
                throw new ArgumentException("Le numéro d'abonnement ne peut pas être vide.", nameof(numero));

            NumeroAbonnement = numero.Trim();
        }
    }
}
