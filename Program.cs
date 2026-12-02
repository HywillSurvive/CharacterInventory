namespace CharacterInventory;
/*
    CONSIGNES
    Créer trois tableaux : 
        1. itemNames
        2. itemQuantities
        3. itemValues
    
    Donner une valeur pour 4 élements dans chacun de ses tableaux
    S'assurer que les valeurs soient ordonnées pour en faire des tableaux parallèles
    Afficher tout l'inventaire
    Calculer le nombre total d'éléments dans l'inventaire
    Calculer la valeur totale de l'inventaire en pièces d'or (basé sur le 3e tableau)
    Afficher le nom de l'élément le plus cher de l'inventaire
 */
class Program
{
    static void Main(string[] args)
    {
        Money();
    }
    static void Money()
    {
        string[] itemNames = { "Or", "Argent", "Bronze", "Fer" };
        int[] itemQuantities = { 4, 30, 200, 5000 };
        int[] itemValues = { 1000, 100, 10, 1 };

        int mostExpensiveItem = 0; // index de l'élément par défaut.
        int totalQuantities = 0;
        int totalValue = 0;

        for(int i = 0; i < itemNames.Length; i++)
        {
            Console.WriteLine($"{itemNames[i]} Money = {itemQuantities[i]} Quantity = {itemValues[i]} Values");
            totalQuantities += itemQuantities[i];
            totalValue += (itemQuantities[i] * itemValues[i]);

            if (itemValues[i] > itemValues[mostExpensiveItem])
            {
                mostExpensiveItem = i;
            }
        }
        Console.WriteLine($"{totalQuantities}");
        Console.WriteLine($"{totalValue}");
        Console.WriteLine($"{itemNames[mostExpensiveItem]} est le plus cher.");
    }
}