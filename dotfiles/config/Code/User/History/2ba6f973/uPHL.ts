import { createApp } from 'vue'
import './style.css'
import App from './App.vue'

(window as any).initVueApp = (containerId: string) => {
    createApp(App).mount(`#${containerId}`);
}