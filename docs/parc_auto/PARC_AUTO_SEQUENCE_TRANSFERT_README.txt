Transfert inter-HP — diagrammes de séquence corrigés
====================================================

Fichier : PARC_AUTO_SEQUENCE_TRANSFERT.puml

Corrections par rapport à l'ancienne version 2 slides :
- Étape 0 : prescription médecin (amont explicite)
- Numérotation continue par diagramme (plus de retour 3 → 7)
- Suppression des étapes dupliquées (mission créée une seule fois)
- Chauffeur = saisie texte (pas référentiel chauffeur séparé)
- Réception = « Service alerté » (pas admission automatique)
- Branche refus + option réorientation destination
- Statuts alignés code : PendingValidation, ValidationRequested,
  Accepted, Refused, InTransit, Received

Diagrammes détaillés (rapport / annexe) :
  PARC_AUTO_SEQ_TRANSFERT_0_PRESCRIPTION
  PARC_AUTO_SEQ_TRANSFERT_1_VALIDATION
  PARC_AUTO_SEQ_TRANSFERT_2_DEPART
  PARC_AUTO_SEQ_TRANSFERT_3_RECEPTION

Diagrammes slides jury (2 pages) :
  PARC_AUTO_SEQ_TRANSFERT_SLIDE_1
  PARC_AUTO_SEQ_TRANSFERT_SLIDE_2

Rendu PNG (exemple PlantUML CLI ou plantuml.com) :
  java -jar plantuml.jar docs/parc_auto/PARC_AUTO_SEQUENCE_TRANSFERT.puml

Code source : ConsultationInterEtabTransferService.cs
Pages UI : InitierTransfert, Transferts, NotificationsEntrantes
