/** Compat module ES — délègue aux fonctions globales erp.js (évite SihPrint undefined). */

export function printPrescription() {
    if (typeof window.vcPrintPrescription === "function") {
        window.vcPrintPrescription();
        return;
    }
    console.error("[SIH Print] vcPrintPrescription non disponible — erp.js chargé ?");
}

export function printTransferSheet() {
    if (typeof window.vcPrintTransferSheet === "function") {
        window.vcPrintTransferSheet();
        return;
    }
    console.error("[SIH Print] vcPrintTransferSheet non disponible — erp.js chargé ?");
}
