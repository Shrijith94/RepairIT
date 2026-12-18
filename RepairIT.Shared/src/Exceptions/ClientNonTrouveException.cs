namespace RepairIT.Shared.Exceptions;

/*
 * Levée quand un client n'existe pas
 * @param int id : l'identifiant du client
 */
public class ClientNonTrouveException(int id)
    : RessourceNonTrouveeException($"Le client {id} n'existe pas");
