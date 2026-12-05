<script setup lang="ts">
interface Props {
    modelValue?: string;
}

const props = defineProps<Props>();
const emit = defineEmits(["update:modelValue"]);
</script>

<template>
    <div class="app"></div>
</template>

<style scoped></style>
