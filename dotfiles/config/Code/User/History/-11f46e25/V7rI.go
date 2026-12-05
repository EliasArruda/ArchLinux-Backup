// Package mapper
package mapper

import "github.com/google/uuid"

func MapperIDToUUID(id string) uuid.UUID {
	uuid, err := uuid.Parse(id)
	if err != nil {
	}
	return (*uuid.UUID)(uuid)
}
