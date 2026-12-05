package main

import (
	"context"
	"log/slog"

	"github.com/EliasArruda/Velyn/internal/auth"
	"github.com/EliasArruda/Velyn/pkg/config"
	"github.com/EliasArruda/Velyn/pkg/database"
	"github.com/labstack/echo/v5"
	"github.com/labstack/echo/v5/middleware"
)

func main() {
	ctx := context.Background()
	cfg := config.NewConfigApplication()
	pool := database.Load(ctx, cfg.DatabaseURL)

	e := echo.New()
	e.Use(middleware.CORS(cfg.FrontEndURL))
	auth.NewAuthModule(pool, cfg, e)
	defer pool.Close()

	if err := e.Start(cfg.Port); err != nil {
		slog.Error("failed to start HTTP server", "error", err)
	}
}
