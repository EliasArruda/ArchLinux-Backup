// Package middleware
package middleware

import (
	"github.com/golang-jwt/jwt/v5"
	echojwt "github.com/labstack/echo-jwt/v5"
	"github.com/labstack/echo/v5"
)

type (
	Middleware interface{}
)

func JWTMiddleware(key string) echo.MiddlewareFunc {
	return echojwt.WithConfig(echojwt.Config{
		NewClaimsFunc: func(c *echo.Context) jwt.Claims {
			return jwt.MapClaims{}
		},
		SigningKey: []byte(""),
	})
}
