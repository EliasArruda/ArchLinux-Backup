<script setup lang="ts">
import VelynLogo from "@/shared/components/brand/VelynLogo.vue";

defineProps<{
    eyebrow: string;
}>();

const highlights = [
    {
        title: "Sua realidade financeira, sem julgamento",
        body: "A Velyn conecta o que entra e o que sai à viagem que você quer fazer.",
    },
    {
        title: "Uma meta que faz sentido",
        body: "Portugal em 14 meses? A gente mostra o quanto guardar por mês.",
    },
    {
        title: "A próxima ação, sempre clara",
        body: "Nada de planilhas confusas. Só o próximo passo que importa.",
    },
];
</script>

<template>
    <main class="flex min-h-svh flex-col bg-background lg:flex-row">
        <aside
            class="relative hidden w-full flex-col justify-between overflow-hidden bg-brand p-10 text-brand-foreground lg:flex lg:w-[44%] lg:max-w-2xl xl:p-14"
        >
            <div
                class="pointer-events-none absolute -right-28 -top-28 size-80 rounded-full border border-brand-foreground/10"
                aria-hidden="true"
            />
            <div
                class="pointer-events-none absolute -right-10 -top-10 size-44 rounded-full border border-brand-foreground/10"
                aria-hidden="true"
            />

            <RouterLink :to="{ name: 'login' }" class="z-10 inline-flex w-fit">
                <VelynLogo inverted />
            </RouterLink>

            <div class="z-10 max-w-md">
                <p class="text-sm font-medium text-brand-foreground/70">Do saldo à viagem</p>
                <h2 class="mt-3 text-3xl font-semibold leading-tight text-pretty xl:text-4xl">
                    Transforme o seu dinheiro do mês na viagem dos seus planos.
                </h2>

                <ul class="mt-10 flex flex-col gap-6">
                    <li v-for="highlight in highlights" :key="highlight.title" class="flex gap-3.5">
                        <span
                            class="mt-1 grid size-5 shrink-0 place-items-center rounded-full bg-amber text-amber-foreground"
                            aria-hidden="true"
                        >
                            <svg
                                width="12"
                                height="12"
                                viewBox="0 0 24 24"
                                fill="none"
                                stroke="currentColor"
                                stroke-width="3"
                                stroke-linecap="round"
                                stroke-linejoin="round"
                            >
                                <path d="M20 6 9 17l-5-5" />
                            </svg>
                        </span>
                        <div>
                            <p class="text-sm font-semibold">{{ highlight.title }}</p>
                            <p class="mt-0.5 text-sm leading-relaxed text-brand-foreground/70">
                                {{ highlight.body }}
                            </p>
                        </div>
                    </li>
                </ul>
            </div>

            <div class="z-10 flex items-center gap-3 rounded-xl bg-brand-foreground/8 p-4">
                <div class="flex-1">
                    <div
                        class="flex items-center justify-between text-xs font-medium text-brand-foreground/70"
                    >
                        <span>Meta: Portugal</span>
                        <span>17%</span>
                    </div>
                    <div class="mt-2 h-2 overflow-hidden rounded-full bg-brand-foreground/15">
                        <div class="h-full w-[17%] rounded-full bg-amber" />
                    </div>
                </div>
            </div>
        </aside>

        <section class="flex flex-1 flex-col px-5 py-8 sm:px-8 lg:justify-center lg:px-12 xl:px-20">
            <div class="mx-auto flex w-full max-w-md flex-col">
                <div class="lg:hidden">
                    <VelynLogo />
                </div>
                <p class="mt-8 text-sm font-medium text-brand lg:mt-0">{{ eyebrow }}</p>
                <slot />
            </div>
        </section>
    </main>
</template>
