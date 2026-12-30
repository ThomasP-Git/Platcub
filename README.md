# Platcub

Jeu de plateforme en 2D fait avec **Unity** et **C#** : saute de bloc en bloc à travers des niveaux médiévaux.

👉 **Jouer en ligne :** https://thomasp-git.github.io/Platcub/

## Le jeu
- **Plusieurs niveaux** reliés par des **portails**.
- **3 vies** (cœurs) : quand on tombe ou qu'on meurt, on réapparaît au début du niveau.
- **Plateformes mobiles** : certaines font des allers-retours, d'autres bougent au hasard.
- Saut et **double saut**.
- Menu principal, choix du niveau, paramètres, croix pour revenir au menu.
- Trois ambiances : menu « paradis », niveaux médiévaux normaux et niveaux « dark ».

## Commandes
| Touche | Action |
|---|---|
| Flèches gauche / droite | Se déplacer |
| Espace | Sauter (2 fois pour le double saut) |
| Clavier QWERTY | Clavier AZERTY | Action |
|---|---|---|
| A / D | Q / D | Se déplacer |
| W | Z | Sauter |
| Espace | Espace | Coup de pied |

## Ce que j'ai codé
| Script | Rôle |
|---|---|
| `mouvement/mplayer/Mouve.cs` | Le joueur : déplacement, saut, **détection du sol** (seulement le dessus des blocs, pas les côtés), double saut avec un minuteur, animations |
| `mouvement/respawn.cs` | Les vies (cœurs) et la réapparition |
| `mouvement/objet/mouvplat*.cs` | Les plateformes mobiles (aller-retour et aléatoire) |
| `niveauportail/portail*.cs` | Les portails entre les niveaux |
| `menu/*.cs` | Menu, choix du niveau, paramètres |

## Problèmes que j'ai réglés
- Saut possible contre le côté d'un bloc → je vérifie la direction du contact.
- Joueur collé aux murs en l'air → matériau physique sans friction.
- Plateformes bloquées ou qui dérivent → Rigidbody2D en Kinematic et mouvement dans `FixedUpdate`.
- Vies gardées en quittant le niveau → remise à 3 quand on revient du menu.

## Technologies
Unity 6 · C# · physique 2D · Animator · TextMeshPro · export WebGL sur GitHub Pages

## Contenu du dépôt
- `Scripts/` : le code C# du jeu
- `Build/`, `TemplateData/`, `index.html` : la version WebGL jouable dans le navigateur

Auteur : Thomas Perez
