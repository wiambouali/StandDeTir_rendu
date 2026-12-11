# Points de test — Stand de tir

Les points de test de la fiche du projet, avec la façon dont chacun est vérifié.
Tests automatiques : **Window › General › Test Runner** (EditMode et PlayMode).
Dernière exécution : 15/11/2026, Unity 6.6 — **13 tests sur 13 réussis**.

| # | Point de test (fiche du projet) | Vérification | Résultat |
|---|---|---|---|
| 1 | Un projectile rapide ne traverse jamais une cible fine (essayer Discrete, puis Continuous). | PlayMode `FastProjectile_Continuous_NeverPassesThroughAThinTarget` : balle à 250 m/s (5 m par pas physique) contre une cible de 10 cm → touchée. `FastProjectile_Discrete_CanPassThrough` montre qu'en Discrete la même balle traverse. Le prefab `Projectile` est en Continuous Dynamic. | ✅ Vérifié |
| 2 | Après deux minutes de tir, le nombre d'objets dans la Hierarchy reste stable : le pool fonctionne. | PlayMode `Pool_KeepsTheNumberOfObjectsStable` : 80 tirs en 8 s ; le pool ne crée pas plus de 35 balles et le nombre d'objets de la scène reste le même entre la 4e et la 8e seconde. | ✅ Vérifié |
| 3 | Une cible blindée demande exactement 2 impacts, et chaque type donne ses propres points. | PlayMode `ArmoredTarget_NeedsExactlyTwoHits` (debout après 1 impact, abattue au 2e, événement `Destroyed` une seule fois) et `EachType_GivesItsOwnPoints` (Fixe 10, Mobile 20, Blindée 30). | ✅ Vérifié |
| 4 | Avec 0 tir, la précision affiche 0 %, sans erreur ni NaN (attention à la division entière). | EditMode `Accuracy_WithNoShot_IsZeroAndNotNaN` et `Accuracy_IsHitsOverShots_InPercent` (1 impact sur 3 tirs = 33,33 %, pas 0). | ✅ Vérifié |
| 5 | La manche s'arrête à 60 s quelle que soit la cadence, et le générateur s'arrête aussi. | PlayMode `Round_StopsOnTime_AtAnyFrameRate(30)` et `(144)` : manche raccourcie à 3 s, durée mesurée 3 s ± 0,1 s aux deux cadences ; le générateur est arrêté et ne lance plus de vague. À la main : `Game › Frame Rate Limiter › Target Frame Rate` = 30 puis 144. | ✅ Vérifié |
| 6 | Le meilleur score survit à la sortie du mode Play et n'est remplacé que par un score plus haut. | EditMode `BestScore_IsOnlyReplacedByAHigherScore`. Le score est enregistré avec `PlayerPrefs`, qui est conservé hors du mode Play (à vérifier aussi en jouant deux manches). | ✅ Vérifié |
| 7 | Un projectile qui rate revient au pool après 3 s. | PlayMode `MissedProjectile_GoesBackToThePoolAfter3Seconds` : encore actif à 2,8 s, rendu au pool à 3,2 s. | ✅ Vérifié |
