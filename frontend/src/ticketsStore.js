import { ref } from 'vue'

export const items = ref([])

export function setItems(newItems) {
  items.value = newItems
}

export function addItem(apiResponseData) {
  items.value.push(apiResponseData)
}