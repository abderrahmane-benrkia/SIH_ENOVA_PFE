window.enovaAuth = {
  confirmDlg: function (message) {
    return confirm(message);
  },
  getJson: async function (url) {
    const response = await fetch(url, {
      method: "GET",
      credentials: "include"
    });

    const text = await response.text();
    let json = null;
    try {
      json = text ? JSON.parse(text) : null;
    } catch {
      json = null;
    }

    return {
      ok: response.ok,
      status: response.status,
      json,
      text
    };
  },
  postJson: async function (url, body, antiforgeryToken, antiforgeryField) {
    const headers = {
      "Content-Type": "application/json"
    };

    if (antiforgeryToken && antiforgeryField) {
      headers[antiforgeryField] = antiforgeryToken;
    }

    const response = await fetch(url, {
      method: "POST",
      credentials: "include",
      headers,
      body: JSON.stringify(body)
    });

    const text = await response.text();
    let json = null;
    try {
      json = text ? JSON.parse(text) : null;
    } catch {
      json = null;
    }

    return {
      ok: response.ok,
      status: response.status,
      json,
      text
    };
  },
  hardNavigate: function (url) {
    window.location.assign(url || "/menu");
  },
  rememberLogin: function (username, remember) {
    try {
      if (remember && username) {
        enovaStorage.setItem("sih_login_remember", "1");
        enovaStorage.setItem("sih_login_username", String(username).trim());
      } else {
        enovaStorage.removeItem("sih_login_remember");
        enovaStorage.removeItem("sih_login_username");
      }
    } catch {
      /* ignore */
    }
  },
  loadRememberedLogin: function () {
    try {
      return {
        remember: enovaStorage.getItem("sih_login_remember") === "1",
        username: enovaStorage.getItem("sih_login_username") || ""
      };
    } catch {
      return { remember: false, username: "" };
    }
  },
  logout: async function () {
    console.warn("[AUTH_LOGOUT] logout started");
    try {
      const response = await fetch("/auth/logout", {
        method: "POST",
        credentials: "include",
        cache: "no-store",
        headers: {
          "Content-Type": "application/json"
        },
        body: "{}"
      });

      if (!response.ok) {
        await fetch("/auth/logout", {
          method: "GET",
          credentials: "include",
          cache: "no-store"
        });
      }
      console.warn("[AUTH_LOGOUT] signout completed");
    } catch {
      try {
        await fetch("/auth/logout", {
          method: "GET",
          credentials: "include",
          cache: "no-store"
        });
      } catch {
        /* navigation to /login still happens from .NET */
      }
    } finally {
      console.warn("[AUTH_LOGOUT] auth cleared");
      try {
        sessionStorage.clear();
      } catch {
        /* ignore storage restrictions */
      }

      try {
        for (let i = localStorage.length - 1; i >= 0; i--) {
          const key = localStorage.key(i);
          if (key && /^(sih_auth_|sih_user_|sih_profile_)/i.test(key)) {
            localStorage.removeItem(key);
          }
        }
      } catch {
        /* ignore storage restrictions */
      }
      console.warn("[AUTH_LOGOUT] redirecting to /login");
    }
  }
};

function enovaConfirm(message) {
  return confirm(message);
}

window.enovaShell = {
  rootId: "sih-ds-shell",
  toggleSidebar: function () {
    const el = document.getElementById(this.rootId);
    if (!el) return;
    el.classList.toggle("ds-shell--collapsed");
    const collapsed = el.classList.contains("ds-shell--collapsed");
    enovaStorage.setItem("sih_shell_sidebar_collapsed_v1", collapsed ? "1" : "0");
  },
  applySidebarFromStorage: function () {
    const el = document.getElementById(this.rootId);
    if (!el) return;
    const s = enovaStorage.getItem("sih_shell_sidebar_collapsed_v1");
    if (s === "1") {
      el.classList.add("ds-shell--collapsed");
    } else {
      el.classList.remove("ds-shell--collapsed");
    }
  }
};

/**
 * Verrouille le défilement du document (empilable). Défini ici pour être disponible
 * avant le premier rendu interactif (modales utilisateur).
 * @param {number} delta +1 ouverture, -1 fermeture
 */
window.appModalLock = function (delta) {
  var d = (window.__appModalLockDepth || 0) + (delta | 0);
  window.__appModalLockDepth = d < 0 ? 0 : d;
  var on = window.__appModalLockDepth > 0;
  var html = document.documentElement;
  var body = document.body;

  if (on) {
    if (window.__appModalScrollY == null) {
      window.__appModalScrollY = window.scrollY || window.pageYOffset || 0;
      body.style.position = "fixed";
      body.style.top = "-" + window.__appModalScrollY + "px";
      body.style.left = "0";
      body.style.right = "0";
      body.style.width = "100%";
    }
  } else if (window.__appModalScrollY != null) {
    var y = window.__appModalScrollY;
    body.style.position = "";
    body.style.top = "";
    body.style.left = "";
    body.style.right = "";
    body.style.width = "";
    window.__appModalScrollY = null;
    window.scrollTo(0, y);
  }

  html.classList.toggle("app-scroll-locked", on);
  body.classList.toggle("app-scroll-locked", on);
};

window.umUserModalLock = function (delta) {
  window.appModalLock(delta);
};

window.enovaStorage = {
  getItem: function (key) {
    try {
      return localStorage.getItem(key);
    } catch {
      return null;
    }
  },
  setItem: function (key, value) {
    try {
      localStorage.setItem(key, value);
    } catch {
      /* quota / private mode */
    }
  },
  removeItem: function (key) {
    try {
      localStorage.removeItem(key);
    } catch {
      /* ignore */
    }
  }
};

/** Ouvre un PDF dans un nouvel onglet (facturation, régie). */
window.sihOpenPdf = function (url) {
  if (!url) {
    return;
  }
  window.open(url, "_blank", "noopener,noreferrer");
};

/** Prépare un onglet avant un traitement async (évite le blocage popup). */
window.sihOpenPdfDeferred = (function () {
  var pendingTab = null;

  return {
    prepare: function () {
      pendingTab = window.open("about:blank", "_blank");
      return pendingTab !== null;
    },
    navigate: function (url) {
      if (!url) {
        return;
      }
      if (pendingTab && !pendingTab.closed) {
        pendingTab.location.href = url;
      } else {
        window.open(url, "_blank", "noopener,noreferrer");
      }
      pendingTab = null;
    },
    cancel: function () {
      if (pendingTab && !pendingTab.closed) {
        pendingTab.close();
      }
      pendingTab = null;
    }
  };
})();

/** Fallback si erp.js absent (défini après auth.js dans App.razor). */
window.vcPrintPrescription = window.vcPrintPrescription || function () {};
window.vcPrintTransferSheet = window.vcPrintTransferSheet || function () {};
window.vcPrintInvoice = window.vcPrintInvoice || function () {};
window.vcPrintRegieFacture = window.vcPrintRegieFacture || function () {};
window.vcPrintRegieQuittance = window.vcPrintRegieQuittance || function () {};
window.vcPrintCrh = window.vcPrintCrh || function () {};
