# Une clé API pour Claude

ArtGrader utilise Claude, l'IA d'Anthropic, pour faire des propositions d'évaluation. Pour cela, ArtGrader a besoin
d'une **clé API** : un long mot de passe qui commence par `sk-ant-`. Avec elle, Anthropic sait qui paie l'utilisation.
Ce guide montre comment obtenir une clé en 10 minutes environ.

**Essayez d'abord ArtGrader sans clé.** Sur la page d'accueil, cliquez sur **Essayer l'épreuve de démonstration**.
ArtGrader ouvre alors une épreuve avec cinq dessins d'exemple et des propositions de l'IA déjà prêtes. Vous pouvez
vérifier les propositions, modifier des niveaux, terminer des travaux et exporter le PDF, tout cela sans clé.

![La page d'accueil avec le bouton « Essayer l'épreuve de démonstration »](screenshots/fr/demo-start.webp)

## Ce que cela coûte

Anthropic facture selon l'utilisation. Un abonnement Claude (Pro, Max) ne couvre pas cette utilisation ; l'API est un
compte séparé.

| | Avec Claude Opus 5.5, minutie « Élevée » |
|---|---|
| Un travail | environ 8 centimes |
| Une classe de 25 travaux | environ CHF 2 |
| 25 élèves, 6 épreuves en une année scolaire | environ CHF 12 |

Anthropic indique les prix en dollars américains. Les valeurs ci-dessus sont approximatives, car le coût dépend de la
taille des photos et de la longueur de la grille. **Claude Sonnet 5.5** (Paramètres → Modèle) coûte moins.

Vous payez d'avance : vous achetez un crédit, et ArtGrader l'utilise. Quand le crédit est vide, ArtGrader s'arrête et
affiche une erreur. Il n'y a pas de facture après l'utilisation, tant que vous n'activez pas la recharge automatique.

## Pas à pas

1. **Créer un compte.** Ouvrez [platform.claude.com](https://platform.claude.com) et inscrivez-vous avec votre
   adresse e-mail. Confirmez l'e-mail d'Anthropic. Si l'école paie, demandez d'abord si elle a déjà un compte.
2. **Acheter un crédit.** Dans les paramètres du compte, ouvrez **Billing**, saisissez une carte de crédit et achetez
   un petit montant, par exemple USD 10. Cela suffit pour plusieurs classes. Laissez la recharge automatique
   désactivée.
3. **Fixer une limite (facultatif).** Sous **Limits**, vous pouvez fixer un montant maximal par mois. Alors les coûts
   ne peuvent pas dépasser ce montant.
4. **Créer la clé.** Ouvrez **API Keys** et cliquez sur **Create Key**. Saisissez le nom « ArtGrader ». Copiez la clé
   tout de suite : Anthropic ne l'affiche qu'une seule fois.
5. **Saisir la clé dans ArtGrader.** Dans ArtGrader, ouvrez les **Paramètres**, choisissez **Claude** et collez la clé
   dans le champ **Clé API**. ArtGrader l'enregistre automatiquement.

![Les paramètres d'ArtGrader : Claude choisi, en dessous le champ pour la clé API](screenshots/fr/api-key.webp)

## Sécurité

- Gardez la clé secrète, comme un mot de passe. Toute personne qui l'a peut utiliser votre crédit.
- ArtGrader enregistre la clé chiffrée sur cet ordinateur. Une copie du dossier de données ne la révèle pas.
- Si une autre personne connaît la clé ou si l'ordinateur est perdu : supprimez la clé sur platform.claude.com sous
  **API Keys** et créez-en une nouvelle.
- Selon ses propres indications, Anthropic n'utilise pas les données de l'API pour l'entraînement. Les noms des élèves
  ne vont jamais à Anthropic. La vue d'ensemble pour la direction d'école (ArtGrader → Paramètres → Protection des
  données) donne les détails.

## Sans Claude

Si vous ne voulez pas de clé, un modèle local peut évaluer les travaux sur votre propre ordinateur, sans frais et
sans Internet. Il est plus lent et moins précis et demande un ordinateur avec 32 Go de mémoire ou plus. Voir « Modèle
local au lieu du cloud » dans le [README](../README.fr.md).
