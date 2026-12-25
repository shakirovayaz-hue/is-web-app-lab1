<template>
  <main>
    <h2>Создание новой заявки</h2>
    <form @submit.prevent>
      <div class="form-group">
        <label for="title">Тема (5–80 символов)</label>
        <input id="title" name="title" type="text" autofocus required />
      </div>
      <div class="form-group">
        <label for="carId">ID автомобиля из справочника</label>
        <input id="carId" name="carId" type="number" min="1" required />
      </div>
      <div class="form-group">
        <label for="description">Описание (10–500 символов)</label>
        <textarea id="description" name="description" rows="4" required></textarea>
      </div>
      <button type="submit">Создать</button>
    </form>
  </main>
</template>

<style scoped>
.form-group { margin-bottom: 15px; }
label { display: block; margin-bottom: 5px; font-weight: bold; }
input, textarea { width: 100%; max-width: 400px; padding: 8px; box-sizing: border-box; }
button { padding: 10px 20px; background-color: #007bff; color: white; border: none; cursor: pointer; }
</style>