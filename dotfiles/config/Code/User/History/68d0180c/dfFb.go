package service

import (
	"context"

	"github.com/EliasArruda/Velyn/internal/auth/dto"
	"github.com/EliasArruda/Velyn/internal/auth/errors"
	velyn "github.com/EliasArruda/Velyn/pkg/database/out"
	"github.com/EliasArruda/Velyn/pkg/mapper"
	jwttoken "github.com/EliasArruda/Velyn/pkg/security/jwtToken"
)

func (svc *userService) CreateUser(ctx context.Context, params *dto.UserRequestDTO) (string, error) {
	if _, err := svc.repo.GetUserByEmail(ctx, params.Email); err == nil {
		return "", errors.ErrUserAlreadyExists
	}

	hashPass, err := svc.bcr.HashPassword(params.Password)
	if err != nil {
		return "", err
	}

	user := velyn.CreateUserParams{
		Email:        params.Email,
		Username:     params.Username,
		Name:         params.Name,
		PasswordHash: hashPass,
	}

	created, err := svc.repo.CreateUser(ctx, user)
	if err != nil {
		return "", err
	}

	claim := &dto.UserClaims{
		Email:      created.Email,
		Name:       created.Name,
		BaseClaims: &jwttoken.BaseClaims{},
	}

	token, err := svc.tk.GenerateToken(claim, created.ID.String())
	if err != nil {
		return "", err
	}

	return token, nil
}

func (svc *userService) LoginUser(ctx context.Context, params *dto.UserLoginDTO) (string, error) {
	user, err := svc.repo.GetUserByEmail(ctx, params.Email)
	if err != nil {
		return "", errors.ErrInvalidCredentials
	}

	if err := svc.bcr.ValidatePassword(user.PasswordHash, params.Password); err != nil {
		return "", errors.ErrInvalidCredentials
	}

	claim := &dto.UserClaims{
		Email:      user.Email,
		Name:       user.Name,
		BaseClaims: &jwttoken.BaseClaims{},
	}

	token, err := svc.tk.GenerateToken(claim, user.ID.String())
	if err != nil {
		return "", err
	}

	return token, nil
}

func (svc *userService) DeleteUser(ctx context.Context, id string) error {
	userID, err := mapper.MapperIDToUUID(id)
	if err != nil {
		return err
	}

	if err := svc.repo.DeleteUser(ctx, userID); err != nil {
		return err
	}

	return nil
}
