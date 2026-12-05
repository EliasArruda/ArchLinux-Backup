// Package jwttoken token
package jwttoken

import (
	"github.com/golang-jwt/jwt/v5"
	"github.com/google/uuid"
	"github.com/labstack/echo/v5"
)

type (
	ClaimsWithRegistered interface {
		jwt.Claims
		setRegisteredClaims(rc jwt.RegisteredClaims)
	}

	BaseClaims struct {
		jwt.RegisteredClaims
	}

	JWTConfig interface {
		GenerateToken(claims ClaimsWithRegistered, userID string) (string, error)
		ValidateToken(tokenString string, claims jwt.Claims) error
		ExtractSubject(c *echo.Context) (uuid.UUID, error)
	}
	jwtConfig struct {
		Key string `json:"key"`
		Iss string `json:"iss"`
		Aud string `json:"aud"`
	}
)

func NewJwtToken(key, iss, aud string) JWTConfig {
	return &jwtConfig{
		key,
		iss,
		aud,
	}
}

func (base *BaseClaims) setRegisteredClaims(rc jwt.RegisteredClaims) {
	base.RegisteredClaims = rc
}
