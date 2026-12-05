<script setup lang="ts">
import { computed, useId } from "vue";

const model = defineModel<string>({ required: true });

const props = withDefaults(
    defineProps<{
        label: string;
        name: string;
        type?: "text" | "email" | "password";
        autocomplete?: string;
        inputmode?: "text" | "email";
        placeholder?: string;
        error?: string;
        hint?: string;
    }>(),
    {
        type: "text",
        autocomplete: undefined,
        inputmode: "text",
        placeholder: undefined,
        error: undefined,
        hint: undefined,
    },
);

const fieldId = useId();
const passwordVisible = defineModel<boolean>("passwordVisible", { default: false });
const isPassword = computed(() => props.type === "password");
const resolvedType = computed(() =>
    isPassword.value && passwordVisible.value ? "text" : props.type,
);
</script>

<template>
    <div class="flex flex-col gap-1.5">
        <label :for="fieldId" class="text-sm font-medium text-foreground">
            {{ label }}
        </label>

        <div class="relative">
            <input
                :id="fieldId"
                v-model="model"
                :name="name"
                :type="resolvedType"
                :autocomplete="autocomplete"
                :inputmode="inputmode"
                :placeholder="placeholder"
                :aria-invalid="error ? 'true' : undefined"
                :aria-describedby="error || hint ? `${fieldId}-message` : undefined"
                class="h-11 w-full rounded-xl border border-input bg-card px-3.5 text-sm text-foreground shadow-xs outline-none transition placeholder:text-muted-foreground/70 focus-visible:border-ring focus-visible:ring-2 focus-visible:ring-ring/25 aria-[invalid=true]:border-destructive aria-[invalid=true]:ring-2 aria-[invalid=true]:ring-destructive/15"
                :class="isPassword ? 'pr-11' : ''"
            />

            <button
                v-if="isPassword"
                type="button"
                class="absolute inset-y-0 right-0 grid w-11 place-items-center text-muted-foreground transition-colors hover:text-foreground focus-visible:rounded-lg focus-visible:outline-2 focus-visible:outline-offset-[-4px] focus-visible:outline-ring"
                :aria-label="passwordVisible ? 'Ocultar senha' : 'Mostrar senha'"
                @click="passwordVisible = !passwordVisible"
            >
                <svg
                    v-if="passwordVisible"
                    width="18"
                    height="18"
                    viewBox="0 0 24 24"
                    fill="none"
                    stroke="currentColor"
                    stroke-width="2"
                    stroke-linecap="round"
                    stroke-linejoin="round"
                    aria-hidden="true"
                >
                    <path
                        d="M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 10 8 10 8a13.16 13.16 0 0 1-1.67 2.68"
                    />
                    <path
                        d="M6.61 6.61A13.526 13.526 0 0 0 2 12s3 8 10 8a9.74 9.74 0 0 0 5.39-1.61"
                    />
                    <path d="m2 2 20 20" />
                    <path d="M14.12 14.12a3 3 0 1 1-4.24-4.24" />
                </svg>

                <svg
                    v-else
                    width="18"
                    height="18"
                    viewBox="0 0 24 24"
                    fill="none"
                    stroke="currentColor"
                    stroke-width="2"
                    stroke-linecap="round"
                    stroke-linejoin="round"
                    aria-hidden="true"
                >
                    <path d="M2 12s3-8 10-8 10 8 10 8-3 8-10 8-10-8Z" />
                    <circle cx="12" cy="12" r="3" />
                </svg>
            </button>
        </div>

        <p
            v-if="error"
            :id="`${fieldId}-message`"
            class="text-xs font-medium text-destructive"
            role="alert"
        >
            {{ error }}
        </p>
        <p v-else-if="hint" :id="`${fieldId}-message`" class="text-xs text-muted-foreground">
            {{ hint }}
        </p>
    </div>
</template>
