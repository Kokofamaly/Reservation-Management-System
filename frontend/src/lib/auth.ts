export function getStoredUser(): { email: string; name: string; role: string } | null {
  const raw = localStorage.getItem('user');
  if (!raw) return null;
  try {
    return JSON.parse(raw);
  } catch {
    return null;
  }
}

export function getUserRole(): string | null {
  const user = getStoredUser();
  return user?.role ?? null;
}

export function isAdmin(): boolean {
  return getUserRole() === 'admin';
}

export function storeAuth(token: string, user: { email: string; name: string; role: string }) {
  localStorage.setItem('token', token);
  localStorage.setItem('user', JSON.stringify(user));
}

export function clearAuth() {
  localStorage.removeItem('token');
  localStorage.removeItem('user');
}
