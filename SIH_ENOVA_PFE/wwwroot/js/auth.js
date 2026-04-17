window.enovaAuth = {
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
