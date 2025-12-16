using System;

namespace LocationVehicules.Clients
{
    public abstract class Client
    {
        public Guid Id { get; }
        public string Nom { get; private set; }
        public string Prenom { get; private set; }
        public string Email { get; private set; }
        public DateTime DateInscription { get; }

        // Contrainte métier globale
        public const int MaxLocationsSimultanees = 3;

        protected Client(string nom, string prenom, string email)
        {
            Id = Guid.NewGuid();
            SetNom(nom);
            SetPrenom(prenom);
            SetEmail(email);

            DateInscription = DateTime.UtcNow;
        }

        public void ModifierIdentite(string nom, string prenom)
        {
            SetNom(nom);
            SetPrenom(prenom);
        }

        public void ModifierEmail(string email)
        {
            SetEmail(email);
        }

        /// <summary>
        /// Règle: max 3 véhicules loués en même temps par client.
        /// Le service fournit le nombre de locations actives.
        /// </summary>
        public virtual bool PeutLouer(int locationsActives)
        {
            if (locationsActives < 0) throw new ArgumentOutOfRangeException(nameof(locationsActives));
            return locationsActives < MaxLocationsSimultanees;
        }

        /// <summary>
        /// Remise "client" (en %) appliquée au total (hors dépôt) si tu le souhaites.
        /// 0 = pas de remise.
        /// </summary>
        public abstract decimal TauxRemiseClient { get; }

        /// <summary>
        /// Modificateur de dépôt : 1.0 = dépôt normal, 0.8 = dépôt réduit de 20%.
        /// </summary>
        public abstract decimal CoefficientDepotGarantie { get; }

        public override string ToString()
            => $"{Prenom} {Nom} ({Email})";

        private void SetNom(string nom)
        {
            if (string.IsNullOrWhiteSpace(nom))
                throw new ArgumentException("Le nom ne peut pas être vide.", nameof(nom));

            Nom = nom.Trim();
        }

        private void SetPrenom(string prenom)
        {
            if (string.IsNullOrWhiteSpace(prenom))
                throw new ArgumentException("Le prénom ne peut pas être vide.", nameof(prenom));

            Prenom = prenom.Trim();
        }

        private void SetEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("L'email ne peut pas être vide.", nameof(email));

            email = email.Trim();

            // Validation légère (sans dépendre d'une lib externe)
            if (!email.Contains("@") || email.StartsWith("@") || email.EndsWith("@"))
                throw new ArgumentException("Format d'email invalide.", nameof(email));

            Email = email;
        }
    }
}
