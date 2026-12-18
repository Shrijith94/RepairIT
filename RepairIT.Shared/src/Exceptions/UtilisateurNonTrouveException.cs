namespace RepairIT.Shared.Exceptions;

/*
 * Levée quand un utilisateur n'existe pas
 * @param int id : l'identifiant de l'utilisateur
 */
public class UtilisateurNonTrouveException(int id)
    : RessourceNonTrouveeException($"L'utilisateur {id} n'existe pas");
