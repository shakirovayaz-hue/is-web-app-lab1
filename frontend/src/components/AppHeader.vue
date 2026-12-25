<template>
  <header class="app-header">
    <h1>Гаражная служба: заявки на авто</h1>
    <nav>
      <router-link to="/">Список заявок</router-link>
      <router-link to="/new">Создать заявку</router-link>
      <router-link to="/login">Вход</router-link>
    </nav>
  </header>
</template>

<style scoped>
.app-header { margin-bottom: 20px; border-bottom: 2px solid #ccc; padding-bottom: 10px; }
nav { margin-top: 10px; }
nav a { margin-right: 15px; text-decoration: none; color: #007bff; font-weight: bold; }
nav a.router-link-active { color: #0056b3; text-decoration: underline; }
</style>