<script setup>
defineProps({
  items: { type: Array, required: true }
})
</script>

<template>
  <table class="ticket-table">
    <thead>
      <tr>
        <th>Номер</th><th>Тема</th><th>Авто (ID)</th><th>Статус</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="item in items" :key="item.id">
        <td>{{ item.number }}</td>
        <td>{{ item.title }}</td>
        <td>{{ item.carId }}</td>
        <td>{{ item.status }}</td>
      </tr>
    </tbody>
  </table>
</template>

<style scoped>
.ticket-table { width: 100%; border-collapse: collapse; margin-top: 10px; }
.ticket-table th, .ticket-table td { border: 1px solid #ddd; padding: 8px; text-align: left; }
.ticket-table th { background-color: #f4f4f4; }
</style>