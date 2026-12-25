<script setup>
import { ref, onMounted } from 'vue'
import { getTickets } from '../api/tickets.js'
import { setItems } from '../ticketsStore.js'
import TicketTable from '../components/TicketTable.vue'
import { items } from '../ticketsStore.js'

const screenState = ref('loading') // 'loading' | 'empty' | 'data' | 'error'
const errorMessage = ref('')

onMounted(async () => {
  screenState.value = 'loading'
  const response = await getTickets()
  
  if (!response.ok) {
    screenState.value = 'error'
    errorMessage.value = response.status === 0 ? 'Нет связи с сервером' : 'Ошибка при загрузке данных'
  } else if (response.data.length === 0) {
    screenState.value = 'empty'
  } else {
    setItems(response.data)
    screenState.value = 'data'
  }
})
</script>

<template>
  <main>
    <h2>Список заявок</h2>
    
    <div v-if="screenState === 'loading'" class="state-msg">Загрузка данных...</div>
    
    <div v-else-if="screenState === 'error'" class="state-msg error">
      {{ errorMessage }}
    </div>
    
    <div v-else-if="screenState === 'empty'" class="state-msg">
      Записей пока нет.
    </div>
    
    <TicketTable v-else-if="screenState === 'data'" :items="items" />
  </main>
</template>

<style scoped>
.state-msg { padding: 20px; text-align: center; font-size: 1.1em; }
.error { color: #dc3545; }
</style>