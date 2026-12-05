package jwttoken

import (
	"fmt"
	"log/slog"
	"time"

	globalerrors "github.com/EliasArruda/Velyn/pkg/globalErrors"
	jwttoken "github.com/EliasArruda/Velyn/pkg/security/jwtToken"
	"github.com/golang-jwt/jwt/v5"
	"github.com/google/uuid"
	"github.com/labstack/echo/v5"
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

func (tk *jwtConfig) ExtractSubject(c *echo.Context) (string, error) {
	token, err := echo.ContextGet[*jwt.Token](c, "user")
	if err != nil {
		return uuid.Nil, echo.ErrUnauthorized.Wrap(err)
	}

	claims, ok := token.Claims.(*jwttoken.BaseClaims)
	if !ok || !token.Valid {
		return uuid.Nil, echo.ErrUnauthorized
	}

	if claims.Subject == "" {
		return uuid.Nil, echo.ErrUnauthorized
	}

	userID, err := uuid
}
