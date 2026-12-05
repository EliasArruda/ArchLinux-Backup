// Package mapper
package mapper

import (
	"log/slog"

	globalerrors "github.com/EliasArruda/Velyn/pkg/globalErrors"
	"github.com/google/uuid"
)

func MapperIDToUUID(id string) (uuid.UUID, error) {
	userID, err := uuid.Parse(id)
	if err != nil {
		slog.Error("MapperIDToUUID error = %v", "error", err)
		return uuid.UUID{}, globalerrors.ErrInternal
	}
	return userID, nil
}
