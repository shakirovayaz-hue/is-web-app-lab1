<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { createTicket } from '../api/tickets.js'
import { addItem } from '../ticketsStore.js'

const router = useRouter()

const form = ref({ title: '', carId: 0, description: '' })
const errors = ref({ title: '', carId: '', description: '', general: '' })
const isSubmitting = ref(false)

async function onCreate() {
  errors.value = { title: '', carId: '', description: '', general: '' }
  
  const title = form.value.title.trim()
  const carId = form.value.carId
  const description = form.value.description.trim()

  // Клиентская валидация (чтобы не дергать API зря)
  if (title.length < 5 || title.length > 80) {
    errors.value.title = 'Тема: от 5 до 80 символов'
    return
  }
  if (!Number.isInteger(carId) || carId <= 0) {
    errors.value.carId = 'ID автомобиля: целое число больше 0'
    return
  }
  if (description.length < 10 || description.length > 500) {
    errors.value.description = 'Описание: от 10 до 500 символов'
    return
  }

  // Защита от двойного клика
  if (isSubmitting.value) return
  isSubmitting.value = true

  try {
    // Для теста ошибки 500 можно временно раскомментировать следующую строку:
    // const payload = { title, carId, description, force500: true }
    const payload = { title, carId, description }
    
    const response = await createTicket(payload)

    if (!response.ok) {
      // Обработка ответов 400 или 500 от "сервера"
      errors.value.general = response.status === 400 
        ? 'Проверьте поля: ' + (response.data?.message || 'некорректные данные')
        : 'Сервер не смог обработать запрос (ошибка 500)'
      return
    }

    // УСПЕХ: берем данные ЦЕЛИКОМ из ответа "сервера"
    addItem(response.data)
    
    // Очистка и переход
    form.value = { title: '', carId: 0, description: '' }
    router.push('/')
    
  } catch (err) {
    errors.value.general = 'Нет связи с сервером. Попробуйте позже.'
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <main>
    <h2>Создание новой заявки</h2>
    <form @submit.prevent="onCreate">
      <div v-if="errors.general" class="error general-error">{{ errors.general }}</div>

      <div class="form-group">
        <label for="title">Тема (5–80 символов)</label>
        <input id="title" name="title" type="text" v-model="form.title" autofocus />
        <div v-if="errors.title" class="error">{{ errors.title }}</div>
      </div>

      <div class="form-group">
        <label for="carId">ID автомобиля из справочника</label>
        <input id="carId" name="carId" type="number" v-model.number="form.carId" min="1" />
        <div v-if="errors.carId" class="error">{{ errors.carId }}</div>
      </div>

      <div class="form-group">
        <label for="description">Описание (10–500 символов)</label>
        <textarea id="description" name="description" v-model="form.description" rows="4"></textarea>
        <div v-if="errors.description" class="error">{{ errors.description }}</div>
      </div>

      <button type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Создаём...' : 'Создать' }}
      </button>
    </form>
  </main>
</template>

<style scoped>
.form-group { margin-bottom: 15px; }
label { display: block; margin-bottom: 5px; font-weight: bold; }
input, textarea { width: 100%; max-width: 400px; padding: 8px; box-sizing: border-box; }
button { padding: 10px 20px; background-color: #007bff; color: white; border: none; cursor: pointer; }
button:disabled { background-color: #ccc; cursor: not-allowed; }
.error { color: #dc3545; font-size: 0.9em; margin-top: 5px; }
.general-error { margin-bottom: 15px; font-weight: bold; }
</style>