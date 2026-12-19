namespace RepairIT.Shared.Exceptions;

/*
 * Levée quand le stock d'un ordinateur ne suffit pas pour la quantité demandée
 * @param int ordinateurId : l'identifiant de l'ordinateur
 * @param int quantiteDemandee : la quantité demandée
 * @param int quantiteEnStock : la quantité disponible
 */
public class StockInsuffisantException(int ordinateurId, int quantiteDemandee, int quantiteEnStock)
    : Exception($"Stock insuffisant pour l'ordinateur {ordinateurId} : {quantiteDemandee} demandé(s), {quantiteEnStock} en stock");
