import { reactive } from 'vue'

export const accountStore = reactive({
  account: null,
  setAccount(acc) {
    this.account = acc
  },
  updateBalances(checking, savings) {
    if (this.account) {
      if (checking !== undefined) this.account.checkingBalance = checking
      if (savings !== undefined) this.account.savingsBalance = savings
    }
  },
  clearAccount() {
    this.account = null
  }
})
