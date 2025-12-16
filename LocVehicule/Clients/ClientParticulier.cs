namespace LocationVehicules.Clients
{
    public sealed class ClientParticulier : Client
    {
        public ClientParticulier(string nom, string prenom, string email)
            : base(nom, prenom, email)
        {
        }

        // Pas d'avantage particulier
        public override decimal TauxRemiseClient => 0m;

        // Dépôt normal
        public override decimal CoefficientDepotGarantie => 1.0m;
    }
}
