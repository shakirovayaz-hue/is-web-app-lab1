<template>
  <main>
    <h2>Вход в систему</h2>
    <form @submit.prevent>
      <div class="form-group">
        <label for="login">Логин</label>
        <input id="login" name="login" type="text" autofocus required />
      </div>
      <div class="form-group">
        <label for="password">Пароль</label>
        <input id="password" name="password" type="password" required />
      </div>
      <button type="submit">Войти</button>
    </form>
  </main>
</template>

<style scoped>
.form-group { margin-bottom: 15px; }
label { display: block; margin-bottom: 5px; font-weight: bold; }
input { width: 100%; max-width: 400px; padding: 8px; box-sizing: border-box; }
button { padding: 10px 20px; background-color: #007bff; color: white; border: none; cursor: pointer; }
</style>