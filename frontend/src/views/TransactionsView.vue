<template>
  <div class="atm-machine fade-in" style="width: 580px;">
    <div class="atm-header">
      <div class="atm-brand">♔ ChessBank ♔</div>
      <div class="atm-tagline">Transaction Ledger</div>
    </div>

    <div class="atm-screen">
      <div class="history-content">
        <div class="screen-title">♙ Transaction History</div>

        <div v-if="loading" class="loading-state">
          <div class="loading-piece">♞</div>
          <span>Retrieving records...</span>
        </div>

        <div v-else-if="transactions.length === 0" class="empty-state">
          <div class="empty-piece">♔</div>
          <p>No transactions recorded.</p>
          <p class="empty-sub">Your moves will appear here.</p>
        </div>

        <div v-else class="tx-list">
          <div
            v-for="tx in transactions"
            :key="tx.id"
            class="tx-row"
            :class="getTypeClass(tx.transactionType)"
          >
            <div class="tx-left">
              <div class="tx-icon">{{ getTypeIcon(tx.transactionType) }}</div>
              <div class="tx-info">
                <div class="tx-desc">{{ tx.description }}</div>
                <div class="tx-date">{{ formatDate(tx.createdAt) }}</div>
              </div>
            </div>
            <div class="tx-right">
              <div class="tx-amount" :class="getAmountClass(tx.transactionType)">
                {{ getAmountPrefix(tx.transactionType) }}${{ formatAmount(tx.amount) }}
              </div>
              <div class="tx-balance">
                Chk: ${{ formatAmount(tx.balanceAfterChecking) }}
              </div>
            </div>
          </div>
        </div>

        <div class="chess-divider"><span>✦</span></div>
        <button class="btn-secondary back-btn" @click="goBack">
          ← Return to Menu
        </button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { atmService } from '../services/api.js'
import { accountStore } from '../services/store.js'

const router = useRouter()
const transactions = ref([])
const loading = ref(true)

onMounted(async () => {
  if (!accountStore.account) {
    router.push('/')
    return
  }
  try {
    const res = await atmService.getTransactions(accountStore.account.id)
    transactions.value = res.data
  } catch (e) {
    console.error(e)
  } finally {
    loading.value = false
  }
})

function goBack() {
  router.push('/dashboard')
}

function formatAmount(val) {
  return Number(val).toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, ',')
}

function formatDate(dateStr) {
  const d = new Date(dateStr)
  return d.toLocaleDateString('en-US', {
    month: 'short', day: 'numeric', year: 'numeric',
    hour: '2-digit', minute: '2-digit'
  })
}

function getTypeIcon(type) {
  const icons = {
    WITHDRAW: '↑',
    DEPOSIT: '↓',
    TRANSFER_TO_SAVINGS: '→',
    TRANSFER_TO_CHECKING: '←'
  }
  return icons[type] || '•'
}

function getTypeClass(type) {
  if (type === 'DEPOSIT' || type === 'TRANSFER_TO_CHECKING') return 'tx-positive'
  return 'tx-negative'
}

function getAmountClass(type) {
  if (type === 'DEPOSIT' || type === 'TRANSFER_TO_CHECKING') return 'positive'
  return 'negative'
}

function getAmountPrefix(type) {
  if (type === 'DEPOSIT' || type === 'TRANSFER_TO_CHECKING') return '+'
  return '-'
}
</script>

<style scoped>
.history-content {
  display: flex;
  flex-direction: column;
  gap: 14px;
  flex: 1;
}

.loading-state, .empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 10px;
  flex: 1;
  color: var(--text-secondary);
  font-style: italic;
}

.loading-piece, .empty-piece {
  font-size: 2.5rem;
  color: var(--gold);
  opacity: 0.5;
  animation: float 2s ease-in-out infinite;
}

@keyframes float {
  0%, 100% { transform: translateY(0); }
  50% { transform: translateY(-8px); }
}

.empty-sub {
  font-size: 0.85rem;
  opacity: 0.6;
}

.tx-list {
  flex: 1;
  overflow-y: auto;
  display: flex;
  flex-direction: column;
  gap: 6px;
  max-height: 340px;
  padding-right: 4px;
}

.tx-list::-webkit-scrollbar {
  width: 4px;
}
.tx-list::-webkit-scrollbar-track {
  background: rgba(0,0,0,0.3);
  border-radius: 2px;
}
.tx-list::-webkit-scrollbar-thumb {
  background: rgba(201,168,76,0.3);
  border-radius: 2px;
}

.tx-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  background: rgba(255,255,255,0.03);
  border: 1px solid rgba(255,255,255,0.06);
  border-radius: 8px;
  padding: 10px 12px;
  transition: background 0.15s ease;
  border-left: 3px solid transparent;
}

.tx-row.tx-positive {
  border-left-color: rgba(102,187,102,0.5);
}

.tx-row.tx-negative {
  border-left-color: rgba(201,100,68,0.5);
}

.tx-row:hover {
  background: rgba(201,168,76,0.05);
}

.tx-left {
  display: flex;
  align-items: center;
  gap: 10px;
}

.tx-icon {
  width: 30px;
  height: 30px;
  display: flex;
  align-items: center;
  justify-content: center;
  background: rgba(201,168,76,0.1);
  border-radius: 50%;
  font-size: 0.9rem;
  color: var(--gold);
  flex-shrink: 0;
}

.tx-desc {
  font-family: 'EB Garamond', serif;
  font-size: 1rem;
  color: var(--ivory);
}

.tx-date {
  font-size: 0.78rem;
  color: var(--text-secondary);
  margin-top: 2px;
}

.tx-right {
  text-align: right;
}

.tx-amount {
  font-family: 'Cinzel', serif;
  font-size: 1.05rem;
  font-weight: 700;
}

.tx-amount.positive { color: #66bb66; }
.tx-amount.negative { color: #cc6644; }

.tx-balance {
  font-size: 0.9rem;
  color: var(--text-secondary);
  margin-top: 4px;
  font-weight: 600;
}

.back-btn {
  width: 100%;
}
</style>
