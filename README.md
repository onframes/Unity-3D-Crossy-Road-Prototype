# CrossingDog 🚦

Prototype de jeu d'arcade inspiré de *Crossy Road*, développé sous **Unity** en **C#**.

L'objectif est simple : traverser des voies de circulation en esquivant les véhicules en mouvement. Ce projet me sert de terrain d'entraînement et d'amélioration de technique de gameplay 
pour structurer une boucle de jeu propre (spawning, gestion de listes dynamiques, timers et détection des limites de l'écran).

---

### 🎮 Gameplay & Contrôles

| Touche | Action |
| :--- | :--- |
| **`Z` / `Q` / `S` / `D`** ou **Flèches** | Déplacer le joueur |
| **`R`** *(si implémenté)* | Recommencer la partie |

---

### 🛠️ Ce que ce prototype met en pratique (C# / Unity)

* **Déplacements & entrées :** Lecture brute des axes (`Input.GetAxisRaw`) et mouvement fluide indépendant du framerate (`Time.deltaTime`).
* **Gestion dynamique des obstacles :** Apparition rythmée des véhicules via un timer personnalisé, stockage dans une `List<T>` et nettoyage propre en boucle inversée (`for` décrémentale avec `RemoveAt`)
  dès qu'ils sortent de l'écran (`Mathf.Abs`).
* **Architecture légère :** Découpage des responsabilités entre le contrôleur du joueur et le gestionnaire de trafic.

---

### 🚀 Tester ou ouvrir le projet

* **Jouer directement (Windows) :** Télécharge la dernière version compilée dans l'onglet [**Releases**](../../releases) à droite, décompresse le `.zip` et lance `Crossing.exe`.
* **Ouvrir dans Unity :**
  1. Clone ce dépôt :
     ```bash
     git clone [https://github.com/onframes/crossing-prototype.git](https://github.com/onframes/crossing-prototype.git)
     ```
  2. Ouvre le dossier via **Unity Hub** (testé sous **Unity 6**).

---

### 📌 Pistes d'amélioration (Roadmap)

- [ ] Ajouter un système de score basé sur la distance parcourue
- [ ] Intégrer un écran de Game Over et un bouton Rejouer
- [ ] Ajouter des effets sonores (circulation, collision, déplacement)
- [ ] Varier la vitesse et le type d'obstacles par voie

---

*Développé par **ONFRAMES** — [Discord](#) · [YouTube](https://www.youtube.com/@onframesdev) · [itch.io](https://onframes.itch.io)*
