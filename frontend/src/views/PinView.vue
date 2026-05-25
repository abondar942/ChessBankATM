<template>
  <div class="atm-machine fade-in">
    <div class="atm-header">
      <div class="atm-brand">♔ ChessBank ♔</div>
      <div class="atm-tagline">Secure Authentication</div>
    </div>

    <div class="atm-screen">
      <div class="pin-content">
        <div class="screen-title">Enter PIN</div>

        <div class="card-indicator">
          <span class="card-icon">▣</span>
          <span class="card-text">Card Inserted</span>
          <span class="card-check">✓</span>
        </div>

        <div class="chess-divider"><span>♟</span></div>

        <!-- PIN dots display -->
        <div class="pin-display">
          <div
            v-for="i in 4"
            :key="i"
            :class="['pin-dot', { filled: pin.length >= i }]"
          />
        </div>

        <!-- Numpad -->
        <div class="numpad">
          <button
            v-for="key in numpadKeys"
            :key="key"
            :class="['numpad-key', { 'numpad-action': key === '⌫' || key === 'CLR' }]"
            @click="handleKey(key)"
            :disabled="loading"
          >
            {{ key }}
          </button>
        </div>

        <button
          class="btn-primary enter-btn"
          @click="submitPin"
          :disabled="pin.length < 4 || loading"
        >
          <span v-if="!loading">Confirm PIN →</span>
          <span v-else>Verifying...</span>
        </button>

        <div v-if="error" class="msg-error">{{ error }}</div>

        <div class="chess-divider"><span>✦</span></div>

        <button class="btn-secondary" @click="ejectCard">
          ← Eject Card
        </button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { atmService } from '../services/api.js'
import { accountStore } from '../services/store.js'

const router = useRouter()
const pin = ref('')
const error = ref('')
const loading = ref(false)

// Hard-coded card number for the demo account
const CARD_NUMBER = '4532015112830366'

const numpadKeys = ['1','2','3','4','5','6','7','8','9','CLR','0','⌫']

function handleKey(key) {
  if (key === '⌫') {
    pin.value = pin.value.slice(0, -1)
  } else if (key === 'CLR') {
    pin.value = ''
  } else if (pin.value.length < 4) {
    pin.value += key
  }
  error.value = ''
}

async function submitPin() {
  if (pin.value.length < 4) return
  loading.value = true
  error.value = ''
  try {
    const res = await atmService.validatePin(CARD_NUMBER, pin.value)
    if (res.data.success) {
      accountStore.setAccount(res.data.account)
      router.push('/dashboard')
    } else {
      error.value = 'Incorrect PIN. Please try again.'
      pin.value = ''
    }
  } catch (e) {
    error.value = 'Connection error. Please try again.'
  } finally {
    loading.value = false
  }
}

function ejectCard() {
  router.push('/')
}
</script>

<style scoped>
.pin-content {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 16px;
  flex: 1;
  justify-content: center;
}

.card-indicator {
  display: flex;
  align-items: center;
  gap: 8px;
  background: rgba(201,168,76,0.08);
  border: 1px solid rgba(201,168,76,0.2);
  border-radius: 20px;
  padding: 6px 16px;
  font-size: 0.82rem;
  font-family: 'Cinzel', serif;
  color: var(--text-secondary);
}

.card-icon { color: var(--gold); }
.card-check { color: #66bb66; }

.pin-display {
  display: flex;
  gap: 16px;
  margin: 4px 0;
}

.pin-dot {
  width: 18px;
  height: 18px;
  border-radius: 50%;
  border: 2px solid rgba(201,168,76,0.4);
  background: transparent;
  transition: all 0.15s ease;
}

.pin-dot.filled {
  background: var(--gold);
  border-color: var(--gold);
  box-shadow: 0 0 10px rgba(201,168,76,0.6);
}

.numpad {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 8px;
  width: 220px;
}

.numpad-key {
  height: 52px;
  background: rgba(255,255,255,0.04);
  border: 1px solid rgba(201,168,76,0.2);
  border-radius: 6px;
  color: var(--ivory);
  font-family: 'Cinzel', serif;
  font-size: 1.1rem;
  font-weight: 600;
  cursor: pointer;
  transition: all 0.15s ease;
  position: relative;
  overflow: hidden;
}

.numpad-key::before {
  content: '';
  position: absolute;
  inset: 0;
  background: linear-gradient(180deg, rgba(255,255,255,0.05) 0%, transparent 100%);
}

.numpad-key:hover {
  background: rgba(201,168,76,0.12);
  border-color: rgba(201,168,76,0.5);
  color: var(--gold);
}

.numpad-key:active {
  transform: scale(0.95);
  background: rgba(201,168,76,0.2);
}

.numpad-key.numpad-action {
  color: var(--text-secondary);
  font-size: 0.8rem;
}

.numpad-key:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.enter-btn {
  width: 100%;
}

.enter-btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
  transform: none;
}
</style>
