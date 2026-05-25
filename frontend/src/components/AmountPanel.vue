<template>
  <div class="amount-panel">
    <div class="quick-amounts">
      <button
        v-for="qa in quickAmounts"
        :key="qa"
        class="quick-btn"
        @click="selectQuick(qa)"
        :class="{ selected: amount === String(qa) }"
        :disabled="loading"
      >
        ${{ qa }}
      </button>
    </div>

    <div class="custom-input-group">
      <label class="input-label">{{ label }}</label>
      <div class="input-wrapper">
        <span class="dollar-sign">$</span>
        <input
          v-model="amount"
          type="number"
          min="0.01"
          step="0.01"
          class="atm-input amount-input"
          placeholder="0.00"
          :disabled="loading"
          @keyup.enter="handleSubmit"
        />
      </div>
    </div>

    <div v-if="error" class="msg-error">{{ error }}</div>
    <div v-if="success" class="msg-success">✓ {{ success }}</div>

    <div class="action-row">
      <button class="btn-secondary" @click="$emit('cancel')" :disabled="loading">
        ← Back
      </button>
      <button
        class="btn-primary"
        @click="handleSubmit"
        :disabled="!validAmount || loading"
      >
        <span v-if="!loading">{{ actionLabel }}</span>
        <span v-else>Processing...</span>
      </button>
    </div>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue'

const props = defineProps({
  label: String,
  actionLabel: String,
  quickAmounts: Array,
  loading: Boolean,
  error: String,
  success: String
})

const emit = defineEmits(['submit', 'cancel'])

const amount = ref('')

const validAmount = computed(() => {
  const n = parseFloat(amount.value)
  return !isNaN(n) && n > 0
})

function selectQuick(val) {
  amount.value = String(val)
}

function handleSubmit() {
  if (!validAmount.value) return
  emit('submit', parseFloat(amount.value))
}
</script>

<style scoped>
.amount-panel {
  display: flex;
  flex-direction: column;
  gap: 14px;
}

.quick-amounts {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 6px;
}

.quick-btn {
  background: rgba(255,255,255,0.03);
  border: 1px solid rgba(201,168,76,0.2);
  border-radius: 6px;
  color: var(--text-secondary);
  font-family: 'Cinzel', serif;
  font-size: 0.8rem;
  padding: 10px;
  cursor: pointer;
  transition: all 0.15s ease;
}

.quick-btn:hover, .quick-btn.selected {
  background: rgba(201,168,76,0.12);
  border-color: var(--gold);
  color: var(--gold);
}

.quick-btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.custom-input-group {
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.input-label {
  font-family: 'Cinzel', serif;
  font-size: 0.75rem;
  color: var(--text-secondary);
  letter-spacing: 0.08em;
  text-transform: uppercase;
}

.input-wrapper {
  position: relative;
  display: flex;
  align-items: center;
}

.dollar-sign {
  position: absolute;
  left: 14px;
  color: var(--gold);
  font-size: 1.1rem;
  font-family: 'EB Garamond', serif;
  z-index: 1;
}

.amount-input {
  padding-left: 30px !important;
  font-size: 1.2rem !important;
  letter-spacing: 0.05em;
}

.amount-input::-webkit-outer-spin-button,
.amount-input::-webkit-inner-spin-button {
  -webkit-appearance: none;
}

.action-row {
  display: flex;
  gap: 10px;
  margin-top: 4px;
}

.action-row .btn-secondary {
  flex: 0 0 auto;
}

.action-row .btn-primary {
  flex: 1;
}
</style>
