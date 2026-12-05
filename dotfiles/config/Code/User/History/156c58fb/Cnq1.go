// Package config application
package config

import (
	"log/slog"
	"os"

	"github.com/joho/godotenv"
)

type (
	jwtConfig struct {
		Key string `json:"key"`
		Iss string `json:"iss"`
		Aud string `json:"aud"`
	}
	base struct {
		DatabaseURL string `json:"database_url"`
		Port        string `json:"port"`
		FrontEndURL string `json:"frontEndURL"`
	}
	AppConfig struct {
		*base
		*jwtConfig
	}
)

func NewConfigApplication() *AppConfig {
	if err := godotenv.Load(); err != nil {
		slog.Error("config application error", "error", err)
		return &AppConfig{}
	}

	return &AppConfig{
		base: &base{
			DatabaseURL: mustGet("POSTGRES_URL"),
			Port:        getOrDefault("APPLICATION_PORT", ":3000"),
			FrontEndURL: mustGet("AUTHORIZATION_CORS_FRONTEND_URL"),
		},
		jwtConfig: &jwtConfig{
			Key: mustGet("JWT_KEY"),
			Iss: mustGet("JWT_ISS"),
			Aud: mustGet("JWT_AUD"),
		},
	}
}

func mustGet(key string) string {
	v := os.Getenv(key)
	if v == "" {
		slog.Info("config application invalid key")
		return ""
	}

	return v
}

func getOrDefault(key, fallback string) string {
	v := os.Getenv(key)
	if v != "" {
		return v
	}
	return fallback
}
