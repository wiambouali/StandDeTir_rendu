# Stand de tir — Projet Unity 2

**Réalisé par :**
- Asmae Zouggari
- ____________________

Projet 2 du document *Projets Unity* (ENSAM Casablanca, 2026-2027) : une manche de 60 secondes, des cibles qui apparaissent par vagues, un score, une précision et un meilleur score sauvegardé.

- **Unity** : 6.6 (6000.6.9f1). Le document du cours vise Unity 6.3, toute version 6.x convient.
- **Paquets** : Input System 1.20.1, uGUI 2.6.0, Test Framework 1.8.0.
- **Scène** : `Assets/Scenes/Range.unity`.

## Ouvrir le projet

1. Unity Hub › **Add › Add project from disk** › choisir ce dossier (celui qui contient `Assets`, `Packages`, `ProjectSettings`).
2. La première ouverture reconstruit le dossier `Library` (quelques minutes, connexion internet nécessaire pour les paquets).
3. Ouvrir `Assets/Scenes/Range` et appuyer sur **Play**.

## Comment jouer

| Action | Commande |
|---|---|
| Capturer la souris | Clic dans la vue Game |
| Viser | Souris |
| Tirer | Clic gauche (action **Fire** de l'Input System) |
| Libérer la souris | Échap (dans l'Editor) |
| Rejouer après la manche | **R** |

- La manche dure **60 s**. Les cibles arrivent par vagues, de plus en plus vite.
- Vague 1 : cibles fixes. Vague 2 : + cibles mobiles. Vague 3 et suivantes : + cibles blindées.
- Une cible qui n'est pas touchée repart au bout de 7 s, sans donner de points.
- Les caisses sur les côtés peuvent être détruites (3 impacts) mais ne rapportent rien.

| Cible | Couleur | Impacts | Points |
|---|---|---|---|
| Fixe (`StaticTarget`) | rouge et blanc | 1 | 10 |
| Mobile (`MovingTarget`, va-et-vient) | bleu et blanc | 1 | 20 |
| Blindée (`ArmoredTarget`) | gris et orange, devient rouille après le 1er impact | 2 | 30 |

À la fin, l'écran de résultats affiche le score, le nombre de tirs et d'impacts, la précision, le meilleur score et les points par type de cible.

## Réglages utiles (Inspector)

| Objet › composant | Champ | Effet |
|---|---|---|
| `Player/Main Camera/Gun` › Gun | **Mode** | `Projectile` : balle physique (version A). `Hitscan` : rayon instantané (version B). |
| `Assets/Prefabs/Projectile` › Projectile | **Detection** | `Continuous Dynamic` (par défaut) ou `Discrete`, pour le point de test sur les cibles fines. |
| `Game` › Round Timer | **Duration** | Durée de la manche (60 s). |
| `Game` › Frame Rate Limiter | **Target Frame Rate** | `30` ou `144` pour tester l'indépendance à la cadence ; `-1` = normal. |
| `TargetSpawner` › Target Spawner | vagues | Taille de la 1re vague, cibles en plus par vague, accélération. |

Effacer le meilleur score : **Edit › Clear All PlayerPrefs**.

## Architecture

Un rôle par script ; les scripts communiquent par événements (flèches en tirets) plutôt que de se chercher dans la scène.

| Script | Rôle |
|---|---|
| `MouseLook` | Tourne le corps (gauche/droite) et la caméra (haut/bas) avec la souris ; capture le curseur. |
| `Gun` | Lit l'action Fire ; tire une balle (pool) ou un rayon ; événement `Gun.Fired`. |
| `ProjectilePool` | `UnityEngine.Pool.ObjectPool<Projectile>` : réutilise les balles. |
| `Projectile` | Balle physique (`Rigidbody.linearVelocity`, Continuous Dynamic) ; inflige des dégâts à un `IDamageable` ; retourne au pool à l'impact ou après 3 s. |
| `IDamageable` | Interface : tout ce qui peut prendre des dégâts (cibles, caisses). |
| `Target` (abstraite) | Points de vie, points, durée de vie ; événements `Target.Damaged` et `Target.Destroyed` ; méthodes redéfinissables `Tick` et `OnHit`. |
| `StaticTarget`, `MovingTarget`, `ArmoredTarget` | Les trois types de cibles (polymorphisme). |
| `DestructibleCrate` | Une caisse `IDamageable` qui n'est pas une cible. |
| `TargetSpawner` | Coroutine de vagues sur des points aléatoires libres, de plus en plus rapides ; s'arrête à la fin de la manche. |
| `RoundTimer` | Compte à rebours de 60 s ; événement `RoundTimer.RoundOver`. |
| `ScoreSheet` | Règles du score en C# simple (tirs, impacts, précision, LINQ `GroupBy`) — testées sans Play. |
| `ScoreKeeper` | Écoute `Gun.Fired`, `Target.Damaged`, `Target.Destroyed` et remplit la `ScoreSheet`. |
| `BestScore` | Meilleur score avec `PlayerPrefs`. |
| `Hud`, `ResultsPanel` | Texte pendant la manche ; écran de résultats à la fin. |
| `SoundEffects` | Sons du tir, de l'impact, de la cible abattue et de la fin de manche (`AudioSource`). |
| `RoundRestarter` | R recharge la scène après la manche. |
| `Require`, `FrameRateLimiter` | Vérification des références dans `Awake` (erreur claire) ; cadence forcée pour les tests. |

## Tests

**Window › General › Test Runner** : 5 tests EditMode (règles du score, meilleur score) et 8 tests PlayMode (points de test dans la scène). Le détail et les résultats sont dans `POINTS_DE_TEST.md`.

## Bogues connus et limites

- Aucun bogue connu au moment du rendu (tous les tests passent).
- Clavier AZERTY : sans effet ici (souris + R), mais l'Input System lit la position physique des touches.
- En mode `Hitscan`, le rayon n'a pas d'effet visuel (pas de traînée).
- Deux cibles mobiles voisines peuvent se croiser visuellement pendant leur va-et-vient.
- L'interface utilise les textes uGUI (`Text`) et non TextMeshPro, qui n'est pas demandé pour ce projet.
- Les sons ont été générés par programme (fichiers WAV dans `Assets/Audio`).
