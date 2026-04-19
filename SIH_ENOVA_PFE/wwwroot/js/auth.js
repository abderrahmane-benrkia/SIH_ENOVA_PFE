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
  }
};

function enovaConfirm(message) {
  return confirm(message);
}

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
