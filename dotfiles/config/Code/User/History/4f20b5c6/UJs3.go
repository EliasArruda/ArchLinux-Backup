package jwttoken

import (
	"fmt"
	"log/slog"
	"time"

	globalerrors "github.com/EliasArruda/Velyn/pkg/globalErrors"
	"github.com/golang-jwt/jwt/v5"
	"github.com/google/uuid"
)

func (tk *jwtConfig) GenerateToken(claims ClaimsWithRegistered, userID string) (string, error) {
	uuid := uuid.New().String()
	claims.setRegisteredClaims(jwt.RegisteredClaims{
		ID:        uuid,
		Issuer:    tk.Iss,
		Audience:  jwt.ClaimStrings{tk.Aud},
		Subject:   userID,
		ExpiresAt: jwt.NewNumericDate(time.Now().Add(time.Hour)),
		IssuedAt:  jwt.NewNumericDate(time.Now()),
	})
	token := jwt.NewWithClaims(jwt.SigningMethodHS256, claims)
	ss, err := token.SignedString([]byte(tk.Key))
	if err != nil {
		slog.Error(
			"failed to sign jwt token",
			"error", err,
			"user_id", userID,
		)
		return "", globalerrors.ErrInternal
	}
	return ss, nil
}

func (tk *jwtConfig) ValidateToken(tokenString string, claims jwt.Claims) error {
	token, err := jwt.ParseWithClaims(
		tokenString,
		claims,
		func(token *jwt.Token) (any, error) {
			return []byte(tk.Key), nil
		},
		jwt.WithValidMethods([]string{
			jwt.SigningMethodHS256.Alg(),
		}),
		jwt.WithIssuer(tk.Iss),
		jwt.WithAudience(tk.Aud),
		jwt.WithExpirationRequired(),
		jwt.WithIssuedAt(),
	)
	if err != nil {
		return fmt.Errorf("validate JWT: %w", err)
	}

	if !token.Valid {
		return fmt.Errorf("JWT token is invalid")
	}
	return nil
}

func (tk *jwtConfig) ExtractSubject(tokenString string) (uuid.UUID, error) {
	claims := &BaseClaims{}

	if err := tk.ValidateToken(tokenString, claims); err != nil {
		return uuid.Nil, err
	}

	subject, err := claims.GetSubject()
	if err != nil {
		return uuid.Nil, fmt.Errorf("extract JWT subject: %w", err)
	}

	if subject == "" {
		return uuid.Nil, fmt.Errorf("JWT subject is empty")
	}

	userID, err := uuid.Parse(subject)
	if err != nil {
		return uuid.Nil, fmt.Errorf("invalid JWT subject: %w", err)
	}

	return userID, nil
}
