# Business Rule Conflict Finder • version de test

Version 0.2.1 • 16 tests synthétiques. Le filtre par table complète la recherche. Les conditions exclusives simples (booléens opposés et bornes numériques disjointes) sont isolées si la valeur reste stable. Les autres alertes restent à vérifier.

## Installation locale sous Windows
1. Extraire cette archive dans un dossier de travail. Utiliser une installation de test de XrmToolBox 1.2025.10.74, .NET Framework 4.8. Fermer XrmToolBox.
2. Copier uniquement BusinessRuleConflictFinder.dll depuis Plugin\bin\Release\net48 après compilation dans le dossier Plugins du stockage actif de XrmToolBox (habituellement %APPDATA%\MscrmTools\XrmToolBox\Plugins). Conserver une sauvegarde si le fichier existe déjà. Ne pas importer le ZIP dans Power Apps.
3. Relancer XrmToolBox, chercher Business Rule Conflict Finder dans les outils locaux. Cliquer sur Démo. Résultat attendu pour budgetamount : 2 paires opposées et 1 paire identique. Pour désinstaller, fermer l’application et retirer la DLL.
4. Se connecter à une sandbox avec droit de lecture des processus. Cliquer sur Analyser Dataverse. Refaire le scan à chaque changement de connexion. Le tableau conserve le dernier résultat. Rechercher un nom logique, un nom de règle ou un GUID. Sélectionner une ligne pour le détail. CSV exporte les lignes filtrées, y compris les valeurs et conditions potentiellement confidentielles. Conserver le fichier en lieu sûr.

## Validation avant utilisation
Sur une table de test, ajouter un booléen et un champ texte à un formulaire. Créer deux règles actives sur ce formulaire avec la même condition (booléen à Oui), l’une affiche le champ texte, l’autre le masque. Sans action alternative. Publier, scanner et rechercher le nom du champ. Vérifier les deux GUID, les valeurs et le signalement. Désactiver la seconde règle et relancer, la paire doit disparaître. Si les actions manquent, le format de définition nécessite une adaptation du lecteur. Consigner un extrait anonymisé de la définition et ajouter un test de régression. Ne prendre aucune décision automatique à partir du rapport.

## Portée et limites
Tool.cs ne fait que des RetrieveMultiple paginés sur workflow (category 2, type 1, statecode 1). Aucun script de règle n'est exécuté. Les définitions et résultats sont traités localement en mémoire. Sur les gros environnements, les comparaisons par paire peuvent consommer beaucoup de mémoire.
Engine.cs cherche dans clientdata les appels directs getControl ou getAttribute suivis de setVisible, setDisabled, setRequiredLevel ou setValue avec littéral simple. Le lecteur XML reconnaît quelques noms d'actions et attributs directs, voir Read. Les expressions WF, variables, appels indirects et autres sérialisations peuvent échapper au lecteur. Le format réel de votre organisation reste à vérifier. Couverture limitée signale une erreur ou zéro action reconnue, une extraction partielle peut passer inaperçue.
Les paires concernent deux identifiants distincts sur la même table, le même champ et la même action. Une égalité textuelle suggère une redondance. Une différence suggère un conflit. Les conditions sont des indices textuels locaux. Le libellé scope est celui du processus. Le programme ne résout ni les formulaires cibles, ni les branches imbriquées, ni la compatibilité logique des conditions. Faux positifs et omissions possibles. Zéro alerte ne garantit pas l'absence de conflit.

## Sources
Ouvrir BRCF.sln sous Visual Studio 2022 avec développement de bureau .NET, pack de ciblage 4.8 et SDK .NET 8. Restaurer les packages NuGet. Depuis ce dossier sous Windows :
    dotnet build BRCF.sln -c Release
    dotnet run --project Tests -c Release
DLL reconstruite dans Plugin/bin/Release/net48. Tests console sur données synthétiques, sortie non nulle en cas d'échec. La DLL de test locale a été compilée directement avec Roslyn, références .NET Framework 4.8, XrmToolBoxPackage 1.2025.10.74 et Microsoft.CrmSdk.CoreAssemblies 9.0.2.59. La restauration standard et le chargement Windows restent à valider. Version locale non signée, non publiée, non validée par XrmToolBox.
