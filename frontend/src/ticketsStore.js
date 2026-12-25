import { ref } from 'vue'

export const items = ref([
  { id: 1, number: 'REQ-2026-001', title: 'Поездка в аэропорт', carId: 3, status: 'New' },
  { id: 2, number: 'REQ-2026-002', title: 'Доставка документов в офис', carId: 1, status: 'InProgress' }
])