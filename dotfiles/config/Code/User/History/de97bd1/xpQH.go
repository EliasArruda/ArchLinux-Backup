//go:build integration

package integration_test

import (
	"context"
	"testing"
)

func TestCreateUserRepository(t *testing.T) {
	ctx := context.Background()
	repo := moduleAuthRepositoryTest(t)
	params := createUserParamsFakeDB()

	created, err := repo.CreateUser(ctx, params)
	if err != nil {
		t.Fatalf("CreateUser() repository error = %v", err)
	}

	if params.Email == created.Email {
		t.Fatalf("CreateUser() email = %q; want %q", created.Email, params.Email)
	}
}
