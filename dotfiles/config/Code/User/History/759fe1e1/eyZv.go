// Package service users
package service

import (
	"context"

	"github.com/EliasArruda/Velyn/internal/auth/dto"
	"github.com/EliasArruda/Velyn/internal/auth/repository"
	bcrypthash "github.com/EliasArruda/Velyn/pkg/security/bcryptHash"
	jwttoken "github.com/EliasArruda/Velyn/pkg/security/jwtToken"
	"github.com/google/uuid"
)

type (
	UserService interface {
		CreateUser(ctx context.Context, params *dto.UserRequestDTO) (string, error)
		LoginUser(ctx context.Context, params) (string, error)
		DeleteUser(ctx context.Context, id string) error
	}
	userService struct {
		repo repository.UserRepository
		tk   jwttoken.JWTConfig
		bcr  bcrypthash.BcryptConfig
	}
)

func NewUserService(repo repository.UserRepository, tk jwttoken.JWTConfig, bcr bcrypthash.BcryptConfig) UserService {
	return &userService{repo, tk, bcr}
}
