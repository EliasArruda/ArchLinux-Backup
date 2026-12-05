import { createApp } from 'vue'
import App from './App.vue' // Verifique se o caminho está correto

(window as any).initVueApp = (containerId: string) => {
    console.log("Vue iniciando no container:", containerId); // Adicione esse log para testar
    createApp(App).mount(`#${containerId}`);
}