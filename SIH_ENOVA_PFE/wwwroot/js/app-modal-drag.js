/**
 * eSanté Maroc — modales déplaçables (JS natif).
 * Usage: AppModalDrag.bind(modalRootElement, options?)
 *        AppModalDrag.prepareOpen(overlay, modalRoot)
 *        AppModalDrag.teardownOverlay(overlay)
 *        AppModalDrag.reset(modalRootElement)
 */
(function (global) {
    "use strict";

    var DEFAULT_HANDLE = "[data-app-modal-drag-handle]";
    var DEFAULT_IGNORE =
        "[data-app-modal-drag-ignore], button, a, input, select, textarea, label, [contenteditable='true']";

    function clamp(value, min, max) {
        return Math.min(Math.max(value, min), max);
    }

    function parseOptions(optionsOrSelector) {
        if (typeof optionsOrSelector === "string") {
            return { handleSelector: optionsOrSelector };
        }
        return optionsOrSelector || {};
    }

    function scrollPageBy(deltaY, deltaX) {
        if (deltaY) {
            global.scrollBy(0, deltaY);
        }

        if (deltaX) {
            global.scrollBy(deltaX, 0);
        }
    }

    function getTeleportHost() {
        return document.getElementById("app-modal-teleport-host") || document.body;
    }

    function resolveOverlayAndModal(overlay, modalRoot) {
        var o = overlay && overlay.classList ? overlay : null;
        if (!o) {
            o = document.querySelector(".um-user-drawer-scope.app-modal-overlay");
        }

        var m = modalRoot && modalRoot.classList ? modalRoot : null;
        if (!m && o) {
            m =
                o.querySelector(".app-modal-root--user-form") ||
                o.querySelector(".app-modal-root");
        }

        return { overlay: o, modalRoot: m };
    }

    function isLiveOverlay(overlay) {
        return !!(
            overlay &&
            overlay.dataset &&
            overlay.classList &&
            typeof overlay.isConnected === "boolean"
        );
    }

    function portalOverlayToBody(overlay) {
        if (!isLiveOverlay(overlay) || overlay.dataset.appModalPortaled === "1") {
            return;
        }

        overlay.__portalRestore = {
            parent: overlay.parentNode,
            next: overlay.nextSibling
        };
        getTeleportHost().appendChild(overlay);
        overlay.dataset.appModalPortaled = "1";
    }

    function clearAdminModalOpenClass() {
        if (!document.querySelector(".admin-modal-scope.app-modal-overlay")) {
            document.documentElement.classList.remove("admin-modal-open");
        }
    }

    /** Téléporte + centre une modale admin (CSS flex, sans position fixed JS). */
    function prepareCenteredOpen(overlay, modalRoot) {
        if (!isLiveOverlay(overlay)) {
            return false;
        }

        if (!modalRoot || !modalRoot.classList) {
            modalRoot = overlay.querySelector(".app-modal-root");
        }

        if (modalRoot) {
            reset(modalRoot);
        }

        portalOverlayToBody(overlay);

        if (overlay) {
            overlay.scrollTop = 0;
        }

        if (modalRoot) {
            var body = modalRoot.querySelector(".app-modal-body");
            if (body) {
                body.scrollTop = 0;
            }
        }

        document.documentElement.classList.add("admin-modal-open");
        return overlay.dataset.appModalPortaled === "1";
    }

    function teardownAdminModal(overlay, modalRoot) {
        if (modalRoot) {
            reset(modalRoot);
        }

        if (isLiveOverlay(overlay)) {
            clearLayoutTimers(overlay);
            disablePageScrollBehind(overlay);
            restoreOverlayPortal(overlay);
            overlay.classList.remove("um-user-drawer-scope--ready", "um-user-drawer-scope--positioning");
        }

        clearAdminModalOpenClass();
    }

    function restoreOverlayPortal(overlay) {
        if (!isLiveOverlay(overlay) || overlay.dataset.appModalPortaled !== "1") {
            return;
        }

        var restore = overlay.__portalRestore;
        if (restore && restore.parent) {
            if (restore.next && restore.next.parentNode === restore.parent) {
                restore.parent.insertBefore(overlay, restore.next);
            } else {
                restore.parent.appendChild(overlay);
            }
        }

        delete overlay.__portalRestore;
        delete overlay.dataset.appModalPortaled;
    }

    function getViewportBox() {
        var vp = global.visualViewport;
        return {
            top: (vp && vp.offsetTop) || 0,
            left: (vp && vp.offsetLeft) || 0,
            width: (vp && vp.width) || global.innerWidth,
            height: (vp && vp.height) || global.innerHeight
        };
    }

    function boundsForDrag(left, top, w, h, padding) {
        var box = getViewportBox();
        var minLeft = box.left + Math.min(padding, box.width - w - padding);
        var maxLeft = box.left + Math.max(padding, box.width - w - padding);
        var minTop = box.top + Math.min(padding, box.height - h - padding);
        var maxTop = box.top + Math.max(padding, box.height - h - padding);

        if (minTop > maxTop) {
            minTop = box.top + box.height - h - padding;
            maxTop = box.top + padding;
        }

        if (minLeft > maxLeft) {
            minLeft = box.left + box.width - w - padding;
            maxLeft = box.left + padding;
        }

        return {
            left: clamp(left, Math.min(minLeft, maxLeft), Math.max(minLeft, maxLeft)),
            top: clamp(top, Math.min(minTop, maxTop), Math.max(minTop, maxTop))
        };
    }

    function disablePageScrollBehind(overlay) {
        if (overlay && overlay.__pageScrollCleanup) {
            overlay.__pageScrollCleanup();
        }
    }

    function enablePageScrollBehind(overlay) {
        if (!overlay) {
            return;
        }

        disablePageScrollBehind(overlay);

        function onWheel(e) {
            if (e.target.closest(".app-modal-root")) {
                return;
            }

            scrollPageBy(e.deltaY, e.deltaX);
            e.preventDefault();
        }

        overlay.addEventListener("wheel", onWheel, { passive: false, capture: true });

        overlay.__pageScrollCleanup = function () {
            overlay.removeEventListener("wheel", onWheel, { capture: true });
            delete overlay.__pageScrollCleanup;
        };
    }

    function clearLayoutTimers(overlay) {
        if (!overlay) {
            return;
        }

        if (overlay.__layoutTimer) {
            global.clearTimeout(overlay.__layoutTimer);
            delete overlay.__layoutTimer;
        }

        if (overlay.__layoutTimers) {
            overlay.__layoutTimers.forEach(function (id) {
                global.clearTimeout(id);
            });
            delete overlay.__layoutTimers;
        }
    }

    function markOverlayReady(overlay) {
        if (!overlay) {
            return;
        }

        overlay.classList.remove("um-user-drawer-scope--positioning");
        overlay.classList.add("um-user-drawer-scope--ready");
        document.documentElement.classList.add("um-user-modal-open");
    }

    function teardownOverlay(overlay) {
        if (!isLiveOverlay(overlay)) {
            document.documentElement.classList.remove("um-user-modal-open");
            return;
        }

        disablePageScrollBehind(overlay);
        clearLayoutTimers(overlay);
        restoreOverlayPortal(overlay);
        overlay.classList.remove("um-user-drawer-scope--ready", "um-user-drawer-scope--positioning");
        document.documentElement.classList.remove("um-user-modal-open");
    }

    function bind(modalRoot, optionsOrSelector) {
        if (!modalRoot) {
            return;
        }

        if (modalRoot.__appModalDragCleanup) {
            modalRoot.__appModalDragCleanup();
        }

        var options = parseOptions(optionsOrSelector);
        var handleSelector = options.handleSelector || DEFAULT_HANDLE;
        var ignoreSelector = options.ignoreSelector || DEFAULT_IGNORE;
        var padding = typeof options.padding === "number" ? options.padding : 8;

        var handle = modalRoot.matches(handleSelector)
            ? modalRoot
            : modalRoot.querySelector(handleSelector);

        if (!handle) {
            return;
        }

        var dragging = false;
        var pointerId = null;
        var startX = 0;
        var startY = 0;
        var startLeft = 0;
        var startTop = 0;
        var pendingX = 0;
        var pendingY = 0;
        var rafId = 0;

        function commitFixedPosition() {
            var rect = modalRoot.getBoundingClientRect();
            modalRoot.style.animation = "none";
            modalRoot.style.position = "fixed";
            modalRoot.style.left = rect.left + "px";
            modalRoot.style.top = rect.top + "px";
            modalRoot.style.margin = "0";
            modalRoot.style.transform = "none";
            modalRoot.style.right = "auto";
            modalRoot.style.bottom = "auto";
            modalRoot.classList.add("app-modal-root--dragged");
            return rect;
        }

        function applyPosition(left, top) {
            var w = modalRoot.offsetWidth;
            var h = modalRoot.offsetHeight;
            var pos = boundsForDrag(left, top, w, h, padding);
            modalRoot.style.left = pos.left + "px";
            modalRoot.style.top = pos.top + "px";
        }

        function flushMove() {
            rafId = 0;
            if (!dragging) {
                return;
            }
            applyPosition(
                startLeft + (pendingX - startX),
                startTop + (pendingY - startY)
            );
        }

        function scheduleMove(clientX, clientY) {
            pendingX = clientX;
            pendingY = clientY;
            if (!rafId) {
                rafId = global.requestAnimationFrame(flushMove);
            }
        }

        function endDrag(e) {
            if (!dragging) {
                return;
            }

            if (e && pointerId !== null && e.pointerId !== pointerId) {
                return;
            }

            dragging = false;
            pointerId = null;

            if (rafId) {
                global.cancelAnimationFrame(rafId);
                rafId = 0;
            }

            flushMove();

            handle.classList.remove("app-modal-drag-handle--grabbing");
            modalRoot.classList.remove("app-modal-root--dragging");
            document.body.classList.remove("app-modal-drag-active");

            try {
                if (e && handle.hasPointerCapture && handle.hasPointerCapture(e.pointerId)) {
                    handle.releasePointerCapture(e.pointerId);
                }
            } catch (err) {
                /* ignore */
            }

            handle.removeEventListener("pointermove", onPointerMove);
            handle.removeEventListener("pointerup", endDrag);
            handle.removeEventListener("pointercancel", endDrag);
            document.removeEventListener("pointerup", endDrag);
            document.removeEventListener("pointercancel", endDrag);
        }

        function onPointerMove(e) {
            if (!dragging || e.pointerId !== pointerId) {
                return;
            }
            scheduleMove(e.clientX, e.clientY);
            e.preventDefault();
        }

        function onPointerDown(e) {
            if (e.button !== 0 && e.pointerType === "mouse") {
                return;
            }

            if (e.target.closest(ignoreSelector)) {
                return;
            }

            var rect = commitFixedPosition();
            dragging = true;
            pointerId = e.pointerId;
            startX = e.clientX;
            startY = e.clientY;
            startLeft = rect.left;
            startTop = rect.top;
            pendingX = startX;
            pendingY = startY;

            handle.classList.add("app-modal-drag-handle--grabbing");
            modalRoot.classList.add("app-modal-root--dragging");
            document.body.classList.add("app-modal-drag-active");

            try {
                handle.setPointerCapture(e.pointerId);
            } catch (err) {
                /* ignore */
            }

            handle.addEventListener("pointermove", onPointerMove);
            handle.addEventListener("pointerup", endDrag);
            handle.addEventListener("pointercancel", endDrag);
            document.addEventListener("pointerup", endDrag);
            document.addEventListener("pointercancel", endDrag);

            e.preventDefault();
        }

        handle.classList.add("app-modal-drag-handle");
        handle.addEventListener("pointerdown", onPointerDown);

        modalRoot.__appModalDragCleanup = function () {
            endDrag({ pointerId: pointerId });
            handle.classList.remove("app-modal-drag-handle", "app-modal-drag-handle--grabbing");
            handle.removeEventListener("pointerdown", onPointerDown);
            delete modalRoot.__appModalDragCleanup;
        };
    }

    function reset(modalRoot) {
        if (!modalRoot) {
            return;
        }

        if (modalRoot.__appModalDragCleanup) {
            modalRoot.__appModalDragCleanup();
        }

        modalRoot.classList.remove("app-modal-root--dragged", "app-modal-root--dragging");
        modalRoot.style.position = "";
        modalRoot.style.left = "";
        modalRoot.style.top = "";
        modalRoot.style.margin = "";
        modalRoot.style.transform = "";
        modalRoot.style.right = "";
        modalRoot.style.bottom = "";
        modalRoot.style.animation = "";
        modalRoot.style.willChange = "";
    }

    /** Place modal in viewport (always relative to screen, not page scroll). */
    function layoutInitialPosition(modalRoot) {
        if (!modalRoot) {
            return;
        }

        function apply() {
            if (!modalRoot.isConnected) {
                return;
            }

            var rect = modalRoot.getBoundingClientRect();
            var w = rect.width || modalRoot.offsetWidth;
            var h = rect.height || modalRoot.offsetHeight;
            var pad = 16;
            var box = getViewportBox();
            var left = box.left + Math.max(pad, (box.width - w) / 2);
            var top = box.top + pad;

            if (h + pad * 2 <= box.height) {
                top = box.top + Math.max(pad, (box.height - h) / 2);
            }

            modalRoot.style.animation = "none";
            modalRoot.style.position = "fixed";
            modalRoot.style.left = left + "px";
            modalRoot.style.top = top + "px";
            modalRoot.style.margin = "0";
            modalRoot.style.transform = "none";
            modalRoot.style.right = "auto";
            modalRoot.style.bottom = "auto";
            modalRoot.classList.remove("app-modal-root--dragged", "app-modal-root--dragging");
        }

        apply();
        global.requestAnimationFrame(function () {
            global.requestAnimationFrame(apply);
        });
    }

    function scheduleLayoutInitialPosition(modalRoot, overlay) {
        if (!modalRoot) {
            return;
        }

        clearLayoutTimers(overlay);

        function runLayout() {
            layoutInitialPosition(modalRoot);
        }

        runLayout();
        global.requestAnimationFrame(function () {
            global.requestAnimationFrame(runLayout);
        });

        if (!overlay) {
            return;
        }

        overlay.__layoutTimers = [50, 150, 300].map(function (delay) {
            return global.setTimeout(runLayout, delay);
        });

        overlay.__layoutTimer = global.setTimeout(function () {
            runLayout();
            markOverlayReady(overlay);
        }, 320);
    }

    /** Re-position after Blazor re-render (same user or content height change). */
    function relayout(overlay, modalRoot) {
        var resolved = resolveOverlayAndModal(overlay, modalRoot);
        if (resolved.modalRoot) {
            layoutInitialPosition(resolved.modalRoot);
        }

        markOverlayReady(resolved.overlay);
    }

    /** Reset scroll + drag state when a modal opens (add or edit). */
    function prepareOpen(overlay, modalRoot) {
        var resolved = resolveOverlayAndModal(overlay, modalRoot);
        overlay = resolved.overlay;
        modalRoot = resolved.modalRoot;

        if (overlay) {
            overlay.classList.add("um-user-drawer-scope--positioning");
            overlay.classList.remove("um-user-drawer-scope--ready");
        }

        reset(modalRoot);
        portalOverlayToBody(overlay);

        if (overlay) {
            overlay.scrollTop = 0;
            enablePageScrollBehind(overlay);
        }

        if (!modalRoot) {
            return;
        }

        var body = modalRoot.querySelector(".app-modal-body");
        if (body) {
            body.scrollTop = 0;
        }

        scheduleLayoutInitialPosition(modalRoot, overlay);
    }

    global.AppModalDrag = {
        bind: bind,
        reset: reset,
        prepareOpen: prepareOpen,
        prepareCenteredOpen: prepareCenteredOpen,
        teardownAdminModal: teardownAdminModal,
        relayout: relayout,
        layoutInitialPosition: layoutInitialPosition,
        teardownOverlay: teardownOverlay,
        defaults: {
            handleSelector: DEFAULT_HANDLE,
            ignoreSelector: DEFAULT_IGNORE
        }
    };

    global.appModalEnableDrag = function (modalRoot, handleSelector) {
        bind(modalRoot, handleSelector);
    };
    global.appModalResetDrag = reset;
})(window);
