namespace RepairIT.Shared.Exceptions;

/*
 * Exception de base levée quand une ressource référencée n'existe pas
 * @param string message : le message d'erreur
 */
public abstract class RessourceNonTrouveeException(string message) : Exception(message);
