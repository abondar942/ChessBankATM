import { createApp } from 'vue'
import { createRouter, createWebHistory } from 'vue-router'
import App from './App.vue'
import './assets/main.css'

import HomeView from './views/HomeView.vue'
import PinView from './views/PinView.vue'
import DashboardView from './views/DashboardView.vue'
import TransactionsView from './views/TransactionsView.vue'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', component: HomeView },
    { path: '/pin', component: PinView },
    { path: '/dashboard', component: DashboardView },
    { path: '/transactions', component: TransactionsView },
  ]
})

const app = createApp(App)
app.use(router)
app.mount('#app')
