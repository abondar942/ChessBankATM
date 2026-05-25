import axios from 'axios'

const api = axios.create({
  baseURL: '/api/atm',
  headers: { 'Content-Type': 'application/json' }
})

export const atmService = {
  validatePin(cardNumber, pin) {
    return api.post('/validate-pin', { cardNumber, pin })
  },
  getAccount(id) {
    return api.get(`/account/${id}`)
  },
  withdraw(accountId, amount) {
    return api.post('/withdraw', { accountId, amount })
  },
  deposit(accountId, amount) {
    return api.post('/deposit', { accountId, amount })
  },
  transfer(accountId, amount, direction) {
    return api.post('/transfer', { accountId, amount, direction })
  },
  getTransactions(accountId) {
    return api.get(`/transactions/${accountId}`)
  }
}
