// Package bcryptHash
package bcrypthash

type (
	BcryptConfig interface {
		HashPassword(password string) (string, error)
		ValidatePassword(password string) error
	}
	bcryptConfig struct {
		cost int
	}
)

func NewBcryptHash(cost int) BcryptConfig {
	return &bcryptConfig{
		cost,
	}
}
