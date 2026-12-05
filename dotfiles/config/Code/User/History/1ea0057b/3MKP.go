// Package middleware
package middleware

import (
	"github.com/EliasArruda/Velyn/pkg/config"
	jwttoken "github.com/EliasArruda/Velyn/pkg/security/jwtToken"
	"github.com/golang-jwt/jwt/v5"
	echojwt "github.com/labstack/echo-jwt/v5"
	"github.com/labstack/echo/v5"
)

type (
	Middleware interface {
		JWTMiddleware() echo.MiddlewareFunc
	}
	configMiddleware struct {
		cfg *config.AppConfig
	}
)

func NewMiddleware(cfg *config.AppConfig) Middleware {
	return &configMiddleware{cfg}
}

func (cfg *configMiddleware) JWTMiddleware() echo.MiddlewareFunc {
	return echojwt.WithConfig(echojwt.Config{
		SigningKey:    []byte(cfg.cfg.Key),
		SigningMethod: jwt.SigningMethodHS256.Alg(),
		NewClaimsFunc: func(c *echo.Context) jwt.Claims {
			return &jwttoken.BaseClaims{}
		},
	})
}
