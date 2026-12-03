# Réponses aux questions

## Question 1 · Factory Method

Avant : pour ajouter le ferry, on crée `ReservationFerry` et on modifie `ServiceReservation` (un `case` en plus dans le switch) et après on crée `ReservationFerry` et `GuichetFerry`, on ne modifie aucune classe existante.
par contre il y a des limites  il faut une sous-classe de guichet par produit, donc beaucoup de classes, et il faut quand même choisir quel guichet instancier.

## Question 2 · Builder

Avec 8 paramètres le constructeur n'est pas visible  et on peut inverser deux paramètres du même type (deux dates, deux prix) sans erreur.
Le Builder nomme chaque étape, gère les valeurs par défaut et vérifie les règles dans `Construire()` avant de créer le séjour.

## Question 3 · Adapter

Seul `AdaptateurHotelio` change : il doit convertir les dollars en euros.
Les autres classes ne bougent pas car elles ne connaissent que `IFournisseurHebergement` et jamais Hotelio directement.
le problèmes c'est que la la panne est cachée. On ne sait pas si Hotelio n'a pas d'hôtel ou s'il est en panne, et la meilleure offre affichée peut être fausse.

## Question 4 · Decorator

dans l'ancienne conception : 7 classes et avec le Decorator : 3 classes (`Assurance`, `Transfert`, `DemiPension`).
Les prix sont différents : `Transfert(Assurance(séjour))` = 880,80 € et `Assurance(Transfert(séjour))` = 884,00 €, car l'assurance prend 4 % de ce qu'elle enveloppe. Si elle est appliquée après, elle assure aussi le transfert , pour etre sur de  passer par une fabrique qui empile toujours les options dans le même ordre.

## Question 5 · Observer

ce qui est à crée son une classe `ServiceClient` qui implémente `IObservateurVol`.
et à modifier  seulement l'endroit où on abonne les services (`vol.Abonner(...)`). `Vol` ne change pas.
Si un abonné lève une exception, la boucle s'arrête et les abonnés suivants ne sont pas prévenus.
il faudrait mettre un `try/catch` autour de chaque `SurRetard` pour continuer avec les autres.

