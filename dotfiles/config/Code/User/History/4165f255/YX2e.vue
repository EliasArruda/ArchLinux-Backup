<script setup lang="ts">
import { ref } from "vue";
import { Hello } from "../../bindings/changeme/helloservice";

const name = ref("");
const message = ref("");

async function hello() {
    message.value = await Hello(name.value);
}
</script>

<template>
    <input type="text" v-model="name" />
    <span>{{ message }}</span>
    <button @click="hello" class="bg-amber-400">Send</button>
</template>
