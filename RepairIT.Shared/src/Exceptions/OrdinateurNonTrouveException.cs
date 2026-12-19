namespace RepairIT.Shared.Exceptions;

/*
 * Levée quand un ordinateur n'existe pas
 * @param int id : l'identifiant de l'ordinateur
 */
public class OrdinateurNonTrouveException(int id)
    : RessourceNonTrouveeException($"L'ordinateur {id} n'existe pas");
