/** Impression ordonnance — workspace consultation (module ES, import Blazor). */
export function printPrescription() {
    document.body.classList.add("vc-print-rx");

    function cleanup() {
        document.body.classList.remove("vc-print-rx");
        window.removeEventListener("afterprint", cleanup);
    }

    window.addEventListener("afterprint", cleanup);
    window.setTimeout(function () {
        window.print();
    }, 100);
}
