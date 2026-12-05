// Package mapper
package mapper

import (
	globalerrors "github.com/EliasArruda/Velyn/pkg/globalErrors"
	"github.com/google/uuid"
)

func MapperIDToUUID(id string) (uuid.UUID, error) {
	userID, err := uuid.Parse(id)
	if err != nil {
		return uuid.UUID{}, globalerrors.ErrInternal
	}
	return uuid
}
