/**
 * Moteur d'impression SIH (iframe isolée) + entrées globales Blazor.
 * Clone le contenu cible dans une iframe dédiée puis imprime — indépendant du shell Blazor.
 */
(function (global) {
    "use strict";

    var DEBUG = true;
    var IFRAME_ID = "sih-print-iframe";

    function log() {
        if (!DEBUG) return;
        console.log.apply(console, ["[SIH Print]"].concat(Array.prototype.slice.call(arguments)));
    }

    function warn() {
        console.warn.apply(console, ["[SIH Print]"].concat(Array.prototype.slice.call(arguments)));
    }

    function resolveSource(selector) {
        if (!selector) return null;
        if (typeof selector === "string") {
            return document.querySelector(selector);
        }
        if (Array.isArray(selector)) {
            for (var i = 0; i < selector.length; i++) {
                var el = document.querySelector(selector[i]);
                if (el) return el;
            }
            return null;
        }
        return null;
    }

    function prepareClone(source) {
        var clone = source.cloneNode(true);
        var noPrint = clone.querySelectorAll(".no-print");
        for (var i = 0; i < noPrint.length; i++) {
            noPrint[i].parentNode.removeChild(noPrint[i]);
        }
        clone.removeAttribute("aria-hidden");
        clone.classList.remove("transfer-print-preview", "crh-print-preview");
        clone.style.position = "";
        clone.style.left = "";
        clone.style.top = "";
        clone.style.opacity = "";
        clone.style.pointerEvents = "";
        return clone;
    }

    function copyStyles(targetDoc) {
        var head = targetDoc.head;
        document.querySelectorAll('link[rel="stylesheet"]').forEach(function (link) {
            if (!link.href) return;
            var l = targetDoc.createElement("link");
            l.rel = "stylesheet";
            l.href = link.href;
            head.appendChild(l);
        });
        document.querySelectorAll("style").forEach(function (style) {
            head.appendChild(style.cloneNode(true));
        });
    }

    function removeIframe() {
        var old = document.getElementById(IFRAME_ID);
        if (old && old.parentNode) {
            old.parentNode.removeChild(old);
        }
    }

    /**
     * @param {string} bodyClass
     * @param {string|string[]} selector
     * @param {number} [delayMs]
     */
    function run(bodyClass, selector, delayMs) {
        var wait = typeof delayMs === "number" ? delayMs : 200;
        var source = resolveSource(selector);

        log("run()", {
            bodyClass: bodyClass,
            selector: selector,
            sourceFound: !!source,
            textLength: source ? (source.textContent || "").trim().length : 0
        });

        if (!source) {
            warn("Conteneur introuvable — impression annulée.", selector);
            return;
        }

        removeIframe();

        var iframe = document.createElement("iframe");
        iframe.id = IFRAME_ID;
        iframe.setAttribute("title", "Impression SIH");
        iframe.style.cssText = "position:fixed;left:-10000px;top:0;width:0;height:0;border:0;visibility:hidden";
        document.body.appendChild(iframe);

        var iDoc = iframe.contentDocument || iframe.contentWindow.document;
        iDoc.open();
        iDoc.write("<!DOCTYPE html><html lang=\"fr\"><head><meta charset=\"utf-8\"></head><body></body></html>");
        iDoc.close();

        copyStyles(iDoc);
        iDoc.body.className = bodyClass;
        iDoc.body.appendChild(prepareClone(source));

        log("iframe prêt", { htmlLength: iDoc.body.innerHTML.length });

        global.setTimeout(function () {
            try {
                var win = iframe.contentWindow;
                if (!win) {
                    warn("iframe.contentWindow indisponible");
                    removeIframe();
                    return;
                }

                function cleanup() {
                    removeIframe();
                    win.removeEventListener("afterprint", cleanup);
                    log("cleanup terminé");
                }

                win.addEventListener("afterprint", cleanup);
                log("iframe.print()…");
                win.focus();
                win.print();

                global.setTimeout(function () {
                    if (document.getElementById(IFRAME_ID)) {
                        cleanup();
                    }
                }, 60000);
            } catch (err) {
                warn("Erreur impression", err);
                removeIframe();
            }
        }, wait);
    }

    global.SihPrint = {
        run: run,
        debug: DEBUG,
        setDebug: function (on) {
            DEBUG = !!on;
            this.debug = DEBUG;
        }
    };

    global.vcPrintPrescription = function () {
        run("vc-print-rx", ".prescription-preview", 200);
    };

    global.vcPrintTransferSheet = function () {
        run("vc-print-transfer", ["#transfer-print-sheet", ".transfer-print-preview"], 250);
    };

    global.vcPrintInvoice = function () {
        run("vc-print-invoice", [".vc-invoice-print", ".vc-receipt-print"], 200);
    };

    global.vcPrintRegieFacture = function () {
        run("vc-print-regie-facture", ".reg-facture-consult-print", 200);
    };

    global.vcPrintRegieQuittance = function () {
        run("vc-print-regie-quittance", ".reg-quittance-print", 200);
    };

    global.vcPrintCrh = function () {
        run("vc-print-crh", ".crh-print-preview", 250);
    };
})(window);

/** appModalLock est défini dans auth.js (chargé avant ce fichier). */
