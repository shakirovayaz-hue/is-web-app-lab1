let mockNextId = 10;

const delay = (ms) => new Promise((resolve) => setTimeout(resolve, ms));

export async function mockGetTickets() {
  await delay(500);

  return {
    ok: true,
    status: 200,
    data: [
      { id: 1, number: 'REQ-2026-001', title: 'Поездка в аэропорт', carId: 3, description: 'Забрать делегацию', status: 'New' },
      { id: 2, number: 'REQ-2026-002', title: 'Доставка документов в офис', carId: 1, description: 'Срочные договоры', status: 'InProgress' }
    ]
  };
}

export async function mockCreateTicket(body) {
  await delay(600);

  if (!body.title || body.title.trim().length < 5) {
    return { ok: false, status: 400, data: { message: 'Тема должна быть от 5 до 80 символов' } };
  }

  if (body.force500) {
    return { ok: false, status: 500, data: { message: 'Внутренняя ошибка сервера' } };
  }

  const newId = mockNextId++;
  return {
    ok: true,
    status: 201,
    data: {
      id: newId,
      number: `REQ-2026-${String(newId).padStart(3, '0')}`,
      title: body.title.trim(),
      carId: body.carId,
      description: body.description.trim(),
      status: 'New' 
    }
  };
}