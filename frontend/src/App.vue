<script setup>
import AppHeader from './components/AppHeader.vue'
</script>

<template>
  <div class="app-container">
    <!-- Шапка всегда видна -->
    <AppHeader />
    <!-- Сюда подставляются страницы из router.js -->
    <router-view />
  </div>
</template>

<style scoped>
.app-container {
  font-family: Arial, sans-serif;
  max-width: 800px;
  margin: 0 auto;
  padding: 20px;
}
</style>