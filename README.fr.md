# Business Rule Conflict Finder 1.0.0

Extension XrmToolBox en lecture seule. Interface en anglais.

## Installation
Ferme XrmToolBox. Sauvegarde l’ancienne DLL hors du dossier Plugins. Copie uniquement BusinessRuleConflictFinder.dll depuis la racine du ZIP dans %APPDATA%\MscrmTools\XrmToolBox\Plugins. Relance XrmToolBox et cherche Business Rule Conflict Finder dans Tools. Pour revenir en arrière, restaure la sauvegarde après fermeture.

## Vérification
1. Lance Demo hors connexion. Trois règles de démonstration sont attendues. Ce bouton efface la référence de comparaison.
2. Dans ton bac à sable, avec accès en lecture aux processus, clique sur Scan Dataverse puis recherche cra26_name. Vérifie que BRCF 01 - Afficher Name et BRCF 02 - Masquer Name apparaissent ensemble pour la visibilité. Vérifie les liens Link A et Link B si disponibles.
3. Clique sur Set baseline puis relance la même analyse. À résultats identiques, Changes only doit être vide. La référence reste en mémoire pendant la session. Compare le même environnement.
4. Dans une solution de test isolée, rends les deux actions identiques, active la règle modifiée et relance l’analyse. Vérifie la disparition du conflit puis rétablis la règle de test.
5. Exporte la vue en Excel et CSV. Vérifie le nombre de lignes et les accents. Garde ces rapports confidentiels.

Test input propose une valeur pour certaines comparaisons numériques simples. Vérifie les contraintes du champ, les branches et les formulaires. Une condition inconnue nécessite un contrôle manuel. Une alerte disparue peut aussi signaler une règle inaccessible ou non reconnue.

Sous Windows avec le SDK .NET, le pack de ciblage .NET Framework 4.8 et la CLI NuGet, exécute .\Pack.ps1 pour compiler, tester et créer le package. Voir aussi les contrôles du README anglais avant soumission.

## Nouveautés 1.0.0
Link A et Link B utilisent en priorité l’adresse web de la connexion XrmToolBox puis le service Dataverse. La saisie manuelle reste disponible en cas d’échec.
Le moteur traite des expressions simples de présence, des égalités strictes, certaines conjonctions et des branches XAML IsNot Nothing. <non-null> désigne une valeur renseignée adaptée au type du champ. Les expressions composées, imbriquées ou générées peuvent rester inconnues. Vérifie les deux règles et leur portée avant toute correction. Une priorité High indique une piste à reproduire.
Link A et Link B affichent une URL sélectionnée. Utilise Copy link puis colle le lien dans le bon profil Chrome. Aucun navigateur ne se lance.

## Licence

[MIT](LICENSE.txt) © 2026 Hakim MOUCHQUELITA.
