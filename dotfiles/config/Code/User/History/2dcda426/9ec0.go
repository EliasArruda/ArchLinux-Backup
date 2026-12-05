// Package authcontext handler
package authcontext

import (
	jwttoken "github.com/EliasArruda/Velyn/pkg/security/jwtToken"
	"github.com/golang-jwt/jwt/v5"
	"github.com/labstack/echo/v5"
)

func ExtractSubject(c *echo.Context) (string, error) {
	token, err := echo.ContextGet[*jwt.Token](c, "user")
	if err != nil {
		return "", echo.ErrUnauthorized.Wrap(err)
	}

	claims, ok := token.Claims.(*jwttoken.BaseClaims)
	if !ok || !token.Valid {
		return "", echo.ErrUnauthorized
	}

	if claims.Subject == "" {
		return "", echo.ErrUnauthorized
	}

	return claims.Subject, nil
}
