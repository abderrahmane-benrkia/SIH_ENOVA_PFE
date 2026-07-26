# Generates RAPPORT_SOUTENANCE_eSante_Maroc.docx via Microsoft Word
$ErrorActionPreference = 'Stop'
$outPath = Join-Path $PSScriptRoot 'RAPPORT_SOUTENANCE_eSante_Maroc.docx'

$word = New-Object -ComObject Word.Application
$word.Visible = $false
$doc = $word.Documents.Add()
$sel = $word.Selection

# Word built-in style IDs (language-independent)
$wdStyleTitle = -63
$wdStyleSubtitle = -75
$wdStyleHeading1 = -2
$wdStyleHeading2 = -3
$wdStyleNormal = -1

function Set-Style([int]$styleId) {
    $sel.Style = $word.ActiveDocument.Styles.Item($styleId)
}

function Add-Title([string]$text) {
    Set-Style $wdStyleTitle
    $sel.TypeText($text)
    $sel.TypeParagraph()
}

function Add-Subtitle([string]$text) {
    Set-Style $wdStyleSubtitle
    $sel.TypeText($text)
    $sel.TypeParagraph()
}

function Add-H1([string]$text) {
    Set-Style $wdStyleHeading1
    $sel.TypeText($text)
    $sel.TypeParagraph()
}

function Add-H2([string]$text) {
    Set-Style $wdStyleHeading2
    $sel.TypeText($text)
    $sel.TypeParagraph()
}

function Add-P([string]$text) {
    Set-Style $wdStyleNormal
    $sel.TypeText($text)
    $sel.TypeParagraph()
}

function Add-Bullet([string]$text) {
    Set-Style $wdStyleNormal
    $null = $sel.Range.ListFormat.ApplyBulletDefault()
    $sel.TypeText($text)
    $sel.TypeParagraph()
    $null = $sel.Range.ListFormat.RemoveNumbers()
}

Add-Title 'eSante Maroc - Support de soutenance'
Add-Subtitle 'Projet de fin d''etudes - SIH national'
Add-P 'Stack : ASP.NET Core 8, Blazor Server, SQL Server, EF Core 8'
Add-P ''

Add-H1 '1. Problematique et objectif'
Add-P 'Les etablissements de sante ont besoin d''un systeme d''information hospitalier unifie : patients, parcours cliniques, facturation, et interoperabilite entre hopitaux sans duplication des dossiers.'
Add-P 'Objectif : concevoir eSante Maroc - plateforme web multi-etablissements (consultation, hospitalisation, facturation/regie, parc auto, transferts inter-etablissements).'
Add-P ''

Add-H1 '2. Solution proposee'
Add-Bullet 'Architecture : monolithe en couches (UI -> Services -> EF -> SQL Server)'
Add-Bullet 'Interface : Blazor Server (Interactive Server)'
Add-Bullet 'Securite : cookie + roles + modules par utilisateur'
Add-Bullet 'Multi-etablissement : EtablissementId + partage PatientEstablishmentShare'
Add-Bullet '11 modules officiels (OfficialModuleCatalog)'
Add-P 'Slogan : Systeme d''information hospitalier national'
Add-P ''

Add-H1 '3. Architecture'
Add-P 'Utilisateur -> Pages Blazor -> Services metier -> ApplicationDbContext -> SQL Server'
Add-P 'Dossiers : Pages/, Components/, Services/, Models/, Data/ - entree : Program.cs'
Add-P ''

Add-H1 '4. Modules realises'
Add-H2 'Complets'
Add-Bullet 'Dossier de consultation - file active, workspace, ordonnance, NGAP, transfert inter-HP'
Add-Bullet 'Hospitalisation - sejours, pancarte, sortie, CRH'
Add-Bullet 'Facturation - prestations, factures PDF'
Add-Bullet 'Regie - encaissements, transferts, versements'
Add-Bullet 'Parc automobile - flotte, missions, file transferts'
Add-H2 'A venir (placeholder)'
Add-Bullet 'Pharmacie, Urgence, Bloc operatoire, RDV, Recouvrement'
Add-P ''

Add-H1 '5. Base de donnees'
Add-Bullet '49 tables (ApplicationDbContext)'
Add-Bullet 'Entites cles : Patient, PatientAdmission, Consultation, HospitalStay, Facture, PatientInterEtabTransfer'
Add-Bullet '4 etablissements seedes - migrations EF + bootstrap au demarrage'
Add-P ''

Add-H1 '6. Securite'
Add-Bullet 'Session cookie 8 h - mots de passe PBKDF2 (100000 iterations)'
Add-Bullet 'Roles : AdminNational, AdminLocal, Medecin, Infirmier, Administratif, Pharmacien'
Add-Bullet 'RBAC : Authorize + UserModule + RoleModule + politique par service'
Add-P ''

Add-H1 '7. Workflow phare : transfert inter-etablissement'
Add-Bullet 'Medecin : destination, motif, accompagnant, fiche de transfert'
Add-Bullet 'Parc Auto : vehicule + ambulancier, mission'
Add-Bullet 'HP destination : reception (transferts entrants)'
Add-P 'Continuite du dossier sans duplication du patient.'
Add-P ''

Add-H1 '8. Plan de demonstration (10-15 min)'
Add-Bullet 'Connexion medecin -> file consultation -> workspace'
Add-Bullet 'Transfert inter-HP + impression fiche'
Add-Bullet 'Parc Auto -> affectation ambulance'
Add-Bullet 'Apercu facturation ou regie'
Add-P 'Comptes demo : med_oujda / Med123! - admin_oujda / Admin123!'
Add-P ''

Add-H1 '9. Resultats'
Add-Bullet 'Parcours critiques operationnels'
Add-Bullet 'Interoperabilite multi-etablissements demontree'
Add-Bullet 'Code structure (services, DTOs, migrations)'
Add-P ''

Add-H1 '10. Limites et perspectives'
Add-Bullet '5 modules en placeholder a completer'
Add-Bullet 'Evolutions : API REST/FHIR, tests automatises, deploiement conteneurise'
Add-P ''

Add-H1 '11. Conclusion'
Add-P 'eSante Maroc demontre la faisabilite d''un SIH national .NET 8 avec parcours cliniques et financiers integres. Le coeur metier est operationnel ; les modules secondaires constituent la suite du projet.'
Add-P ''
Add-P 'Rapport detaille : docs/RAPPORT_COMPLET_PROJET_eSante_Maroc.md'
Add-P 'Projet : SIH_ENOVA_PFE - Dev : http://localhost:5300'

if (Test-Path $outPath) { Remove-Item $outPath -Force }
$fullPath = [System.IO.Path]::GetFullPath($outPath)
$doc.SaveAs2($fullPath, 16)
$doc.Close($false)
$word.Quit()
[System.Runtime.Interopservices.Marshal]::ReleaseComObject($word) | Out-Null

Write-Host "Created: $outPath"
