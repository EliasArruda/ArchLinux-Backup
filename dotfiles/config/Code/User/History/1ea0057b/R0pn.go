// Package middleware
package middleware

import (
	"github.com/EliasArruda/Velyn/pkg/config"
	"github.com/golang-jwt/jwt/v5"
	echojwt "github.com/labstack/echo-jwt/v5"
	"github.com/labstack/echo/v5"
)

type (
	InjectionMiddleware interface {
		JWTMiddleware(key string) echo.MiddlewareFunc
	}
	configMiddleware struct {
		cfg config.AppConfig
	}
)

func NewMiddleware(cfg config.AppConfig) ConfigMiddleware {
	return &configMiddleware{cfg}
}

func (cfg *configMiddleware) JWTMiddleware(key string) echo.MiddlewareFunc {
	return echojwt.WithConfig(echojwt.Config{
		NewClaimsFunc: func(c *echo.Context) jwt.Claims {
			return jwt.MapClaims{}
		},
		SigningKey: []byte(cfg.cfg.Key),
	})
}
