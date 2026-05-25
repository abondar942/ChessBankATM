<template>
  <div class="atm-machine fade-in" style="width: 540px;">
    <div class="atm-header">
      <div class="atm-brand">♔ ChessBank ♔</div>
      <div class="atm-tagline" v-if="account">Welcome, {{ account.holderName }}</div>
    </div>

    <div class="atm-screen">
      <!-- Main Menu -->
      <div v-if="activePanel === 'menu'" class="panel fade-in">
        <div class="screen-title">Select Transaction</div>

        <!-- Balances -->
        <div class="balances-grid">
          <div class="balance-card">
            <div class="balance-label">♟ Checking</div>
            <div class="balance-amount">${{ formatAmount(account?.checkingBalance) }}</div>
          </div>
          <div class="balance-card">
            <div class="balance-label">♜ Savings</div>
            <div class="balance-amount">${{ formatAmount(account?.savingsBalance) }}</div>
          </div>
        </div>

        <div class="chess-divider"><span>✦</span></div>

        <!-- Action buttons -->
        <div class="action-grid">
          <button class="action-btn" @click="openPanel('withdraw')">
            <span class="action-icon">↑</span>
            <span class="action-label">Withdraw</span>
            <span class="action-sub">From Checking</span>
          </button>
          <button class="action-btn" @click="openPanel('deposit')">
            <span class="action-icon">↓</span>
            <span class="action-label">Deposit</span>
            <span class="action-sub">To Checking</span>
          </button>
          <button class="action-btn" @click="openPanel('transfer-to-savings')">
            <span class="action-icon">⇌</span>
            <span class="action-label">Transfer</span>
            <span class="action-sub">Checking → Savings</span>
          </button>
          <button class="action-btn" @click="openPanel('transfer-to-checking')">
            <span class="action-icon">⇌</span>
            <span class="action-label">Transfer</span>
            <span class="action-sub">Savings → Checking</span>
          </button>
        </div>

        <button class="btn-secondary history-btn" @click="goToHistory">
          ♙ Transaction History
        </button>

        <div class="chess-divider"><span>✦</span></div>
        <button class="btn-danger" @click="logout">⏻ End Session</button>
      </div>

      <!-- Withdraw Panel -->
      <div v-if="activePanel === 'withdraw'" class="panel fade-in">
        <div class="screen-title">♟ Withdraw Funds</div>
        <div class="panel-info">
          <span>Checking Balance:</span>
          <span class="amount-highlight">${{ formatAmount(account?.checkingBalance) }}</span>
        </div>
        <AmountPanel
          label="Withdrawal Amount"
          action-label="Withdraw"
          :quick-amounts="[20, 40, 60, 80, 100, 200]"
          @submit="doWithdraw"
          @cancel="activePanel = 'menu'"
          :loading="loading"
          :error="opError"
          :success="opSuccess"
        />
      </div>

      <!-- Deposit Panel -->
      <div v-if="activePanel === 'deposit'" class="panel fade-in">
        <div class="screen-title">♜ Deposit Funds</div>
        <div class="panel-info">
          <span>Checking Balance:</span>
          <span class="amount-highlight">${{ formatAmount(account?.checkingBalance) }}</span>
        </div>
        <AmountPanel
          label="Deposit Amount"
          action-label="Deposit"
          :quick-amounts="[50, 100, 200, 500, 1000]"
          @submit="doDeposit"
          @cancel="activePanel = 'menu'"
          :loading="loading"
          :error="opError"
          :success="opSuccess"
        />
      </div>

      <!-- Transfer to Savings Panel -->
      <div v-if="activePanel === 'transfer-to-savings'" class="panel fade-in">
        <div class="screen-title">⇌ Transfer to Savings</div>
        <div class="panel-info">
          <span>From Checking:</span>
          <span class="amount-highlight">${{ formatAmount(account?.checkingBalance) }}</span>
        </div>
        <AmountPanel
          label="Transfer Amount"
          action-label="Transfer"
          :quick-amounts="[100, 250, 500, 1000]"
          @submit="doTransferToSavings"
          @cancel="activePanel = 'menu'"
          :loading="loading"
          :error="opError"
          :success="opSuccess"
        />
      </div>

      <!-- Transfer to Checking Panel -->
      <div v-if="activePanel === 'transfer-to-checking'" class="panel fade-in">
        <div class="screen-title">⇌ Transfer to Checking</div>
        <div class="panel-info">
          <span>From Savings:</span>
          <span class="amount-highlight">${{ formatAmount(account?.savingsBalance) }}</span>
        </div>
        <AmountPanel
          label="Transfer Amount"
          action-label="Transfer"
          :quick-amounts="[100, 250, 500, 1000]"
          @submit="doTransferToChecking"
          @cancel="activePanel = 'menu'"
          :loading="loading"
          :error="opError"
          :success="opSuccess"
        />
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { atmService } from '../services/api.js'
import { accountStore } from '../services/store.js'
import AmountPanel from '../components/AmountPanel.vue'

const router = useRouter()
const activePanel = ref('menu')
const loading = ref(false)
const opError = ref('')
const opSuccess = ref('')

const account = computed(() => accountStore.account)

onMounted(() => {
  if (!accountStore.account) {
    router.push('/')
  }
})

function formatAmount(val) {
  if (val === undefined || val === null) return '0.00'
  return Number(val).toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, ',')
}

function openPanel(panel) {
  activePanel.value = panel
  opError.value = ''
  opSuccess.value = ''
}

function goToHistory() {
  router.push('/transactions')
}

function logout() {
  accountStore.clearAccount()
  router.push('/')
}

async function doWithdraw(amount) {
  await doOperation(() => atmService.withdraw(account.value.id, amount))
}

async function doDeposit(amount) {
  await doOperation(() => atmService.deposit(account.value.id, amount))
}

async function doTransferToSavings(amount) {
  await doOperation(() => atmService.transfer(account.value.id, amount, 'TO_SAVINGS'))
}

async function doTransferToChecking(amount) {
  await doOperation(() => atmService.transfer(account.value.id, amount, 'TO_CHECKING'))
}

async function doOperation(fn) {
  loading.value = true
  opError.value = ''
  opSuccess.value = ''
  try {
    const res = await fn()
    if (res.data.success) {
      accountStore.updateBalances(res.data.newCheckingBalance, res.data.newSavingsBalance)
      opSuccess.value = res.data.message
      setTimeout(() => {
        activePanel.value = 'menu'
        opSuccess.value = ''
      }, 3000)
    } else {
      opError.value = res.data.message
    }
  } catch (e) {
    opError.value = 'Connection error. Please try again.'
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.balances-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 10px;
  margin-bottom: 4px;
}

.balance-card {
  background: rgba(201,168,76,0.06);
  border: 1px solid rgba(201,168,76,0.2);
  border-radius: 8px;
  padding: 14px 12px;
  text-align: center;
}

.balance-label {
  font-family: 'Cinzel', serif;
  font-size: 0.9rem;
  color: var(--text-secondary);
  letter-spacing: 0.1em;
  text-transform: uppercase;
  margin-bottom: 6px;
}

.balance-amount {
  font-family: 'EB Garamond', serif;
  font-size: 1.4rem;
  color: var(--gold);
  font-weight: 500;
}

.action-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 8px;
}

.action-btn {
  background: rgba(255,255,255,0.03);
  border: 1px solid rgba(201,168,76,0.2);
  border-radius: 8px;
  padding: 14px 10px;
  cursor: pointer;
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 4px;
  transition: all 0.2s ease;
}

.action-btn:hover {
  background: rgba(201,168,76,0.1);
  border-color: rgba(201,168,76,0.5);
  transform: translateY(-2px);
  box-shadow: 0 4px 15px rgba(201,168,76,0.15);
}

.action-btn:active {
  transform: translateY(0);
}

.action-icon {
  font-size: 1.4rem;
  color: var(--gold);
}

.action-label {
  font-family: 'Cinzel', serif;
  font-size: 0.8rem;
  font-weight: 700;
  color: var(--ivory);
  letter-spacing: 0.05em;
}

.action-sub {
  font-size: 0.9rem;
  color: var(--text-secondary);
  font-style: italic;
}

.history-btn {
  width: 100%;
  margin-top: 4px;
}

.panel {
  display: flex;
  flex-direction: column;
  gap: 14px;
  flex: 1;
}

.panel-info {
  display: flex;
  justify-content: space-between;
  align-items: center;
  background: rgba(201,168,76,0.06);
  border: 1px solid rgba(201,168,76,0.15);
  border-radius: 6px;
  padding: 10px 14px;
  font-size: 0.88rem;
  color: var(--text-secondary);
}

.amount-highlight {
  font-family: 'EB Garamond', serif;
  font-size: 1.1rem;
  color: var(--gold);
}
</style>
