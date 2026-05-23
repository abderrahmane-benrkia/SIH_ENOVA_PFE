window.vcPrintInvoice = function () {
    window.print();
};

/** Impression ordonnance (workspace consultation) — masque le shell et n'imprime que .rx-print-area */
window.vcPrintPrescription = function () {
    document.body.classList.add("vc-print-rx");

    function cleanup() {
        document.body.classList.remove("vc-print-rx");
        window.removeEventListener("afterprint", cleanup);
    }

    window.addEventListener("afterprint", cleanup);

    // Différer : window.print() est modal et bloque le thread. Si l'appel est
    // synchrone pendant l'interop Blazor Server, le circuit SignalR expire.
    window.setTimeout(function () {
        window.print();
    }, 100);
};

/** appModalLock est défini dans auth.js (chargé avant ce fichier). */
