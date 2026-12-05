// Package tests
package tests

import (
	"context"
	"database/sql"
	"path/filepath"
	"runtime"
	"testing"

	"github.com/jackc/pgx/v5/pgxpool"
	_ "github.com/jackc/pgx/v5/stdlib"
	"github.com/pressly/goose/v3"
	"github.com/testcontainers/testcontainers-go"
	"github.com/testcontainers/testcontainers-go/modules/postgres"
)

func NewSetupIntegration(t *testing.T) *pgxpool.Pool {
	t.Helper()
	ctx := context.Background()
	container, err := postgres.Run(
		ctx,
		"postgres:17-alpine",
		postgres.WithDatabase("velyn_dbtest"),
		postgres.WithUsername("velyn_test_user"),
		postgres.WithPassword("velyn_test_pass"),
		postgres.BasicWaitStrategies(),
	)
	if err != nil {
		t.Fatalf("start PostgreSQL container: %v", err)
	}

	testcontainers.CleanupContainer(t, container)
	containerString, err := container.ConnectionString(ctx, "sslmode=disable")
	if err != nil {
		t.Fatalf("get PostgreSQL connection string: %v", err)
	}

	migrationDB, err := sql.Open("pgx", containerString)
	if err != nil {
		t.Fatalf("open migration database: %v", err)
	}

	t.Cleanup(func() {
		if err := migrationDB.Close(); err != nil {
			t.Errorf("close migration database: %v", err)
		}
	})

	if err := migrationDB.PingContext(ctx); err != nil {
		t.Fatalf("ping migration database: %v", err)
	}

	if err := goose.SetDialect("postgres"); err != nil {
		t.Fatalf("configure goose dialect: %v", err)
	}

	migrationsPath := projectMigrationsPath(t)
	if err := goose.Up(migrationDB, migrationsPath); err != nil {
		t.Fatalf("apply migrations: %v", err)
	}

	pool, err := pgxpool.New(ctx, containerString)
	if err != nil {
		t.Fatalf("create pgx pool: %v", err)
	}

	t.Cleanup(pool.Close)

	if err := pool.Ping(ctx); err != nil {
		t.Fatalf("ping test pool: %v", err)
	}

	return pool
}

func projectMigrationsPath(t *testing.T) string {
	t.Helper()

	_, currentFile, _, ok := runtime.Caller(0)
	if !ok {
		t.Fatal("discorver test helper location")
	}

	return filepath.Join(filepath.Dir(currentFile), "..", "..", "migrations")
}
