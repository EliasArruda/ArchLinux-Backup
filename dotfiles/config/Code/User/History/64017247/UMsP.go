// Package bcrypthash
package bcrypthash

import (
	"log/slog"

	globalerrors "github.com/EliasArruda/Velyn/pkg/globalErrors"
	"golang.org/x/crypto/bcrypt"
)

func (crypt *bcryptConfig) HashPassword(password string) (string, error) {
	pass := []byte(password)
	hash, err := bcrypt.GenerateFromPassword(pass, crypt.cost)
	if err != nil {
		slog.Error("failed to hash password: ", "error", err)
		return "", globalerrors.ErrInternal
	}

	return string(hash), nil
}

func (crypt *bcryptConfig) ValidatePassword(hashPassword string, password string) error {
	hash := []byte(hashPassword)
	if err := bcrypt.CompareHashAndPassword(hash, []byte(password)); err != nil {
		return globalerrors.ErrInvalidCredentials
	}
	return nil
}
