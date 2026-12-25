import { mockGetTickets, mockCreateTicket } from './mockTickets.js';

const baseUrl = import.meta.env.VITE_API_BASE_URL;
const USE_MOCK = true;

export async function getTickets() {
  if (USE_MOCK) {
    return await mockGetTickets();
  }

  try {
    const response = await fetch(`${baseUrl}/api/tickets`);
    if (!response.ok) {
      throw new Error(`HTTP error! status: ${response.status}`);
    }
    const data = await response.json();
    return { ok: true, status: 200, data };
  } catch (error) {
    return { ok: false, status: 0, error: 'Нет связи с сервером' };
  }
}

export async function createTicket(body) {
  if (USE_MOCK) {
    return await mockCreateTicket(body);
  }

  try {
    const response = await fetch(`${baseUrl}/api/tickets`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body)
    });
    
    const data = await response.json();
    
    if (!response.ok) {
      return { ok: false, status: response.status, data };
    }
    
    return { ok: true, status: response.status, data };
  } catch (error) {
    return { ok: false, status: 0, error: 'Нет связи с сервером. Проверьте подключение.' };
  }
}