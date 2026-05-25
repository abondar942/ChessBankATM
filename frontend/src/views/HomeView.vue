<template>
  <div class="atm-machine fade-in">
    <div class="atm-header">
      <div class="atm-brand">♔ ChessBank ♔</div>
      <div class="atm-tagline">Where Every Move Counts</div>
    </div>

    <div class="atm-screen">
      <div class="home-content">
        <div class="chess-board-icon">
          <div class="board-grid">
            <div
              v-for="i in 64"
              :key="i"
              :class="['cell', getSquareColor(i)]"
            />
          </div>
          <div class="piece-overlay">♚</div>
        </div>

        <div class="chess-divider"><span>✦</span></div>

        <p class="welcome-text">
          Welcome to ChessBank ATM.<br>
          Please insert your card to begin.
        </p>

        <div class="card-slot-area">
          <div class="card-slot" :class="{ animating: isInserting }">
            <div class="slot-line" />
            <div class="card-visual" :class="{ inserted: isInserting }">
              <div class="card-chip">◈</div>
              <div class="card-number">•••• •••• •••• 0366</div>
            </div>
          </div>
        </div>

        <button class="btn-primary insert-btn" @click="insertCard" :disabled="isInserting">
          <span v-if="!isInserting">⬆ Insert Card</span>
          <span v-else>Reading Card...</span>
        </button>

        <div class="atm-footer">
          <span>24 Hour Banking</span>
          <span class="dot">•</span>
          <span>FDIC Insured</span>
          <span class="dot">•</span>
          <span>Est. MCMXCII</span>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()
const isInserting = ref(false)

function getSquareColor(i) {
  const row = Math.floor((i - 1) / 8)
  const col = (i - 1) % 8
  return (row + col) % 2 === 0 ? 'light' : 'dark'
}

function insertCard() {
  isInserting.value = true
  setTimeout(() => {
    router.push('/pin')
  }, 1500)
}
</script>

<style scoped>
.home-content {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 16px;
  flex: 1;
  justify-content: center;
}

.chess-board-icon {
  position: relative;
  width: 80px;
  height: 80px;
}

.board-grid {
  display: grid;
  grid-template-columns: repeat(8, 1fr);
  width: 80px;
  height: 80px;
  border: 1px solid rgba(201,168,76,0.4);
  border-radius: 4px;
  overflow: hidden;
}

.cell {
  aspect-ratio: 1;
}

.cell.light {
  background: rgba(212,180,131,0.5);
}

.cell.dark {
  background: rgba(26,18,8,0.85);
}

.piece-overlay {
  position: absolute;
  inset: 0;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 2.5rem;
  color: var(--gold);
  text-shadow: 0 0 15px rgba(201,168,76,0.8);
  filter: drop-shadow(0 2px 4px rgba(0,0,0,0.8));
}

.welcome-text {
  font-family: 'EB Garamond', serif;
  font-size: 1rem;
  color: var(--text-secondary);
  text-align: center;
  line-height: 1.6;
  font-style: italic;
}

.card-slot-area {
  width: 100%;
  display: flex;
  justify-content: center;
  margin: 8px 0;
}

.card-slot {
  width: 200px;
  height: 40px;
  border: 2px solid rgba(201,168,76,0.3);
  border-radius: 4px;
  position: relative;
  display: flex;
  align-items: center;
  justify-content: center;
  background: rgba(0,0,0,0.5);
  overflow: hidden;
}

.slot-line {
  width: 100%;
  height: 2px;
  background: linear-gradient(90deg, transparent, rgba(201,168,76,0.4), transparent);
}

.card-visual {
  position: absolute;
  width: 180px;
  height: 28px;
  background: linear-gradient(135deg, #1a2a3a 0%, #2a3a4a 100%);
  border-radius: 3px;
  border: 1px solid rgba(201,168,76,0.3);
  display: flex;
  align-items: center;
  padding: 0 8px;
  gap: 8px;
  transform: translateX(200px);
  transition: transform 0.8s cubic-bezier(0.25, 0.46, 0.45, 0.94);
}

.card-visual.inserted {
  transform: translateX(0);
}

.card-chip {
  color: var(--gold);
  font-size: 0.9rem;
}

.card-number {
  font-family: 'Cinzel', serif;
  font-size: 0.55rem;
  color: var(--text-secondary);
  letter-spacing: 0.1em;
}

.insert-btn {
  width: 100%;
  margin-top: 4px;
}

.insert-btn:disabled {
  opacity: 0.7;
  cursor: not-allowed;
  transform: none;
}

.atm-footer {
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 0.88rem;
  color: rgba(255,255,255,0.75);
  font-style: italic;
  margin-top: 4px;
}

.dot {
  color: rgba(201,168,76,0.45);
}
</style>
