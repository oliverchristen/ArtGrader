[English](README.md) · [Deutsch](README.de.md) · **Français** · [Italiano](README.it.md) · [Rumantsch](README.rm.md)

*Cette traduction a été faite par une machine ; les corrections sont les bienvenues.*

# ArtGrader

Un outil local pour les enseignant·es d'arts visuels : sur la base de la grille d'évaluation, une IA propose une
évaluation pour des travaux d'élèves photographiés. L'enseignant·e vérifie chaque proposition, la corrige et décide
de la note. L'IA sert de deuxième avis, afin que l'évaluation soit plus objective.

L'IA est Claude d'Anthropic (cloud) ou un modèle sur votre propre ordinateur (Ollama). Fonctionne sous **Windows** et
**macOS** (Intel et Apple Silicon). Toutes les données restent sur votre ordinateur.

![Vérifier un travail : à gauche la photo, à droite les propositions de l'IA par critère avec leur justification](docs/screenshots/fr/review.webp)

<sub>Toutes les images de ce README : des dessins d'exemple créés par un programme, pas de vrais travaux d'élèves. Les
propositions viennent de Claude Opus 5.5.</sub>

**Conçu pour l'école obligatoire suisse.** ArtGrader part du secondaire I selon le Plan d'études romand, le Lehrplan
21 ou le Piano di studio tessinois, de notes de 1 à 6
(note = points ÷ maximum × 5 + 1), de semestres qui commencent le 1er août et le 1er février, et des règles de
protection des données du Volksschulamt Solothurn. Les instructions données à l'IA les suivent aussi. Pour d'autres
pays, cantons, degrés scolaires ou systèmes de notes, ArtGrader ne convient donc peut-être pas sans adaptations.

Pour la direction d'école : un aperçu décrit sans termes techniques quelles données vont où, pourquoi l'enseignant·e
décide et ce que l'école devrait clarifier. Il s'ouvre dans ArtGrader sous
**Paramètres → Protection des données → Aperçu pour la direction d'école**. Il est aussi sur le [site web](https://oliverchristen.github.io/ArtGrader/),
pour que la direction d'école et les responsables ICT puissent le lire sans ArtGrader.

## Comment ça marche

1. **Créer une épreuve** – titre, classe, date. Sur la page d'accueil, ⋮ sur une épreuve la duplique, ou la
   supprime après une confirmation. La copie reçoit la consigne, les documents, les critères, la liste de classe et
   les réglages ; si vous le souhaitez, aussi les photos et les noms des travaux, qui sont alors évalués à nouveau.
2. **Consigne & critères**
   - Importez la consigne (Word, PowerPoint, PDF ou texte) ou saisissez-la. Vous pouvez ajouter le matériel
     pédagogique, par exemple la présentation PowerPoint sur le thème ; ainsi l'IA sait ce qui a été traité. Tant
     qu'il est vide, il n'occupe qu'une ligne « Ajouter du matériel pédagogique », afin que l'étape mène directement
     aux critères.
   - ArtGrader montre chaque document tel que l'IA le lit. Tout ce qui renvoie à l'école (bâtiment scolaire, localité,
     noms d'enseignant·es, logo) peut être retiré : supprimez-le dans le texte, recadrez les pages PDF ou couvrez-les de
     barres. ArtGrader propose des passages, voir « Noircir » plus bas.
   - Tant qu'il n'y a pas encore de critères d'évaluation, il y a trois façons de commencer :
     - **Critères proposés par l'IA :** l'IA propose des critères adaptés à la consigne. Avec le modèle local, elle
       commence d'elle-même dès qu'une consigne est là sous forme de fichier ou de photo. Avec Claude, un clic lance
       l'IA une fois que l'enseignant·e a vérifié et noirci la consigne.
     - **Téléverser la grille d'évaluation :** la grille s'ouvre directement aux critères. Vérifiez-la et noircissez-la,
       puis « Extraire les critères ». L'IA reprend les catégories et les critères.
     - **Saisir soi-même :** commencez avec une catégorie vide.

     Les critères qui ne se voient pas sur une photo (par exemple « Processus et engagement ») sont marqués
     « enseignant·e uniquement ». Pour chaque critère, l'IA indique la compétence correspondante du plan d'études
     choisi dans les réglages : **Plan d'études romand** (Arts visuels, par exemple « A 33 AV »), **Lehrplan 21**
     (Bildnerisches Gestalten, par exemple « BG.2.B.1 Bildnerische Grundelemente ») ou **Piano di studio** tessinois
     (Educazione visiva et Educazione alle arti plastiche, par exemple « EV.III.G4 »). Sans choix, le plan d'études
     suit la langue de l'application. L'IA choisit uniquement parmi les compétences du plan d'études et ne peut pas
     inventer de code. Un clic sur la compétence l'explique avec nos propres mots et renvoie au texte officiel
     (ArtGrader n'a pas le droit de reprendre les textes des plans d'études). Tout peut être modifié : formulation, ordre, pondération, compétence. Si le matériel pédagogique est
     ajouté après les critères de l'IA, ArtGrader propose de les faire proposer à nouveau. Si les critères sont
     remplacés (par l'IA ou par une grille d'évaluation), ArtGrader réinitialise, après un avertissement, toutes les
     évaluations de l'épreuve : niveaux, commentaires et notes appartiennent aux anciens critères. Les photos et les
     noms restent. Modifier des critères isolés à la main conserve les évaluations.
   - « Local uniquement – rien dans le cloud » garantit que rien de cette épreuve ne va dans le cloud. Si un modèle local est
     choisi dans les paramètres, tout reste de toute façon en local ; ArtGrader l'indique alors seulement et propose de
     garder l'épreuve en local même après un passage ultérieur à Claude.

   ![Critères tirés de la grille d'évaluation, chacun avec « L'IA propose » ou « enseignant·e uniquement » et une pondération](docs/screenshots/fr/criteria.webp)
3. **Ajouter les travaux** – glissez des photos. Chaque photo devient un travail avec un nom aléatoire comme « Renard
   Indigo » ; l'enseignant·e saisit les vrais noms, et ils restent sur l'ordinateur. Plusieurs photos d'un même travail
   peuvent être réunies, et des photos isolées peuvent à nouveau être séparées en un travail à part. Un nom ou une
   signature sur l'œuvre peut être couvert d'une barre, et la photo peut être recadrée ; l'IA ne voit que la photo
   modifiée. Avec « Photographier avec le téléphone », les photos vont directement du téléphone dans l'épreuve, voir
   « Photos avec le téléphone ». En option, une **liste de classe** : saisissez les noms, collez-les depuis Excel ou
   faites lire une photo de la liste. Seul le modèle local lit la photo, même si Claude est choisi pour l'évaluation ;
   la photo n'est pas enregistrée. Lorsque vous nommez les travaux, ArtGrader propose les noms qui n'ont pas encore de
   travail.

   ![Saisir les travaux : glisser des photos, chaque travail reçoit un nom aléatoire](docs/screenshots/fr/capture.webp)
4. **Évaluer les travaux** – avec « Évaluer … travaux », l'IA propose pour chaque critère un niveau avec une
   justification (Claude : environ 30–60 s par travail, trois à la fois). Vérifiez ensuite chaque travail : photo à
   gauche, critères à droite. Tout ce qui vient de l'IA est marqué en bleu avec « ✦ IA », rempli de couleur = compte.
   Un clic remplace la proposition. Si un travail se situe entre deux niveaux, cliquez sur le bouton étroit entre eux : il compte les points au milieu des deux niveaux. L’IA propose aussi un niveau intermédiaire quand aucun des deux niveaux ne convient. Avec **Évaluer sans IA** (un interrupteur à la création de l'épreuve et à l'étape 1), l'IA n'évalue pas les travaux : vous fixez vous-même chaque niveau, et l'IA lit seulement des données comme les critères et les listes de classe ; l'endroit où elle tourne se règle à l'étape 1 sous « IA ». Avec **Ne pas générer le retour avec l'IA** (un interrupteur à l'étape 1), l'IA propose seulement les niveaux et ne rédige pas de retour : vous le rédigez vous-même et pouvez toujours l'adapter. Sans IA, cet interrupteur est toujours activé. Sous « Auto-évaluation », vous saisissez la note que l'élève se donne ; elle ne compte jamais pour la note. Les évaluations incertaines sont marquées en jaune. Le bouton principal dit ce
   qu'il fait : « Accepter 5 niveaux de l'IA & suivant » termine le travail et accepte ainsi chaque niveau de l'IA
   que vous n'avez pas modifié, puis passe au prochain travail ouvert ; tant qu'un critère est ouvert, il s'appelle
   « Évaluer le critère ouvert » et y mène. Touches : 1–4 fixent le niveau, ↑ ↓ choisissent le critère, ← → le
   travail, Entrée termine. Les longues justifications de l'IA sont réduites à deux lignes. Sous la proposition figure le modèle qui l'a faite et s'il s'agissait de Claude (cloud)
   ou d'un modèle local. Si les travaux d'une épreuve ont été évalués par des modèles différents, ArtGrader avertit
   lors de l'évaluation, et dans les notes ; pour des notes comparables, évaluez à nouveau les travaux
   avec un seul modèle. Si Claude est surchargé, Anthropic peut répondre avec un autre modèle Claude ; l'avertissement
   le montre aussi.
5. **Notes & export** – résultats, répartition et liste de notes avec tous les critères. Chaque niveau a une couleur
   et un signe (++, +, −, −−), on le reconnaît donc aussi sans voir les couleurs. En dessous, le calcul de la note :
   points par niveau et arrondi ; chaque modification s'applique immédiatement à toutes les notes. Export : liste de
   notes en Excel, grilles d'évaluation en PDF avec une photo du travail, la note et un retour (une par une ou pour
   toute la classe). Si vous n'avez pas écrit de retour, le PDF montre celui de l'IA, si l'IA peut rédiger des retours ;
   ArtGrader ne le copie pas dans votre retour. Le PDF indique que l'évaluation a été faite avec l'aide de l'IA, et
   avec quel modèle. Ni le PDF ni la liste Excel n'indiquent si une évaluation est terminée.
   Le nom et l'auto-évaluation se modifient aussi dans la liste de notes. « ✦ IA » sous un critère dans l'en-tête de
   la liste de notes fait évaluer à nouveau ce critère par l'IA pour tous les travaux avec photo, avec une nouvelle
   justification. Si vous avez déjà fixé des niveaux pour ce critère, ArtGrader demande d'abord : les niveaux de
   l'IA remplacent les vôtres. Un niveau entre deux niveaux est un point des
   deux couleurs, le niveau supérieur à gauche, comme dans le PDF ; l'export Excel montre les deux signes, par exemple ++/+. Pour l'auto-évaluation, exportez la grille sans niveaux
   ni note : une grille vierge, ou une par travail avec nom et photo.

   ![Notes & export : résultats, liste de notes avec un signe par niveau et le calcul de la note](docs/screenshots/fr/grades.webp)

ArtGrader existe en allemand, français, italien, romanche (Rumantsch Grischun) et anglais (**icône de langue** en haut à
droite). La langue s'applique aussi aux grilles d'évaluation et aux textes que l'IA écrit. Les dates et les nombres
apparaissent au format suisse de chaque langue. Les traductions française, italienne et romanche sont faites par une
machine et devraient être vérifiées par une personne de langue maternelle.

Sous **Paramètres → Thème**, il y a quatre thèmes : « Atelier » avec des couleurs vives sur papier blanc, « Spray »
avec des lignes noires à la bombe sur béton gris, « Marqueurs » avec du
violet, du saumon, de la menthe et du vert comme des marqueurs pastel sur acier brossé, et « Riso » avec du rose fluo
et du bleu riso sur papier granuleux, imprimés un peu décalés comme un tirage d'école. Le thème change l'apparence
d'ArtGrader et des grilles d'évaluation (PDF), pas les évaluations ni les notes.

Toutes les saisies sont enregistrées automatiquement environ une seconde après la dernière modification. Chaque étape
se lit de haut en bas ; en bas, un bouton mène à l'étape suivante.

Après la fin du semestre (dès le 1er février et dès le 1er août), la page d'accueil vous rappelle les épreuves qui
contiennent encore des photos de travaux d'élèves, et supprime les photos d'un clic. Les notes et les évaluations
restent.

### Calcul de la note

Dépassé = 6, Atteint = 5, Partiellement atteint = 4, Non atteint = 3 points (modifiable), chaque critère avec sa
pondération. **Note = points / maximum × 5 + 1**, arrondie au quart de note (ou à la demi-note/au dixième). C'est le
programme qui calcule la note, pas l'IA. Une note peut aussi être fixée à la main pour chaque travail.

### Noircir

ArtGrader propose des passages à noircir dans la consigne, la grille d'évaluation et le matériel pédagogique. Rien
n'est noirci avant que l'enseignant·e ne confirme.

- **Liste personnelle :** dans les paramètres, sous « Toujours noircir », saisissez une fois le bâtiment scolaire, la
  localité, votre nom et vos initiales.
- **Coordonnées :** ArtGrader détecte lui-même les adresses e-mail, les numéros de téléphone et les adresses web.
- **Vérifier avec le modèle local :** si Ollama est installé avec un modèle local, celui-ci cherche d'autres noms et
  lieux, même si Claude est choisi pour l'évaluation. Le texte ne quitte pas l'ordinateur pour cela.

Les propositions concernent le texte. L'enseignant·e couvre les pages PDF à la main.

### Photos avec le téléphone

Sous « Ajouter les travaux », « Photographier avec le téléphone » affiche un code QR. L'appareil photo du téléphone le
scanne, et une page d'ArtGrader s'ouvre, sans application et sans connexion.

<p>
  <img src="docs/screenshots/fr/phone-panel.webp" alt="Sur l'ordinateur : code QR, nombre de photos reçues et travaux déjà arrivés" width="70%">
  <img src="docs/screenshots/fr/phone-page.webp" alt="Sur le téléphone : prendre une photo, choisir dans les photos, travail suivant" width="24%">
</p>

- « Prendre une photo » ou « Choisir dans les photos ». Quand un travail est complet : « Travail suivant ». Toutes les
  photos prises jusque-là deviennent un travail. Les photos apparaissent sur l'ordinateur après quelques secondes.
- « Terminer » sur l'ordinateur ferme l'accès. Après 30 minutes sans photo, ArtGrader le ferme de lui-même.
- Cela fonctionne aussi pour la consigne, le matériel pédagogique et la grille d'évaluation : chaque photo devient une
  page, et la première photo remplace le document précédent. Les pages peuvent être recadrées et noircies comme un
  PDF. Et pour la liste de classe, s'il y a un modèle local : il lit les noms, et la photo n'est pas enregistrée.
- Le téléphone et l'ordinateur doivent être sur le même Wi-Fi. Dans les réseaux scolaires, cela ne fonctionne souvent
  pas : certains réseaux Wi-Fi ne relient pas les appareils entre eux. À la maison ou dans votre propre réseau, cela
  fonctionne en général.
- **Windows** bloque les connexions entrantes, et sur beaucoup d'ordinateurs il ne demande même pas. ArtGrader vérifie
  donc le pare-feu avant d'afficher le code QR. Si l'autorisation manque, il affiche « Autoriser » : Windows demande
  une confirmation en tant qu'administrateur, puis une règle « ArtGrader » autorise le programme dans les réseaux
  privés et publics (beaucoup de réseaux Wi-Fi domestiques comptent comme publics dans Windows). Sur les ordinateurs
  portables de l'école sans droits d'administrateur, le support informatique doit l'autoriser.
- **Navigateur sur le téléphone :** certains navigateurs font passer les pages par leur propre VPN, par exemple Edge
  avec « Réseau sécurisé ». Le téléphone ne peut alors pas joindre ArtGrader. Si la page ne se charge pas, essayez un
  autre navigateur (Chrome, Safari).
- **Mac :** le pare-feu est généralement désactivé. S'il est activé, macOS demande lui-même si ArtGrader peut accepter
  les connexions entrantes : « Autoriser ». Après une mise à jour, la question peut revenir, car la version Mac n'est
  pas signée avec un Apple Developer ID. Si le Mac bloque toutes les connexions entrantes : Réglages Système › Réseau ›
  Coupe-feu › Options.
- Le téléphone affiche « Non sécurisé », car la connexion est locale et n'a pas de certificat. Les photos sont tout de
  même chiffrées (ChaCha20-Poly1305). La clé se trouve dans le code QR après le `#` ; le navigateur n'envoie jamais
  cette partie sur le réseau. Une personne qui écoute le Wi-Fi ne voit ni les photos ni la clé. Une personne qui peut
  modifier le trafic pourrait modifier la page elle-même. Avec la clé, on peut seulement ajouter des photos à cette
  épreuve, rien lire.
- Ne projetez pas le code QR au mur : toute personne qui le scanne peut ajouter des photos tant que l'accès est
  ouvert.
- Sur l'iPhone, les photos prises avec « Prendre une photo » ne vont pas dans la photothèque.

## Installation (sans connaissances en programmation)

Le plus simple est une commande. Elle télécharge la version la plus récente, l'installe pour votre compte
utilisateur sans droits d'administrateur et démarre ArtGrader.

- **Windows :** ouvrez PowerShell (menu Démarrer → tapez « PowerShell »), collez cette ligne et appuyez sur Entrée.
  ArtGrader est ensuite dans le menu Démarrer et peut être supprimé sous Paramètres → Applications.

  ```powershell
  irm https://oliverchristen.github.io/ArtGrader/install.ps1 | iex
  ```

- **Mac :** ouvrez le Terminal (Applications → Utilitaires), collez cette ligne et appuyez sur Entrée. ArtGrader est
  ensuite dans « Applications » de votre dossier de départ et dans le Dock.

  ```sh
  curl -fsSL https://oliverchristen.github.io/ArtGrader/install.sh | bash
  ```

Ou à la main avec le fichier ZIP :

1. Sous [Releases](https://github.com/oliverchristen/ArtGrader/releases), téléchargez le fichier ZIP pour votre
   système dans la version la plus récente, tout en haut, et décompressez-le :
   - Windows : `ArtGrader-win-x64.zip`
   - Mac avec puce Apple (M1/M2/M3/…) : `ArtGrader-osx-arm64.zip`
   - Mac avec processeur Intel : `ArtGrader-osx-x64.zip`
2. Démarrer :
   - **Windows :** avant de décompresser, faites un clic droit sur le fichier ZIP → *Propriétés* → cochez *Débloquer*
     en bas → *OK*. Sinon « Windows a protégé votre ordinateur » apparaît au démarrage, car ArtGrader n'est pas
     signé. Double-cliquez ensuite sur `ArtGrader.exe`. Si le message apparaît quand même : *Informations
     complémentaires* → *Exécuter quand même*. Si ce bouton manque (souvent sur les ordinateurs gérés d'écoles ou
     d'entreprises), le support informatique doit autoriser ArtGrader.
   - **Mac :** une seule fois, tapez `bash ` (avec une espace) dans le programme « Terminal », glissez le fichier
     `install.sh` du dossier décompressé dans la fenêtre du Terminal et appuyez sur Entrée. Le script copie
     `ArtGrader.app` dans « Applications » du dossier utilisateur, le débloque pour macOS, l'ajoute au Dock et le
     démarre. Avec des droits d'administrateur, il place aussi un lien dans les « Applications » générales ; sans
     eux, ce lien manque, et ArtGrader se trouve uniquement dans les « Applications » du dossier utilisateur. Là,
     ArtGrader peut toujours se mettre à jour lui-même. Ensuite, ArtGrader démarre d'un clic dans le Dock ou d'un
     double-clic sur `ArtGrader.app`.
3. Le navigateur s'ouvre avec http://localhost:5080. Aucune autre fenêtre n'apparaît. Un deuxième double-clic ouvre
   ArtGrader dans le navigateur, même s'il est déjà en cours d'exécution.
4. **Quitter :** dans ArtGrader, ⏻ en haut à droite. Si aucun onglet ArtGrader n'est ouvert pendant 30 minutes et
   qu'aucune évaluation n'est en cours, ArtGrader se ferme de lui-même.
5. Sous **Paramètres**, choisissez Claude ou un modèle local (voir plus bas). Pour Claude, saisissez une clé API.

Des gestionnaires de paquets peuvent aussi faire les étapes 1 et 2. Sous Windows avec winget, intégré à Windows 10
et 11 (dans PowerShell ou le Terminal) :

```powershell
winget install OliverChristen.ArtGrader
```

Ensuite, la commande `artgrader` démarre ArtGrader. winget ne crée pas d'entrée dans le menu Démarrer.

Sur le Mac avec Homebrew, s'il est installé (dans le programme « Terminal ») :

```sh
brew tap oliverchristen/artgrader https://github.com/oliverchristen/ArtGrader
brew install --cask artgrader
```

### Mettre à jour

Au démarrage, puis toutes les heures, ArtGrader demande à GitHub s'il existe une nouvelle version. Si c'est le cas, un
avis apparaît en haut :

- **Mettre à jour** télécharge la version adaptée pour Windows ou Mac (puce Apple ou Intel), vérifie le fichier,
  remplace ArtGrader et le redémarre. L'onglet ouvert se recharge ensuite de lui-même.
- **Plus tard** masque l'avis jusqu'au prochain démarrage. Si une version encore plus récente paraît d'ici là,
  ArtGrader affiche à nouveau l'avis.
- **Ignorer cette version** masque l'avis jusqu'à ce qu'une version encore plus récente paraisse.

Sous **Paramètres → Mises à jour**, *Rechercher des mises à jour* cherche une nouvelle version à tout moment, aussi une
version ignorée. La recherche automatique peut y être désactivée. Aucun nom, aucune photo ni aucune note ne va à
GitHub, seulement le numéro de version d'ArtGrader.

Seul le fichier ZIP des releases se met à jour lui-même. Une version que vous avez compilée vous-même (par exemple
depuis l'environnement de développement) affiche la nouvelle version, mais ne propose ni mise à jour ni
téléchargement : compilez alors à nouveau après `git pull` ou installez la release.

Si ArtGrader n'a pas le droit de modifier son dossier (par exemple sous « Applications » sur un ordinateur géré),
l'avis propose plutôt le téléchargement. Mettez alors à jour à la main : quittez ArtGrader (⏻ en haut à droite) et
installez la nouvelle version comme ci-dessus – sur le Mac à nouveau avec `install.sh`, qui ferme lui-même une version
en cours d'exécution. Les épreuves, les photos, les notes et la clé API se trouvent dans le dossier de données et sont
conservées, de même que les modèles locaux d'Ollama. ArtGrader fait lui-même les modifications nécessaires de la base
de données au premier démarrage. Copier le dossier de données avant ne fait jamais de mal.

### Claude (cloud) et coûts

ArtGrader a besoin d'une clé API de la Claude Developer Platform (platform.claude.com → API Keys). L'utilisation y est
facturée selon la consommation ; un abonnement Claude (Pro, Max) ne la couvre pas. Avec Claude Opus 5.5 et la minutie
« Élevée », un travail coûte environ 7–10 centimes. Le modèle moins cher Claude Sonnet 5.5 peut être choisi dans les
paramètres.

Pas à pas, avec un exemple des coûts pour une classe : [docs/api-key.fr.md](docs/api-key.fr.md). Pour essayer ArtGrader sans clé, cliquez sur **Essayer l'épreuve de démonstration** sur la page d'accueil.

### Modèle local au lieu du cloud (Ollama)

Sous **Paramètres → Local (Ollama)**, un modèle sur votre propre ordinateur évalue les travaux. Rien ne quitte alors
l'ordinateur, et il n'y a pas de coûts. En contrepartie, il est plus lent et moins précis.

1. Installez et démarrez [Ollama](https://ollama.com/download).
2. Dans ArtGrader, choisissez « Local (Ollama) » sous Paramètres et téléchargez un modèle. Le modèle recommandé est
   `gemma4:31b` (20 Go, à partir de 32 Go de mémoire) en mode « Rapide ». Environ quatre fois plus rapide, mais moins
   proche de Claude : `gemma4:26b` (19 Go). D'autres modèles d'image peuvent être
   chargés dans le terminal avec `ollama pull <name>`.
3. Choisissez le modèle. Les paramètres sont enregistrés automatiquement.

![Paramètres : Claude ou local, en dessous les modèles locaux avec le temps par travail et la mémoire nécessaire](docs/screenshots/fr/ai-choice.webp)

Les modèles ne sont téléchargés que d'un clic et sont conservés dans le dossier d'Ollama. Les travaux sont évalués
l'un après l'autre. Les pages PDF sont envoyées au modèle sous forme d'images. ArtGrader masque les modèles cloud
d'Ollama (noms avec `cloud`) et ne les utilise jamais, car ils tournent sur les serveurs d'autres personnes.

### Protection des données

- Mises à jour : au démarrage, puis toutes les heures, ArtGrader demande à `api.github.com` la version la plus récente
  (désactivable sous Paramètres → Mises à jour). La requête ne contient que le numéro de version d'ArtGrader.
- Les données sont enregistrées en local : Windows `%LOCALAPPDATA%\ArtGrader`, macOS
  `~/Library/Application Support/ArtGrader`. Le sous-dossier `logs` contient les journaux des 14 derniers jours, au
  cas où quelque chose ne fonctionne pas.
- Avec Claude, seuls la consigne, le matériel pédagogique, les critères et les photos vont à Anthropic – **aucun nom**
  et aucun nom de fichier. Les photos sont enregistrées à nouveau, les métadonnées (appareil, lieu, date) disparaissent
  donc. Avec le modèle local, rien ne quitte l'ordinateur.
- Couvrez les noms ou les signatures sur les œuvres (ou faites signer les élèves au dos), et noircissez les références
  à l'école dans les documents.
- La clé API est enregistrée de manière chiffrée. La clé de ce chiffrement est liée au compte utilisateur (Windows :
  compte utilisateur, macOS : trousseau). Une copie du dossier de données ne révèle pas la clé API ; sur un nouvel
  ordinateur, elle doit être saisie à nouveau.
- La liste de classe reste sur l'ordinateur et ne va jamais à l'IA. Seul le modèle local (Ollama) lit une photo de la
  liste ; sans modèle local, les noms peuvent seulement être saisis ou collés.
- Les photos du téléphone passent uniquement par le Wi-Fi local, pas par Internet, et sont chiffrées en chemin. Voir
  « Photos avec le téléphone ».
- La base de données et les photos ne sont pas chiffrées séparément. Chiffrez l'ordinateur avec BitLocker (Windows) ou
  FileVault (macOS).
- Bases dans le canton de Soleure :
  [Handreichung zu KI-Anwendungen](https://so.ch/fileadmin/internet/dbk/dbk-vsa/Schulbetrieb_und_Unterricht/Informatische_Bildung/Handreichung_KI-Anwendungen_und_Kriterienkatalog/Handreichung_KI-Anwendungen.pdf)
  (chapitre 4.4 : l'IA comme aide à l'évaluation) et
  [Merkblatt Datenschutz](https://so.ch/fileadmin/internet/dbk/dbk-vsa/Rechtsetzende_Erlasse/Merkblatt_Datenschutz_VSA_August_2019.pdf)
  du Volksschulamt. Clarifiez l'utilisation avec la direction d'école.

### Limites

- L'IA ne voit que la photo. L'enseignant·e évalue le processus, les esquisses et l'attitude de travail.
- Prenez les photos aussi droites, bien éclairées et cadrées que possible ; les détails en photos supplémentaires.
- Sur les Mac à processeur Intel, les photos HEIC (iPhone) ne sont pas acceptées quand on les glisse (réglage de
  l'appareil photo « Le plus compatible », ou export en JPEG). Avec « Photographier avec le téléphone », l'iPhone les
  convertit lui-même en JPEG.
- Les PDF dont les polices ne sont pas intégrées apparaissent comme des pages vides. Les exports de Word et de
  PowerPoint conviennent ; ce qu'ArtGrader affiche est ce que l'IA voit.
- Les propositions sont une aide. Deux évaluations du même travail peuvent différer d'un niveau.

## Licence et responsabilité

ArtGrader est gratuit et son code source est ouvert. Il est placé sous la
[GNU Affero General Public License 3.0](LICENSE) (AGPL-3.0) : tout le monde peut utiliser, modifier et
transmettre ArtGrader, y compris à des fins commerciales. Quiconque transmet une version modifiée ou la met à
disposition d'autres personnes via un réseau doit aussi leur fournir le code source de cette version sous la même
licence. Les versions jusqu'à 0.20.3 étaient placées sous la PolyForm Noncommercial License 1.0.0.

Copyright © 2026 Oliver Christen

ArtGrader est proposé tel quel, sans garantie et sans responsabilité, dans la mesure où la loi le permet. Cela vaut
aussi pour la protection des données : l'école et l'enseignant·e décident eux-mêmes s'ils utilisent ArtGrader et
comment, et sont responsables du respect des règles de protection des données lors de cette utilisation (voir l'aperçu
pour la direction d'école dans ArtGrader sous **Paramètres → Protection des données**). Les propositions de l'IA
peuvent être fausses ; l'évaluation reste la tâche de l'enseignant·e.

<!-- developers: the part below is in English only. The translations link here. -->

## Pour les développeurs

La partie pour les développeurs existe uniquement en anglais : [For developers](README.md#for-developers).
