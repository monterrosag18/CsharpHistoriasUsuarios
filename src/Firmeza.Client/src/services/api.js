const API_URL = import.meta.env.VITE_API_URL || 'https://localhost:7100';

export async function api(path, options = {}) {
  const headers = { 'Content-Type': 'application/json' };
  if (options.token) {
    headers.Authorization = `Bearer ${options.token}`;
  }

  const response = await fetch(`${API_URL}${path}`, {
    method: options.method || 'GET',
    headers,
    body: options.body ? JSON.stringify(options.body) : undefined
  });

  if (!response.ok) {
    const text = await response.text();
    throw new Error(formatError(text) || 'No fue posible completar la solicitud.');
  }

  if (response.status === 204) {
    return null;
  }

  return response.json();
}

function formatError(text) {
  if (!text) return '';
  try {
    const parsed = JSON.parse(text);
    if (Array.isArray(parsed)) return parsed.join(' ');
    if (typeof parsed === 'string') return parsed;
    if (parsed.errors) {
      return Object.values(parsed.errors).flat().join(' ');
    }
    if (parsed.title) return parsed.title;
  } catch {
    return text;
  }
  return text;
}
